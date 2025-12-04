using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json.Linq;

namespace AliceAI.Services
{
    public class AzureSpeechToTextService : ISpeechToTextService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private WaveInEvent? _waveIn;
        private MemoryStream? _audioStream;
        private bool _isListening;
        private bool _disposed = false;
        private string? _apiKey;
        private string? _region;

        public bool IsListening => _isListening;
        public event EventHandler<string>? TextRecognized;
        public event EventHandler<string>? ErrorOccurred;

        public AzureSpeechToTextService(string? apiKey = null, string? region = null)
        {
            _httpClient = new HttpClient();
            _apiKey = apiKey;
            _region = region ?? "eastasia"; // Default region for Asia
        }

        public void SetApiKey(string apiKey, string region = "eastasia")
        {
            _apiKey = apiKey;
            _region = region;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Remove("Ocp-Apim-Subscription-Key");
            _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiKey);
        }

        public async Task StartListeningAsync()
        {
            if (_isListening || string.IsNullOrEmpty(_apiKey))
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    ErrorOccurred?.Invoke(this, "Azure Speech API key is not set. Please configure it in settings.");
                    return;
                }
                return;
            }

            try
            {
                _audioStream = new MemoryStream();
                _waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(16000, 16, 1) // 16kHz, 16-bit, mono
                };

                _waveIn.DataAvailable += OnDataAvailable;
                _waveIn.StartRecording();
                _isListening = true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to start listening: {ex.Message}");
                _isListening = false;
            }
        }

        public async Task StopListeningAsync()
        {
            if (_waveIn != null)
            {
                _waveIn.StopRecording();
                _waveIn.DataAvailable -= OnDataAvailable;
                _waveIn.Dispose();
                _waveIn = null;
            }

            _isListening = false;

            // Process recorded audio
            if (_audioStream != null && _audioStream.Length > 0)
            {
                await ProcessAudioAsync(_audioStream.ToArray());
                _audioStream.Dispose();
                _audioStream = null;
            }
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (_audioStream != null && _isListening)
            {
                _audioStream.Write(e.Buffer, 0, e.BytesRecorded);
            }
        }

        private async Task ProcessAudioAsync(byte[] audioData)
        {
            try
            {
                // Convert to WAV format if needed
                var wavData = ConvertToWav(audioData);
                
                // Create request to Azure Speech Service
                // Using REST API v3.1 for speech-to-text
                var url = $"https://{_region}.stt.speech.microsoft.com/speech/recognition/conversation/cognitiveservices/v1?language=vi-VN&format=detailed";
                
                var content = new ByteArrayContent(wavData);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/wav");
                content.Headers.Add("Accept", "application/json");

                var response = await _httpClient.PostAsync(url, content);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    ErrorOccurred?.Invoke(this, $"Azure Speech API error: {response.StatusCode} - {errorBody}");
                    return;
                }

                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<AzureSpeechResult>(responseBody);

                if (result?.RecognitionStatus == "Success" && !string.IsNullOrEmpty(result.DisplayText))
                {
                    TextRecognized?.Invoke(this, result.DisplayText);
                }
                else if (result?.RecognitionStatus == "NoMatch")
                {
                    ErrorOccurred?.Invoke(this, "Không phát hiện được giọng nói.");
                }
                else
                {
                    ErrorOccurred?.Invoke(this, $"Nhận diện thất bại: {result?.RecognitionStatus}");
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorOccurred?.Invoke(this, $"Lỗi kết nối Azure Speech Service: {ex.Message}");
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Lỗi xử lý âm thanh: {ex.Message}");
            }
        }

        private byte[] ConvertToWav(byte[] rawAudio)
        {
            // Simple WAV header for 16kHz, 16-bit, mono
            var sampleRate = 16000;
            var bitsPerSample = 16;
            var channels = 1;
            var dataSize = rawAudio.Length;
            var fileSize = 36 + dataSize;

            using (var ms = new MemoryStream())
            {
                // WAV header
                ms.Write(Encoding.ASCII.GetBytes("RIFF"), 0, 4);
                ms.Write(BitConverter.GetBytes(fileSize), 0, 4);
                ms.Write(Encoding.ASCII.GetBytes("WAVE"), 0, 4);
                ms.Write(Encoding.ASCII.GetBytes("fmt "), 0, 4);
                ms.Write(BitConverter.GetBytes(16), 0, 4); // fmt chunk size
                ms.Write(BitConverter.GetBytes((short)1), 0, 2); // audio format (PCM)
                ms.Write(BitConverter.GetBytes((short)channels), 0, 2);
                ms.Write(BitConverter.GetBytes(sampleRate), 0, 4);
                ms.Write(BitConverter.GetBytes(sampleRate * channels * bitsPerSample / 8), 0, 4); // byte rate
                ms.Write(BitConverter.GetBytes((short)(channels * bitsPerSample / 8)), 0, 2); // block align
                ms.Write(BitConverter.GetBytes((short)bitsPerSample), 0, 2);
                ms.Write(Encoding.ASCII.GetBytes("data"), 0, 4);
                ms.Write(BitConverter.GetBytes(dataSize), 0, 4);
                ms.Write(rawAudio, 0, rawAudio.Length);

                return ms.ToArray();
            }
        }

        public Task<string> RecognizeAsync()
        {
            return Task.FromResult<string>(string.Empty);
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                StopListeningAsync().Wait();
                _httpClient?.Dispose();
                _disposed = true;
            }
        }

        private class AzureSpeechResult
        {
            [JsonProperty("RecognitionStatus")]
            public string? RecognitionStatus { get; set; }

            [JsonProperty("DisplayText")]
            public string? DisplayText { get; set; }

            [JsonProperty("Offset")]
            public long Offset { get; set; }

            [JsonProperty("Duration")]
            public long Duration { get; set; }
        }
    }
}

