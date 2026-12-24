using System.Globalization;
using GovorunMobileTerminal.Controllers;
using GovorunMobileTerminal.Models;
using GovorunMobileTerminal.Modules;

namespace GovorunMobileTerminal;

public partial class MainForm : Form
{
    private readonly TopUpController _controller = new();
    private readonly AudioNotifier _audio = new();
    private readonly AnimationManager _animation;
    private readonly InstructionViewer _instructionViewer;

    public MainForm()
    {
        InitializeComponent();

        _animation = new AnimationManager(tmrAnimation, lblHint, picHint);
        _instructionViewer = new InstructionViewer(rtfDoc);

        PopulatePresets();
        BindEvents();
        UpdateHistoryView();
    }

    private void PopulatePresets()
    {
        lbPresets.Items.Clear();
        foreach (decimal preset in _controller.PresetAmounts)
        {
            lbPresets.Items.Add($"{preset:N0} ₽");
        }
    }

    private void BindEvents()
    {
        Load += MainForm_Load;
        FormClosed += MainForm_FormClosed;
        KeyDown += MainForm_KeyDown;

        btnPay.Click += btnPay_Click;
        btnAdd100.Click += btnAdd100_Click;
        btnClear.Click += btnClear_Click;
        btnDelete.Click += btnDelete_Click;
        btnHelp.Click += btnHelp_Click;
        btnTariffs.Click += btnTariffs_Click;

        lbPresets.SelectedIndexChanged += LbPresets_SelectedIndexChanged;
    }

    private void btnPay_Click(object? sender, EventArgs e) => StartPaymentFlow();

    private void btnAdd100_Click(object? sender, EventArgs e) => AddAmount(100m);

    private void btnClear_Click(object? sender, EventArgs e) => ResetInput();

    private void btnDelete_Click(object? sender, EventArgs e) => RemoveSelectedTransaction();

    private void btnHelp_Click(object? sender, EventArgs e)
        => ToggleHelpDocument(InstructionViewer.InstructionPath);

    private void btnTariffs_Click(object? sender, EventArgs e)
        => ToggleHelpDocument(InstructionViewer.TariffsPath);

    private void MainForm_Load(object? sender, EventArgs e)
    {
        _audio.PlayWelcome();
        _animation.StartIdleHint();
        tbPhone.Focus();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _animation.Dispose();
        _audio.Dispose();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Enter:
                e.SuppressKeyPress = true;
                StartPaymentFlow();
                break;

            case Keys.Delete:
                if (lbHistory.Focused || !tbPhone.Focused && !tbAmount.Focused)
                {
                    e.SuppressKeyPress = true;
                    RemoveSelectedTransaction();
                }
                break;

            case Keys.F1:
                e.SuppressKeyPress = true;
                ToggleHelpDocument(InstructionViewer.InstructionPath);
                break;

            case Keys.Escape:
                e.SuppressKeyPress = true;
                if (_instructionViewer.IsVisible)
                {
                    _instructionViewer.Hide();
                    SetStatus("Справка закрыта. Можете продолжить пополнение.", isError: false);
                }
                else
                {
                    ResetInput();
                }
                break;

            case Keys.Add:
            case Keys.Oemplus:
                e.SuppressKeyPress = true;
                AddAmount(100m);
                break;
        }
    }

    private void LbPresets_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int index = lbPresets.SelectedIndex;
        if (index < 0 || index >= _controller.PresetAmounts.Count)
        {
            return;
        }

        decimal amount = _controller.PresetAmounts[index];
        tbAmount.Text = amount.ToString("0", CultureInfo.InvariantCulture);
        _audio.PlayBeep();
        SetStatus($"Выбрана быстрая сумма: {amount:N0} ₽.", isError: false);
    }

    private void AddAmount(decimal delta)
    {
        if (_animation.IsProgressRunning)
        {
            return;
        }

        decimal current = ParseAmount(tbAmount.Text, out _);
        decimal updated = Math.Min(TopUpController.MaxAmount, current + delta);
        tbAmount.Text = updated.ToString("0", CultureInfo.InvariantCulture);
        _audio.PlayBeep();
        SetStatus($"Сумма увеличена на {delta:N0} руб. -> {updated:N0} руб.", isError: false);
    }

    private void StartPaymentFlow()
    {
        if (_animation.IsProgressRunning)
        {
            return;
        }

        if (_instructionViewer.IsVisible)
        {
            _instructionViewer.Hide();
        }

        if (!_controller.ValidatePhone(tbPhone.Text, out string normalizedPhone, out string phoneError))
        {
            _audio.PlayError();
            SetStatus(phoneError, isError: true);
            tbPhone.Focus();
            return;
        }

        decimal amount = ParseAmount(tbAmount.Text, out bool validAmount);
        if (!validAmount || amount < TopUpController.MinAmount || amount > TopUpController.MaxAmount)
        {
            _audio.PlayError();
            SetStatus(
                $"Введите корректную сумму от {TopUpController.MinAmount:N0} ₽ до {TopUpController.MaxAmount:N0} ₽.",
                isError: true);
            tbAmount.Focus();
            return;
        }

        tbPhone.Text = normalizedPhone;
        SetControlsEnabled(false);
        _audio.PlayBeep();
        SetStatus($"Выполняется зачисление {amount:N0} ₽ на номер {normalizedPhone}...", isError: false);

        _animation.StartProgress(() => CompletePayment(normalizedPhone, amount));
    }

    private void CompletePayment(string normalizedPhone, decimal amount)
    {
        SetControlsEnabled(true);

        if (!_controller.ExecuteTopUp(normalizedPhone, amount, out TopUpTransaction? tx, out string error) || tx is null)
        {
            _audio.PlayError();
            SetStatus(error, isError: true);
            _animation.StartIdleHint();
            return;
        }

        _audio.PlayTopUpSuccess();
        UpdateHistoryView();
        SetStatus(
            $"Счет пополнен! Чек: {tx.PhoneNumber}, зачислено {tx.Amount:N0} руб. (комиссия {tx.Commission:N0} руб.), тариф \"{tx.TariffName}\".",
            isError: false);
        _animation.StartIdleHint();
    }

    private void RemoveSelectedTransaction()
    {
        if (_animation.IsProgressRunning)
        {
            return;
        }

        int index = lbHistory.SelectedIndex;
        if (index < 0)
        {
            _audio.PlayError();
            SetStatus("Выберите операцию в истории для удаления.", isError: true);
            return;
        }

        if (_controller.RemoveTransaction(index))
        {
            _audio.PlayBeep();
            UpdateHistoryView();
            SetStatus("Выбранная операция удалена из истории.", isError: false);
        }
    }

    private void ResetInput()
    {
        if (_animation.IsProgressRunning)
        {
            return;
        }

        tbPhone.Clear();
        tbAmount.Clear();
        lbPresets.ClearSelected();
        _audio.PlayBeep();
        SetStatus("Поля ввода очищены. Введите номер абонента \"Говорун Мобайл\".", isError: false);
        tbPhone.Focus();
    }

    private void ToggleHelpDocument(string relativePath)
    {
        _audio.PlayBeep();
        _instructionViewer.ToggleHelp(relativePath);

        if (_instructionViewer.IsVisible)
        {
            SetStatus("Открыта справочная информация. Нажмите Esc или F1 для возврата.", isError: false);
        }
        else
        {
            SetStatus("Справка закрыта.", isError: false);
        }
    }

    private void UpdateHistoryView()
    {
        lbHistory.Items.Clear();
        foreach (TopUpTransaction item in _controller.GetHistory())
        {
            lbHistory.Items.Add(item.ToString());
        }

        if (lbHistory.Items.Count > 0)
        {
            lbHistory.SelectedIndex = lbHistory.Items.Count - 1;
        }

        lblTotal.Text = $"Итого оплачено:\n{_controller.GetTotalPaid():N0} руб.";
    }

    private void SetControlsEnabled(bool enabled)
    {
        tbPhone.Enabled = enabled;
        tbAmount.Enabled = enabled;
        lbPresets.Enabled = enabled;
        btnPay.Enabled = enabled;
        btnPay.BackColor = enabled ? Color.FromArgb(31, 41, 55) : Color.FromArgb(229, 231, 235);
        btnAdd100.Enabled = enabled;
        btnClear.Enabled = enabled;
        btnDelete.Enabled = enabled;
    }

    private void SetStatus(string message, bool isError)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError
            ? Color.FromArgb(185, 28, 28)
            : Color.FromArgb(24, 26, 31);
    }

    private static decimal ParseAmount(string? raw, out bool isValid)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            isValid = false;
            return 0m;
        }

        string cleaned = raw.Replace(" ", string.Empty, StringComparison.Ordinal)
            .Replace("₽", string.Empty, StringComparison.Ordinal)
            .Replace(',', '.');

        isValid = decimal.TryParse(
            cleaned,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal result);

        return isValid ? result : 0m;
    }
}
