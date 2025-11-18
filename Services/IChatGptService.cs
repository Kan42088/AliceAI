using System.Threading.Tasks;

namespace AliceAI.Services
{
    public interface IChatGptService
    {
        Task<string> GetResponseAsync(string userMessage);
        void SetApiKey(string apiKey);
        bool IsConfigured { get; }
    }
}


