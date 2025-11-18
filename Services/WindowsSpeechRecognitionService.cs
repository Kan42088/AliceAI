using System;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Threading.Tasks;

namespace AliceAI.Services
{
    public class WindowsSpeechRecognitionService : ISpeechToTextService, IDisposable
    {
        private SpeechRecognitionEngine? _recognizer;
        private bool _isListening;
        private bool _disposed = false;
        private CultureInfo? _culture;

        public bool IsListening => _isListening;
        public event EventHandler<string>? TextRecognized;
        public event EventHandler<string>? ErrorOccurred;

        public WindowsSpeechRecognitionService(CultureInfo? culture = null)
        {
            _culture = culture ?? new CultureInfo("vi-VN"); // Default to Vietnamese
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                // Try to find installed recognition engine
                System.Collections.ObjectModel.ReadOnlyCollection<RecognizerInfo>? installedEngines = null;
                try
                {
                    installedEngines = SpeechRecognitionEngine.InstalledRecognizers();
                }
                catch (NullReferenceException)
                {
                    var error = "System.Speech.Recognition không khả dụng trên hệ thống này. " +
                               "Có thể do:\n" +
                               "1. Chỉ cài 'Basic speech recognition' - cần cài đặt đầy đủ Speech Recognition\n" +
                               "2. Windows 11 ARM64 có thể không hỗ trợ đầy đủ System.Speech.Recognition\n" +
                               "Giải pháp: Sử dụng Azure Speech Service hoặc Google Cloud Speech (cần API key)";
                    ErrorOccurred?.Invoke(this, error);
                    _recognizer = null;
                    return;
                }
                catch (Exception ex)
                {
                    var error = $"Lỗi khi kiểm tra Speech Recognition Engines: {ex.Message}";
                    ErrorOccurred?.Invoke(this, error);
                    _recognizer = null;
                    return;
                }

                if (installedEngines == null || installedEngines.Count == 0)
                {
                    var error = "Không tìm thấy Speech Recognition Engine nào. " +
                               "Vui lòng:\n" +
                               "1. Mở Settings > Time & Language > Language & region\n" +
                               "2. Click vào ngôn ngữ > Options\n" +
                               "3. Trong phần 'Speech recognition', đảm bảo đã cài đặt đầy đủ (không chỉ Basic)\n" +
                               "4. Nếu chỉ có 'Basic speech recognition', bạn cần cài đặt Speech Recognition đầy đủ";
                    ErrorOccurred?.Invoke(this, error);
                    _recognizer = null;
                    return;
                }
                
                // Try Vietnamese first, then fallback to English
                var engine = installedEngines.FirstOrDefault(e => 
                    e.Culture.Name.StartsWith("vi", StringComparison.OrdinalIgnoreCase)) 
                    ?? installedEngines.FirstOrDefault(e => 
                        e.Culture.Name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                    ?? installedEngines.FirstOrDefault();

                if (engine == null)
                {
                    var error = "Không tìm thấy Speech Recognition Engine phù hợp. " +
                               $"Tìm thấy {installedEngines.Count} engine(s) nhưng không tương thích.";
                    ErrorOccurred?.Invoke(this, error);
                    _recognizer = null;
                    return;
                }

                _recognizer = new SpeechRecognitionEngine(engine);
                _culture = engine.Culture;

                // Create grammar for dictation
                var dictationGrammar = new DictationGrammar();
                _recognizer.LoadGrammar(dictationGrammar);

                // Set up event handlers
                _recognizer.SpeechRecognized += OnSpeechRecognized;
                _recognizer.SpeechRecognitionRejected += OnSpeechRecognitionRejected;
                _recognizer.RecognizeCompleted += OnRecognizeCompleted;
            }
            catch (Exception ex)
            {
                var error = $"Lỗi khởi tạo Windows Speech Recognition: {ex.Message}\n" +
                           "Có thể System.Speech.Recognition không tương thích với Windows 11 ARM64.\n" +
                           "Giải pháp: Sử dụng Azure Speech Service hoặc Google Cloud Speech trong Settings của ứng dụng.";
                ErrorOccurred?.Invoke(this, error);
                _recognizer?.Dispose();
                _recognizer = null;
            }
        }

        public async Task StartListeningAsync()
        {
            if (_isListening)
            {
                return;
            }

            if (_recognizer == null)
            {
                // Thử khởi tạo lại
                Initialize();
                
                if (_recognizer == null)
                {
                    var error = "Speech Recognition Engine chưa được khởi tạo. " +
                               "Vui lòng cài đặt Speech Recognition Language Pack từ Settings > Language > Options > Download (Speech).";
                    ErrorOccurred?.Invoke(this, error);
                    throw new InvalidOperationException(error);
                }
            }

            try
            {
                await Task.Run(() =>
                {
                    _recognizer?.SetInputToDefaultAudioDevice();
                    _recognizer?.RecognizeAsync(RecognizeMode.Multiple);
                });
                _isListening = true;
            }
            catch (Exception ex)
            {
                var error = $"Không thể bắt đầu nghe: {ex.Message}";
                ErrorOccurred?.Invoke(this, error);
                _isListening = false;
                throw;
            }
        }

        public Task StopListeningAsync()
        {
            if (_recognizer != null && _isListening)
            {
                _recognizer.RecognizeAsyncStop();
                _recognizer.RecognizeAsyncCancel();
                _isListening = false;
            }

            return Task.CompletedTask;
        }

        private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(e.Result.Text))
            {
                TextRecognized?.Invoke(this, e.Result.Text);
            }
        }

        private void OnSpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            // Ignore rejected results
        }

        private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                ErrorOccurred?.Invoke(this, $"Recognition error: {e.Error.Message}");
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
                _recognizer?.Dispose();
                _disposed = true;
            }
        }
    }
}
