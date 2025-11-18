using System;
using System.Windows;
using AliceAI.Models;

namespace AliceAI.Dialogs
{
    public partial class SettingsDialog : Window
    {
        public SpeechToTextProvider SelectedProvider { get; private set; }
        public string? AzureApiKey { get; private set; }
        public string? AzureRegion { get; private set; }
        public string? GoogleApiKey { get; private set; }

        public SettingsDialog(
            SpeechToTextProvider currentProvider,
            string? azureApiKey = null,
            string? azureRegion = null,
            string? googleApiKey = null)
        {
            InitializeComponent();

            SelectedProvider = currentProvider;
            AzureApiKey = azureApiKey;
            AzureRegion = azureRegion;
            GoogleApiKey = googleApiKey;

            // Initialize ComboBox
            ProviderComboBox.Items.Clear();
            ProviderComboBox.Items.Add(new { Value = SpeechToTextProvider.WindowsSpeechRecognition, DisplayName = "Windows Speech Recognition (Offline, Miễn phí)" });
            ProviderComboBox.Items.Add(new { Value = SpeechToTextProvider.AzureSpeechService, DisplayName = "Azure Speech Service (Online, 5 giờ/tháng miễn phí)" });
            ProviderComboBox.Items.Add(new { Value = SpeechToTextProvider.GoogleCloudSpeech, DisplayName = "Google Cloud Speech (Online, 60 phút/tháng miễn phí)" });
            ProviderComboBox.Items.Add(new { Value = SpeechToTextProvider.Vosk, DisplayName = "VOSK (Offline, Chỉ x64)" });

            // Set selected value
            foreach (var item in ProviderComboBox.Items)
            {
                var prop = item.GetType().GetProperty("Value");
                if (prop != null && prop.GetValue(item)?.Equals(currentProvider) == true)
                {
                    ProviderComboBox.SelectedItem = item;
                    break;
                }
            }

            // Set current values
            if (!string.IsNullOrEmpty(azureApiKey))
            {
                AzureApiKeyBox.Password = azureApiKey;
            }
            if (!string.IsNullOrEmpty(azureRegion))
            {
                AzureRegionBox.Text = azureRegion;
            }
            if (!string.IsNullOrEmpty(googleApiKey))
            {
                GoogleApiKeyBox.Password = googleApiKey;
            }

            // Update visibility
            UpdateProviderSettings();
        }

        private void ProviderComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ProviderComboBox.SelectedItem != null)
            {
                var selectedItem = ProviderComboBox.SelectedItem;
                var prop = selectedItem.GetType().GetProperty("Value");
                if (prop != null)
                {
                    SelectedProvider = (SpeechToTextProvider)prop.GetValue(selectedItem)!;
                    UpdateProviderSettings();
                }
            }
        }

        private void UpdateProviderSettings()
        {
            // Hide all panels
            AzureSettingsPanel.Visibility = Visibility.Collapsed;
            GoogleSettingsPanel.Visibility = Visibility.Collapsed;
            WindowsSettingsPanel.Visibility = Visibility.Collapsed;
            VoskSettingsPanel.Visibility = Visibility.Collapsed;

            // Show appropriate panel
            switch (SelectedProvider)
            {
                case SpeechToTextProvider.AzureSpeechService:
                    AzureSettingsPanel.Visibility = Visibility.Visible;
                    break;
                case SpeechToTextProvider.GoogleCloudSpeech:
                    GoogleSettingsPanel.Visibility = Visibility.Visible;
                    break;
                case SpeechToTextProvider.WindowsSpeechRecognition:
                    WindowsSettingsPanel.Visibility = Visibility.Visible;
                    break;
                case SpeechToTextProvider.Vosk:
                    VoskSettingsPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Get selected provider
            if (ProviderComboBox.SelectedItem != null)
            {
                var selectedItem = ProviderComboBox.SelectedItem;
                var prop = selectedItem.GetType().GetProperty("Value");
                if (prop != null)
                {
                    SelectedProvider = (SpeechToTextProvider)prop.GetValue(selectedItem)!;
                }
            }

            // Validate and get API keys
            if (SelectedProvider == SpeechToTextProvider.AzureSpeechService)
            {
                if (string.IsNullOrWhiteSpace(AzureApiKeyBox.Password))
                {
                    MessageBox.Show("Vui lòng nhập Azure Speech API Key.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                AzureApiKey = AzureApiKeyBox.Password;
                AzureRegion = AzureRegionBox.Text;
            }
            else if (SelectedProvider == SpeechToTextProvider.GoogleCloudSpeech)
            {
                if (string.IsNullOrWhiteSpace(GoogleApiKeyBox.Password))
                {
                    MessageBox.Show("Vui lòng nhập Google Cloud Speech API Key.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                GoogleApiKey = GoogleApiKeyBox.Password;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

