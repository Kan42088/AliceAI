namespace AliceAI.Models
{
    public enum SpeechToTextProvider
    {
        WindowsSpeechRecognition,  // Offline, built-in Windows
        AzureSpeechService,        // Online, 5 hours/month free
        GoogleCloudSpeech,         // Online, 60 minutes/month free
        Vosk                       // Offline, requires model (x64 only)
    }
}


