using System;
using AliceAI.Models;

namespace AliceAI.Services
{
    public static class SpeechToTextServiceFactory
    {
        public static ISpeechToTextService CreateService(
            SpeechToTextProvider provider,
            string? apiKey = null,
            string? region = null)
        {
            return provider switch
            {
                SpeechToTextProvider.WindowsSpeechRecognition => new WindowsSpeechRecognitionService(),
                SpeechToTextProvider.AzureSpeechService => new AzureSpeechToTextService(apiKey, region),
                SpeechToTextProvider.GoogleCloudSpeech => new GoogleCloudSpeechToTextService(apiKey),
                SpeechToTextProvider.Vosk => new VoskSpeechToTextService(),
                _ => throw new ArgumentException($"Unsupported provider: {provider}")
            };
        }
    }
}


