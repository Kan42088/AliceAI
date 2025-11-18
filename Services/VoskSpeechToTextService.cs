using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NAudio.Wave;
using Newtonsoft.Json.Linq;
using Vosk;

namespace AliceAI.Services
{
    public class VoskSpeechToTextService : ISpeechToTextService, IDisposable
    {
        private Model? _model;
        private VoskRecognizer? _recognizer;
        private WaveInEvent? _waveIn;
        private bool _isListening;
        private readonly string _modelPath;
        private bool _disposed = false;

        public bool IsListening => _isListening;
        public event EventHandler<string>? TextRecognized;
        public event EventHandler<string>? ErrorOccurred;

        public VoskSpeechToTextService(string? modelPath = null)
        {
            if (string.IsNullOrEmpty(modelPath))
            {
                // Try to find the model in common locations
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var possiblePaths = new[]
                {
                    Path.Combine(baseDir, "Models", "vosk-model-small-vn-0.4"),
                    Path.Combine(baseDir, "Models", "vosk-model-small-vi-0.4"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Models", "vosk-model-small-vn-0.4"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Models", "vosk-model-small-vi-0.4"),
                    "Models/vosk-model-small-vn-0.4",
                    "Models/vosk-model-small-vi-0.4"
                };

                foreach (var path in possiblePaths)
                {
                    if (Directory.Exists(path))
                    {
                        _modelPath = path;
                        return;
                    }
                }

                // Default fallback
                _modelPath = "Models/vosk-model-small-vn-0.4";
            }
            else
            {
                _modelPath = modelPath;
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                if (!Directory.Exists(_modelPath))
                {
                    var error = $"VOSK model not found at: {_modelPath}. Please download the Vietnamese model from https://alphacephei.com/vosk/models";
                    ErrorOccurred?.Invoke(this, error);
                    throw new DirectoryNotFoundException(error);
                }

                await Task.Run(() =>
                {
                    _model = new Model(_modelPath);
                    _recognizer = new VoskRecognizer(_model, 16000.0f);
                    _recognizer.SetMaxAlternatives(0);
                    _recognizer.SetWords(true);
                });
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to initialize VOSK: {ex.Message}");
                throw;
            }
        }

        public async Task StartListeningAsync()
        {
            if (_isListening)
            {
                return;
            }

            if (_model == null || _recognizer == null)
            {
                await InitializeAsync();
            }

            try
            {
                _waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(16000, 1)
                };

                _waveIn.DataAvailable += OnDataAvailable;
                _waveIn.StartRecording();
                _isListening = true;
            }
            catch (System.BadImageFormatException ex)
            {
                var arch = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture;
                var error = $"Lỗi kiến trúc: VOSK DLL không khớp với kiến trúc ứng dụng ({arch}). " +
                           $"VOSK có thể không hỗ trợ ARM64. Chi tiết: {ex.Message}";
                ErrorOccurred?.Invoke(this, error);
                _isListening = false;
                throw new InvalidOperationException(error, ex);
            }
            catch (Exception ex)
            {
                var error = $"Không thể bắt đầu nghe: {ex.Message}";
                if (ex.Message.Contains("0x8007000B") || ex.Message.Contains("incorrect format"))
                {
                    var arch = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture;
                    error = $"Lỗi kiến trúc: VOSK DLL không khớp với kiến trúc ứng dụng ({arch}). " +
                           $"VOSK có thể không hỗ trợ ARM64. Chi tiết: {ex.Message}";
                }
                ErrorOccurred?.Invoke(this, error);
                _isListening = false;
                throw;
            }
        }

        public Task StopListeningAsync()
        {
            if (_waveIn != null)
            {
                _waveIn.StopRecording();
                _waveIn.DataAvailable -= OnDataAvailable;
                _waveIn.Dispose();
                _waveIn = null;
            }

            _isListening = false;

            // Get final result
            if (_recognizer != null)
            {
                try
                {
                    var finalResult = _recognizer.FinalResult();
                    var jsonResult = JObject.Parse(finalResult);
                    var text = jsonResult["text"]?.ToString();

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        TextRecognized?.Invoke(this, text);
                    }
                }
                catch (Exception ex)
                {
                    // Ignore errors when getting final result
                }
            }

            return Task.CompletedTask;
        }

        public Task<string> RecognizeAsync()
        {
            // This method can be used for one-time recognition
            // For continuous recognition, use StartListeningAsync
            return Task.FromResult<string>(string.Empty);
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (_recognizer == null || !_isListening) return;

            try
            {
                if (_recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                {
                    var result = _recognizer.Result();
                    var jsonResult = JObject.Parse(result);
                    var text = jsonResult["text"]?.ToString();

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        TextRecognized?.Invoke(this, text);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Recognition error: {ex.Message}");
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                StopListeningAsync().Wait();
                _recognizer?.Dispose();
                _model?.Dispose();
                _disposed = true;
            }
        }
    }
}

