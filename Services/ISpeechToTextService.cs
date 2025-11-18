using System;
using System.Threading.Tasks;

namespace AliceAI.Services
{
    public interface ISpeechToTextService
    {
        Task<string> RecognizeAsync();
        Task StartListeningAsync();
        Task StopListeningAsync();
        bool IsListening { get; }
        event EventHandler<string>? TextRecognized;
        event EventHandler<string>? ErrorOccurred;
    }
}

