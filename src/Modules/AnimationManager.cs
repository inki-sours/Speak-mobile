namespace GovorunMobileTerminal.Modules;

public sealed class AnimationManager : IDisposable
{
    public const int TickIntervalMs = 120;
    public const int IdleHintMaxTicks = 25;
    public const string ProgressFramesDirectory = "media/progress_frames";

    private enum AnimationMode
    {
        None,
        IdleHint,
        Progress
    }

    private readonly System.Windows.Forms.Timer _timer;
    private readonly Label _hintLabel;
    private readonly PictureBox _progressPictureBox;
    private readonly List<Image> _frames = [];

    private AnimationMode _mode = AnimationMode.None;
    private int _tickCount;
    private int _frameIndex;
    private Action? _onProgressCompleted;

    public bool IsProgressRunning => _mode == AnimationMode.Progress;

    public AnimationManager(
        System.Windows.Forms.Timer timer,
        Label hintLabel,
        PictureBox progressPictureBox)
    {
        _timer = timer;
        _hintLabel = hintLabel;
        _progressPictureBox = progressPictureBox;

        _timer.Interval = TickIntervalMs;
        _timer.Tick += OnTick;

        LoadFrames();
    }

    private void LoadFrames()
    {
        string dir = Directory.Exists(ProgressFramesDirectory)
            ? ProgressFramesDirectory
            : Path.Combine(AppContext.BaseDirectory, ProgressFramesDirectory);

        if (!Directory.Exists(dir))
        {
            return;
        }

        string[] files = Directory.GetFiles(dir, "*.png");
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);

        foreach (string file in files)
        {
            try
            {
                using var stream = File.OpenRead(file);
                using var raw = Image.FromStream(stream);
                _frames.Add(new Bitmap(raw));
            }
            catch
            {
                // Skip unreadable frame files.
            }
        }
    }

    public void StartIdleHint()
    {
        _mode = AnimationMode.IdleHint;
        _tickCount = 0;
        _onProgressCompleted = null;
        _hintLabel.Visible = true;
        _hintLabel.ForeColor = Color.FromArgb(75, 85, 99);

        if (_frames.Count > 0)
        {
            _progressPictureBox.Image = _frames[0];
        }

        _timer.Start();
    }

    public void StartProgress(Action? onCompleted = null)
    {
        _mode = AnimationMode.Progress;
        _tickCount = 0;
        _frameIndex = 0;
        _onProgressCompleted = onCompleted;
        _hintLabel.Visible = true;
        _hintLabel.ForeColor = Color.FromArgb(31, 41, 55);

        if (_frames.Count > 0)
        {
            _progressPictureBox.Image = _frames[0];
        }

        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        _mode = AnimationMode.None;
        _onProgressCompleted = null;
        _hintLabel.Visible = true;
        _hintLabel.ForeColor = Color.FromArgb(75, 85, 99);

        if (_frames.Count > 0)
        {
            _progressPictureBox.Image = _frames[0];
        }
    }

    public void OnTick(object? sender, EventArgs e)
    {
        _tickCount++;

        if (_mode == AnimationMode.IdleHint)
        {
            if (_tickCount >= IdleHintMaxTicks)
            {
                Stop();
                return;
            }

            if (_tickCount % 5 == 0)
            {
                _hintLabel.ForeColor = _hintLabel.ForeColor == Color.FromArgb(75, 85, 99)
                    ? Color.FromArgb(17, 24, 39)
                    : Color.FromArgb(75, 85, 99);
            }

            return;
        }

        if (_mode == AnimationMode.Progress)
        {
            if (_frames.Count == 0)
            {
                if (_tickCount >= 8)
                {
                    CompleteProgress();
                }

                return;
            }

            if (_frameIndex < _frames.Count)
            {
                _progressPictureBox.Image = _frames[_frameIndex];
                _frameIndex++;
            }
            else
            {
                CompleteProgress();
            }
        }
    }

    private void CompleteProgress()
    {
        Action? callback = _onProgressCompleted;
        Stop();
        callback?.Invoke();
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;

        foreach (Image frame in _frames)
        {
            frame.Dispose();
        }

        _frames.Clear();
    }
}
