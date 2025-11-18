using System;
using System.Windows;
using AliceAI.ViewModels;
using AliceAI.Services;
using AliceAI.Models;

namespace AliceAI
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }
        private AppSettings _settings;

        public MainWindow()
        {
            InitializeComponent();

            // Load settings
            _settings = AppSettings.Load();

            // Initialize services based on settings
            var speechToTextService = SpeechToTextServiceFactory.CreateService(
                _settings.SpeechToTextProvider,
                _settings.AzureSpeechApiKey,
                _settings.AzureSpeechRegion);

            // Configure service if needed
            if (speechToTextService is AzureSpeechToTextService azureService && !string.IsNullOrEmpty(_settings.AzureSpeechApiKey))
            {
                azureService.SetApiKey(_settings.AzureSpeechApiKey, _settings.AzureSpeechRegion ?? "eastasia");
            }
            else if (speechToTextService is GoogleCloudSpeechToTextService googleService && !string.IsNullOrEmpty(_settings.GoogleCloudSpeechApiKey))
            {
                googleService.SetApiKey(_settings.GoogleCloudSpeechApiKey);
            }

            var chatGptService = new ChatGptService();
            if (!string.IsNullOrEmpty(_settings.OpenAIApiKey))
            {
                chatGptService.SetApiKey(_settings.OpenAIApiKey);
            }

            var textToSpeechService = new WindowsTextToSpeechService();

            // Initialize ViewModel
            ViewModel = new MainViewModel(speechToTextService, chatGptService, textToSpeechService, _settings);
            DataContext = ViewModel;
        }

        protected override void OnClosed(EventArgs e)
        {
            // Save settings
            _settings?.Save();

            // Cleanup resources
            if (ViewModel != null)
            {
                // Dispose services if needed
            }
            base.OnClosed(e);
        }
    }
}

