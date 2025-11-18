using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AliceAI.Services
{
    public class ChatGptService : IChatGptService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private string? _apiKey;
        private bool _disposed = false;

        public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

        public ChatGptService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
        }

        public void SetApiKey(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API key cannot be empty", nameof(apiKey));
            }

            _apiKey = apiKey;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GetResponseAsync(string userMessage)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                throw new InvalidOperationException("OpenAI API key is not set. Please set API key first.");
            }

            const int maxRetries = 3;
            const int baseDelayMs = 1000; // 1 second

            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    var requestBody = new
                    {
                        model = "gpt-3.5-turbo",
                        messages = new[]
                        {
                            new { role = "system", content = "Bạn là một trợ lý AI thân thiện và hữu ích. Hãy trả lời bằng tiếng Việt một cách tự nhiên và dễ hiểu." },
                            new { role = "user", content = userMessage }
                        },
                        max_tokens = 500,
                        temperature = 0.7
                    };

                    var json = JsonConvert.SerializeObject(requestBody);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.PostAsync("chat/completions", content);

                    // Xử lý lỗi 429 (Rate Limit)
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var retryAfter = GetRetryAfterSeconds(response);
                        var delayMs = retryAfter > 0 
                            ? retryAfter * 1000 
                            : baseDelayMs * (int)Math.Pow(2, attempt); // Exponential backoff

                        if (attempt < maxRetries - 1)
                        {
                            await Task.Delay(delayMs);
                            continue; // Retry
                        }
                        else
                        {
                            throw new Exception($"Đã vượt quá giới hạn request (429 Too Many Requests). " +
                                              $"Vui lòng đợi {retryAfter} giây trước khi thử lại. " +
                                              $"Nếu vấn đề tiếp tục, hãy kiểm tra quota của API key hoặc nâng cấp gói dịch vụ.");
                        }
                    }

                    // Xử lý các lỗi HTTP khác
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorBody = await response.Content.ReadAsStringAsync();
                        string errorMessage = $"HTTP {response.StatusCode}";

                        try
                        {
                            var errorJson = JObject.Parse(errorBody);
                            var error = errorJson["error"];
                            if (error != null)
                            {
                                errorMessage = error["message"]?.ToString() ?? errorMessage;
                            }
                        }
                        catch
                        {
                            // Nếu không parse được JSON, dùng errorBody
                            if (!string.IsNullOrWhiteSpace(errorBody))
                            {
                                errorMessage = errorBody;
                            }
                        }

                        throw new Exception($"Lỗi từ ChatGPT API: {errorMessage}");
                    }

                    var responseBody = await response.Content.ReadAsStringAsync();
                    var responseJson = JObject.Parse(responseBody);

                    var choices = responseJson["choices"] as JArray;
                    if (choices != null && choices.Count > 0)
                    {
                        var message = choices[0]?["message"]?["content"]?.ToString();
                        return message ?? "Xin lỗi, tôi không thể tạo phản hồi.";
                    }

                    return "Xin lỗi, tôi không thể tạo phản hồi.";
                }
                catch (HttpRequestException ex)
                {
                    if (attempt < maxRetries - 1)
                    {
                        await Task.Delay(baseDelayMs * (int)Math.Pow(2, attempt));
                        continue;
                    }
                    throw new Exception($"Không thể kết nối đến ChatGPT API: {ex.Message}", ex);
                }
                catch (Exception ex)
                {
                    // Nếu là lỗi đã được xử lý (429 hoặc HTTP error), throw lại
                    if (ex.Message.Contains("429") || ex.Message.Contains("Too Many Requests") || 
                        ex.Message.Contains("Lỗi từ ChatGPT API"))
                    {
                        throw;
                    }
                    
                    // Các lỗi khác
                    if (attempt < maxRetries - 1)
                    {
                        await Task.Delay(baseDelayMs * (int)Math.Pow(2, attempt));
                        continue;
                    }
                    throw new Exception($"Lỗi không mong muốn: {ex.Message}", ex);
                }
            }

            throw new Exception("Không thể lấy phản hồi từ ChatGPT sau nhiều lần thử.");
        }

        private int GetRetryAfterSeconds(HttpResponseMessage response)
        {
            // Kiểm tra Retry-After header
            if (response.Headers.Contains("Retry-After"))
            {
                var retryAfterValues = response.Headers.GetValues("Retry-After");
                foreach (var value in retryAfterValues)
                {
                    if (int.TryParse(value, out int seconds))
                    {
                        return seconds;
                    }
                }
            }

            // Không cần kiểm tra response body vì đã đọc ở trên
            // Nếu cần, có thể parse từ error message đã được xử lý
            return 0; // Không có thông tin retry-after, sẽ dùng exponential backoff
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}

