using System.Windows;

namespace AliceAI.Dialogs
{
    public partial class ApiKeyDialog : Window
    {
        public string ApiKey { get; private set; }

        public ApiKeyDialog(string currentApiKey = "")
        {
            InitializeComponent();
            ApiKey = currentApiKey;
            
            // Set current API key if provided
            if (!string.IsNullOrEmpty(currentApiKey))
            {
                ApiKeyPasswordBox.Password = currentApiKey;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ApiKey = ApiKeyPasswordBox.Password;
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


