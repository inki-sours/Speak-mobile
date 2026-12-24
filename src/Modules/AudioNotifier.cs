using System.Media;

namespace GovorunMobileTerminal.Modules;

public sealed class AudioNotifier : IDisposable
{
    public const string BeepPath = "media/beep.wav";
    public const string ErrorPath = "media/error.wav";
    public const string WelcomePath = "media/welcome.wav";
    public const string SuccessPath = "media/topup_success.wav";

    private readonly SoundPlayer _player = new();

    public void PlayBeep() => Play(BeepPath);

    public void PlayError() => Play(ErrorPath);

    public void PlayWelcome() => Play(WelcomePath);

    public void PlayTopUpSuccess() => Play(SuccessPath);

    public void Play(string relativePath)
    {
        try
        {
            string fullPath = ResolvePath(relativePath);
            if (!File.Exists(fullPath))
            {
                return;
            }

            _player.SoundLocation = fullPath;
            _player.Play();
        }
        catch
        {
            // Ignore audio playback errors so terminal UI remains responsive.
        }
    }

    private static string ResolvePath(string relativePath)
    {
        if (File.Exists(relativePath))
        {
            return relativePath;
        }

        return Path.Combine(AppContext.BaseDirectory, relativePath);
    }

    public void Dispose()
    {
        _player.Dispose();
    }
}
