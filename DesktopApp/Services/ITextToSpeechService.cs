using System.Threading.Tasks;

namespace AliceAI.Services
{
    public interface ITextToSpeechService
    {
        Task SpeakAsync(string text);
        Task StopSpeakingAsync();
        bool IsSpeaking { get; }
        void SetVoice(string voiceName);
        void SetRate(int rate); // -10 to 10
        void SetVolume(int volume); // 0 to 100
    }
}


