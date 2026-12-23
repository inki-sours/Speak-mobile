using System.Text;

namespace GovorunMobileTerminal.Modules;

public sealed class InstructionViewer
{
    public const string InstructionPath = "help/instruction.txt";
    public const string TariffsPath = "help/tariffs.txt";

    private readonly RichTextBox _viewer;
    private string _currentPath = string.Empty;

    public bool IsVisible => _viewer.Visible;

    public InstructionViewer(RichTextBox viewer)
    {
        _viewer = viewer;
    }

    public void LoadDocument(string relativePath)
    {
        string resolvedPath = ResolvePath(relativePath);
        _currentPath = relativePath;

        if (!File.Exists(resolvedPath))
        {
            _viewer.Text = $"Файл справки не найден: {relativePath}";
            return;
        }

        _viewer.Text = File.ReadAllText(resolvedPath, Encoding.UTF8);
        _viewer.SelectionStart = 0;
        _viewer.ScrollToCaret();
    }

    public void ToggleHelp()
        => ToggleHelp(InstructionPath);

    public void ToggleHelp(string relativePath)
    {
        if (_viewer.Visible && string.Equals(_currentPath, relativePath, StringComparison.OrdinalIgnoreCase))
        {
            Hide();
            return;
        }

        if (string.Equals(relativePath, InstructionPath, StringComparison.OrdinalIgnoreCase))
        {
            LoadCombinedHelp();
        }
        else
        {
            LoadDocument(relativePath);
        }

        _viewer.Visible = true;
        _viewer.BringToFront();
    }

    public void Hide()
    {
        _viewer.Visible = false;
    }

    private void LoadCombinedHelp()
    {
        _currentPath = InstructionPath;
        string instructionFile = ResolvePath(InstructionPath);
        string tariffsFile = ResolvePath(TariffsPath);

        var sb = new StringBuilder();
        if (File.Exists(instructionFile))
        {
            sb.AppendLine(File.ReadAllText(instructionFile, Encoding.UTF8));
        }
        else
        {
            sb.AppendLine($"Файл справки не найден: {InstructionPath}");
        }

        if (File.Exists(tariffsFile))
        {
            sb.AppendLine();
            sb.AppendLine(File.ReadAllText(tariffsFile, Encoding.UTF8));
        }

        _viewer.Text = sb.ToString();
        _viewer.SelectionStart = 0;
        _viewer.ScrollToCaret();
    }

    private static string ResolvePath(string relativePath)
    {
        if (File.Exists(relativePath))
        {
            return relativePath;
        }

        return Path.Combine(AppContext.BaseDirectory, relativePath);
    }
}
