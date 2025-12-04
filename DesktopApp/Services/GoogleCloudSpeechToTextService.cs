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
    public class GoogleCloudSpeechToTextService : ISpeechToTextService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private WaveInEvent? _waveIn;
        private MemoryStream? _audioStream;
        private bool _isListening;
        private bool _disposed = false;
        private string? _apiKey;

        public bool IsListening => _isListening;
        public event EventHandler<string>? TextRecognized;
        public event EventHandler<string>? ErrorOccurred;

        public GoogleCloudSpeechToTextService(string? apiKey = null)
        {
            _httpClient = new HttpClient();
            _apiKey = apiKey;
        }

        public void SetApiKey(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task StartListeningAsync()
        {
            if (_isListening || string.IsNullOrEmpty(_apiKey))
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    ErrorOccurred?.Invoke(this, "Google Cloud Speech API key is not set. Please configure it in settings.");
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
                // Convert to base64
                var base64Audio = Convert.ToBase64String(audioData);

                // Create request to Google Cloud Speech-to-Text API
                var requestBody = new
                {
                    config = new
                    {
                        encoding = "LINEAR16",
                        sampleRateHertz = 16000,
                        languageCode = "vi-VN",
                        enableAutomaticPunctuation = true
                    },
                    audio = new
                    {
                        content = base64Audio
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = $"https://speech.googleapis.com/v1/speech:recognize?key={_apiKey}";
                var response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<GoogleSpeechResult>(responseBody);

                if (result?.Results != null && result.Results.Length > 0)
                {
                    var transcript = result.Results[0].Alternatives[0].Transcript;
                    if (!string.IsNullOrEmpty(transcript))
                    {
                        TextRecognized?.Invoke(this, transcript);
                    }
                }
                else
                {
                    ErrorOccurred?.Invoke(this, "No speech was detected.");
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to process audio: {ex.Message}");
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

        private class GoogleSpeechResult
        {
            [JsonProperty("results")]
            public Result[]? Results { get; set; }
        }

        private class Result
        {
            [JsonProperty("alternatives")]
            public Alternative[]? Alternatives { get; set; }
        }

        private class Alternative
        {
            [JsonProperty("transcript")]
            public string? Transcript { get; set; }

            [JsonProperty("confidence")]
            public double Confidence { get; set; }
        }
    }
}


