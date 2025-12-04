using System;
using System.Globalization;
using System.Linq;
using System.Speech.Synthesis;
using System.Threading.Tasks;

namespace AliceAI.Services
{
    public class WindowsTextToSpeechService : ITextToSpeechService, IDisposable
    {
        private SpeechSynthesizer? _synthesizer;
        private bool _disposed = false;

        public bool IsSpeaking => _synthesizer?.State == SynthesizerState.Speaking;

        public WindowsTextToSpeechService()
        {
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                _synthesizer = new SpeechSynthesizer();
                
                // Try to set Vietnamese voice if available
                try
                {
                    var voices = _synthesizer.GetInstalledVoices();
                    var vietnameseVoice = voices.FirstOrDefault(v => 
                        v.VoiceInfo.Culture.Name.StartsWith("vi", StringComparison.OrdinalIgnoreCase));

                    if (vietnameseVoice != null)
                    {
                        _synthesizer.SelectVoice(vietnameseVoice.VoiceInfo.Name);
                    }
                    else
                    {
                        // Fallback to default voice
                        _synthesizer.SelectVoiceByHints(VoiceGender.Female, VoiceAge.Adult);
                    }
                }
                catch
                {
                    // Use default voice if Vietnamese voice is not available
                }

                // Set properties only if synthesizer is valid
                if (_synthesizer != null)
                {
                    try
                    {
                        _synthesizer.Rate = 0; // Normal speed
                        _synthesizer.Volume = 100; // Maximum volume
                    }
                    catch
                    {
                        // If setting properties fails, dispose and set to null
                        _synthesizer?.Dispose();
                        _synthesizer = null;
                    }
                }
            }
            catch (Exception)
            {
                // If initialization fails completely, set to null and continue
                // The application can still run without TTS functionality
                _synthesizer?.Dispose();
                _synthesizer = null;
            }
        }

        public async Task SpeakAsync(string text)
        {
            if (_synthesizer == null || string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            try
            {
                await Task.Run(() =>
                {
                    _synthesizer?.Speak(text);
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to speak text: {ex.Message}", ex);
            }
        }

        public Task StopSpeakingAsync()
        {
            if (_synthesizer != null && _synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }

            return Task.CompletedTask;
        }

        public void SetVoice(string voiceName)
        {
            if (_synthesizer == null)
            {
                return;
            }

            try
            {
                _synthesizer.SelectVoice(voiceName);
            }
            catch
            {
                // Voice not found, ignore
            }
        }

        public void SetRate(int rate)
        {
            if (_synthesizer == null)
            {
                return;
            }

            // Rate range: -10 to 10
            _synthesizer.Rate = Math.Max(-10, Math.Min(10, rate));
        }

        public void SetVolume(int volume)
        {
            if (_synthesizer == null)
            {
                return;
            }

            // Volume range: 0 to 100
            _synthesizer.Volume = Math.Max(0, Math.Min(100, volume));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _synthesizer?.Dispose();
                _disposed = true;
            }
        }
    }
}

