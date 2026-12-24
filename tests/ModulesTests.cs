using GovorunMobileTerminal.Modules;

namespace GovorunMobileTerminal.Tests;

public class ModulesTests
{
    [Fact]
    public void InstructionViewer_LoadMissingAndToggle_WorksCorrectly()
    {
        using var rtf = new RichTextBox();
        var viewer = new InstructionViewer(rtf);

        viewer.LoadDocument("help/nonexistent_doc.txt");
        Assert.Contains("Файл справки не найден", rtf.Text);

        viewer.ToggleHelp(InstructionViewer.TariffsPath);
        Assert.True(viewer.IsVisible);
        Assert.Contains("Говорун", rtf.Text);

        // Toggling the same path again hides it.
        viewer.ToggleHelp(InstructionViewer.TariffsPath);
        Assert.False(viewer.IsVisible);
    }

    [Fact]
    public void InstructionViewer_CombinedHelp_LoadsInstructionAndTariffs()
    {
        using var rtf = new RichTextBox();
        var viewer = new InstructionViewer(rtf);

        viewer.ToggleHelp();

        Assert.True(viewer.IsVisible);
        Assert.False(string.IsNullOrWhiteSpace(rtf.Text));
        viewer.Hide();
        Assert.False(viewer.IsVisible);
    }

    [Fact]
    public void AnimationManager_StartProgressAndTick_CompletesAndStopsTimer()
    {
        using var timer = new System.Windows.Forms.Timer();
        using var label = new Label();
        using var pic = new PictureBox();
        using var manager = new AnimationManager(timer, label, pic);

        bool completed = false;
        manager.StartProgress(() => completed = true);

        Assert.True(manager.IsProgressRunning);
        Assert.True(timer.Enabled);

        for (int i = 0; i < 15 && !completed; i++)
        {
            manager.OnTick(timer, EventArgs.Empty);
        }

        Assert.True(completed);
        Assert.False(manager.IsProgressRunning);
        Assert.False(timer.Enabled);
    }

    [Fact]
    public void AnimationManager_IdleHint_StopsTimerAfterLimit()
    {
        using var timer = new System.Windows.Forms.Timer();
        using var label = new Label();
        using var pic = new PictureBox();
        using var manager = new AnimationManager(timer, label, pic);

        manager.StartIdleHint();
        Assert.True(timer.Enabled);

        for (int i = 0; i < AnimationManager.IdleHintMaxTicks + 1; i++)
        {
            manager.OnTick(timer, EventArgs.Empty);
        }

        Assert.False(timer.Enabled);
    }

    [Fact]
    public void AudioNotifier_RelativeAssetsExist_AndPlayDoesNotThrow()
    {
        using var audio = new AudioNotifier();

        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, AudioNotifier.BeepPath)));
        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, AudioNotifier.ErrorPath)));
        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, AudioNotifier.WelcomePath)));
        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, AudioNotifier.SuccessPath)));

        audio.PlayBeep();
        audio.PlayError();
    }
}
