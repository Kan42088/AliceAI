using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using AliceAI.Services;
using AliceAI;
using AliceAI.Models;
using System.Windows;
using AliceAI.Dialogs;

namespace AliceAI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ISpeechToTextService _speechToTextService;
        private readonly IChatGptService _chatGptService;
        private readonly ITextToSpeechService _textToSpeechService;
        private AppSettings _settings;

        private string _statusMessage = "Sẵn sàng";
        private string _currentUserMessage = string.Empty;
        private string _currentAssistantMessage = string.Empty;
        private bool _isListening;
        private bool _isProcessing;
        private string _apiKey = string.Empty;

        public ObservableCollection<ConversationMessage> Messages { get; }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string CurrentUserMessage
        {
            get => _currentUserMessage;
            set => SetProperty(ref _currentUserMessage, value);
        }

        public string CurrentAssistantMessage
        {
            get => _currentAssistantMessage;
            set => SetProperty(ref _currentAssistantMessage, value);
        }

        public bool IsListening
        {
            get => _isListening;
            set => SetProperty(ref _isListening, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set => SetProperty(ref _isProcessing, value);
        }

        public string ApiKey
        {
            get => _apiKey;
            set
            {
                SetProperty(ref _apiKey, value);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _chatGptService.SetApiKey(value);
                    _settings.OpenAIApiKey = value;
                    _settings.Save();
                }
            }
        }

        public ICommand StartListeningCommand { get; }
        public ICommand StopListeningCommand { get; }
        public ICommand SendMessageCommand { get; }
        public ICommand SetApiKeyCommand { get; }
        public ICommand SettingsCommand { get; }

        public MainViewModel(
            ISpeechToTextService speechToTextService,
            IChatGptService chatGptService,
            ITextToSpeechService textToSpeechService,
            AppSettings settings)
        {
            _speechToTextService = speechToTextService;
            _chatGptService = chatGptService;
            _textToSpeechService = textToSpeechService;
            _settings = settings;

            Messages = new ObservableCollection<ConversationMessage>();

            StartListeningCommand = new RelayCommand(async () => await StartListeningAsync(), () => !IsListening && !IsProcessing);
            StopListeningCommand = new RelayCommand(async () => await StopListeningAsync(), () => IsListening);
            SendMessageCommand = new RelayCommand(async () => await SendMessageAsync(), () => !string.IsNullOrWhiteSpace(CurrentUserMessage) && !IsProcessing);
            SetApiKeyCommand = new RelayCommand(() => ShowApiKeyDialog(), () => true);
            SettingsCommand = new RelayCommand(() => ShowSettingsDialog(), () => true);

            // Subscribe to events
            _speechToTextService.TextRecognized += OnTextRecognized;
            _speechToTextService.ErrorOccurred += OnErrorOccurred;

            // Load OpenAI API key if exists
            if (!string.IsNullOrEmpty(_settings.OpenAIApiKey))
            {
                ApiKey = _settings.OpenAIApiKey;
            }
        }

        private async Task StartListeningAsync()
        {
            try
            {
                StatusMessage = "Đang nghe...";
                IsListening = true;
                await _speechToTextService.StartListeningAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
                IsListening = false;
                MessageBox.Show($"Không thể bắt đầu nghe: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task StopListeningAsync()
        {
            try
            {
                await _speechToTextService.StopListeningAsync();
                IsListening = false;
                StatusMessage = "Đã dừng nghe";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
                IsListening = false;
            }
        }

        private void OnTextRecognized(object? sender, string text)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                CurrentUserMessage = text;
                Messages.Add(new ConversationMessage
                {
                    Type = AliceAI.MessageType.User,
                    Content = text,
                    Timestamp = DateTime.Now
                });

                // Automatically process the message
                _ = ProcessMessageAsync(text);
            });
        }

        private void OnErrorOccurred(object? sender, string error)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                StatusMessage = $"Lỗi: {error}";
                IsListening = false;
            });
        }

        private async Task ProcessMessageAsync(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return;
            }

            try
            {
                IsProcessing = true;
                StatusMessage = "Đang xử lý...";

                // Get response from ChatGPT
                var response = await _chatGptService.GetResponseAsync(userMessage);

                CurrentAssistantMessage = response;
                Messages.Add(new ConversationMessage
                {
                    Type = AliceAI.MessageType.Assistant,
                    Content = response,
                    Timestamp = DateTime.Now
                });

                StatusMessage = "Đang phát âm...";

                // Speak the response
                await _textToSpeechService.SpeakAsync(response);

                StatusMessage = "Hoàn thành";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
                MessageBox.Show($"Không thể xử lý tin nhắn: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(CurrentUserMessage))
            {
                return;
            }

            var message = CurrentUserMessage;
            CurrentUserMessage = string.Empty;

            await ProcessMessageAsync(message);
        }

        private void ShowApiKeyDialog()
        {
            var dialog = new ApiKeyDialog(_apiKey);
            if (dialog.ShowDialog() == true)
            {
                ApiKey = dialog.ApiKey;
                StatusMessage = "API Key đã được cập nhật";
            }
        }

        private void ShowSettingsDialog()
        {
            var dialog = new SettingsDialog(
                _settings.SpeechToTextProvider,
                _settings.AzureSpeechApiKey,
                _settings.AzureSpeechRegion,
                _settings.GoogleCloudSpeechApiKey);

            if (dialog.ShowDialog() == true)
            {
                // Update settings
                _settings.SpeechToTextProvider = dialog.SelectedProvider;
                _settings.AzureSpeechApiKey = dialog.AzureApiKey;
                _settings.AzureSpeechRegion = dialog.AzureRegion;
                _settings.GoogleCloudSpeechApiKey = dialog.GoogleApiKey;
                _settings.Save();

                // Recreate STT service
                var oldService = _speechToTextService;
                _speechToTextService = SpeechToTextServiceFactory.CreateService(
                    _settings.SpeechToTextProvider,
                    _settings.AzureSpeechApiKey,
                    _settings.AzureSpeechRegion);

                // Configure service if needed
                if (_speechToTextService is AzureSpeechToTextService azureService && !string.IsNullOrEmpty(_settings.AzureSpeechApiKey))
                {
                    azureService.SetApiKey(_settings.AzureSpeechApiKey, _settings.AzureSpeechRegion ?? "eastasia");
                }
                else if (_speechToTextService is GoogleCloudSpeechToTextService googleService && !string.IsNullOrEmpty(_settings.GoogleCloudSpeechApiKey))
                {
                    googleService.SetApiKey(_settings.GoogleCloudSpeechApiKey);
                }

                // Unsubscribe from old service
                oldService.TextRecognized -= OnTextRecognized;
                oldService.ErrorOccurred -= OnErrorOccurred;

                // Subscribe to new service
                _speechToTextService.TextRecognized += OnTextRecognized;
                _speechToTextService.ErrorOccurred += OnErrorOccurred;

                // Dispose old service
                if (oldService is IDisposable disposable)
                {
                    disposable.Dispose();
                }

                var providerName = dialog.SelectedProvider switch
                {
                    SpeechToTextProvider.WindowsSpeechRecognition => "Windows Speech Recognition",
                    SpeechToTextProvider.AzureSpeechService => "Azure Speech Service",
                    SpeechToTextProvider.GoogleCloudSpeech => "Google Cloud Speech",
                    SpeechToTextProvider.Vosk => "VOSK",
                    _ => "Unknown"
                };
                StatusMessage = $"Đã chuyển sang {providerName}";
            }
        }
    }
}

