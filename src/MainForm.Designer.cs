#nullable enable
namespace GovorunMobileTerminal;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;

    private Label lblPhoneTitle = null!;
    private TextBox tbPhone = null!;

    private Label lblAmountTitle = null!;
    private TextBox tbAmount = null!;
    private Button btnAdd100 = null!;

    private Label lblPresetsTitle = null!;
    private ListBox lbPresets = null!;

    private Button btnPay = null!;
    private Button btnClear = null!;
    private Button btnHelp = null!;
    private Button btnTariffs = null!;

    private Label lblHistoryTitle = null!;
    private ListBox lbHistory = null!;
    private Button btnDelete = null!;
    private Label lblTotal = null!;

    private PictureBox picHint = null!;
    private Label lblHint = null!;
    private Label lblStatus = null!;

    private RichTextBox rtfDoc = null!;
    private System.Windows.Forms.Timer tmrAnimation = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        lblPhoneTitle = new Label();
        tbPhone = new TextBox();

        lblAmountTitle = new Label();
        tbAmount = new TextBox();
        btnAdd100 = new Button();

        lblPresetsTitle = new Label();
        lbPresets = new ListBox();

        btnPay = new Button();
        btnClear = new Button();
        btnHelp = new Button();
        btnTariffs = new Button();

        lblHistoryTitle = new Label();
        lbHistory = new ListBox();
        btnDelete = new Button();
        lblTotal = new Label();

        picHint = new PictureBox();
        lblHint = new Label();
        lblStatus = new Label();

        rtfDoc = new RichTextBox();
        tmrAnimation = new System.Windows.Forms.Timer(components);

        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picHint).BeginInit();
        SuspendLayout();

        Color bgMain = Color.FromArgb(246, 247, 249);
        Color bgSurface = Color.White;
        Color bgSubtle = Color.FromArgb(238, 240, 244);
        Color textPrimary = Color.FromArgb(24, 26, 31);
        Color textSecondary = Color.FromArgb(98, 106, 118);
        Color borderSubtle = Color.FromArgb(213, 218, 226);
        Color primaryAction = Color.FromArgb(31, 41, 55);

        // MainForm
        BackColor = bgMain;
        ForeColor = textPrimary;
        ClientSize = new Size(1020, 720);
        MinimumSize = new Size(1036, 759);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        KeyPreview = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Терминал пополнения счета \"Говорун Мобайл\"";

        // pnlHeader
        pnlHeader.BackColor = bgSurface;
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 80;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        lblTitle.AutoSize = false;
        lblTitle.Location = new Point(24, 10);
        lblTitle.Size = new Size(972, 34);
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = textPrimary;
        lblTitle.Text = "Говорун Мобайл - пополнение счета";

        lblSubtitle.AutoSize = false;
        lblSubtitle.Location = new Point(24, 48);
        lblSubtitle.Size = new Size(972, 24);
        lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblSubtitle.ForeColor = textSecondary;
        lblSubtitle.Text = "Комиссия 0% | Зачисление без задержек | Поддержка: 8-800-555-01-17";

        // Phone input
        lblPhoneTitle.AutoSize = false;
        lblPhoneTitle.Location = new Point(24, 86);
        lblPhoneTitle.Size = new Size(450, 22);
        lblPhoneTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPhoneTitle.ForeColor = textSecondary;
        lblPhoneTitle.Text = "Номер телефона (+7 9XX XXX-XX-XX)";

        tbPhone.BackColor = bgSurface;
        tbPhone.BorderStyle = BorderStyle.FixedSingle;
        tbPhone.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
        tbPhone.ForeColor = textPrimary;
        tbPhone.Location = new Point(24, 112);
        tbPhone.MaxLength = 18;
        tbPhone.PlaceholderText = "+7 (900) 000-00-00";
        tbPhone.Size = new Size(450, 31);

        // Amount input
        lblAmountTitle.AutoSize = false;
        lblAmountTitle.Location = new Point(24, 158);
        lblAmountTitle.Size = new Size(290, 22);
        lblAmountTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblAmountTitle.ForeColor = textSecondary;
        lblAmountTitle.Text = "Сумма, руб. (от 50 до 15 000)";

        tbAmount.BackColor = bgSurface;
        tbAmount.BorderStyle = BorderStyle.FixedSingle;
        tbAmount.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
        tbAmount.ForeColor = textPrimary;
        tbAmount.Location = new Point(24, 184);
        tbAmount.MaxLength = 8;
        tbAmount.PlaceholderText = "500";
        tbAmount.Size = new Size(290, 31);

        btnAdd100.BackColor = bgSurface;
        btnAdd100.FlatAppearance.BorderColor = borderSubtle;
        btnAdd100.FlatAppearance.BorderSize = 1;
        btnAdd100.FlatAppearance.MouseOverBackColor = bgSubtle;
        btnAdd100.FlatStyle = FlatStyle.Flat;
        btnAdd100.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnAdd100.ForeColor = textPrimary;
        btnAdd100.Location = new Point(326, 170);
        btnAdd100.Size = new Size(148, 62);
        btnAdd100.Text = "+100 руб. (+)";
        btnAdd100.UseVisualStyleBackColor = false;

        // Presets
        lblPresetsTitle.AutoSize = false;
        lblPresetsTitle.Location = new Point(24, 246);
        lblPresetsTitle.Size = new Size(450, 22);
        lblPresetsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPresetsTitle.ForeColor = textSecondary;
        lblPresetsTitle.Text = "Быстрый выбор суммы";

        lbPresets.BackColor = bgSurface;
        lbPresets.BorderStyle = BorderStyle.FixedSingle;
        lbPresets.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lbPresets.ForeColor = textPrimary;
        lbPresets.FormattingEnabled = true;
        lbPresets.ItemHeight = 25;
        lbPresets.Location = new Point(24, 272);
        lbPresets.Size = new Size(450, 118);

        // Action buttons (height >= 60 px)
        btnPay.BackColor = primaryAction;
        btnPay.FlatAppearance.BorderSize = 0;
        btnPay.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
        btnPay.FlatStyle = FlatStyle.Flat;
        btnPay.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        btnPay.ForeColor = Color.White;
        btnPay.Location = new Point(24, 406);
        btnPay.Size = new Size(220, 64);
        btnPay.Text = "Оплатить (Enter)";
        btnPay.UseVisualStyleBackColor = false;

        btnClear.BackColor = bgSurface;
        btnClear.FlatAppearance.BorderColor = borderSubtle;
        btnClear.FlatAppearance.BorderSize = 1;
        btnClear.FlatAppearance.MouseOverBackColor = bgSubtle;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnClear.ForeColor = textPrimary;
        btnClear.Location = new Point(254, 406);
        btnClear.Size = new Size(220, 64);
        btnClear.Text = "Сброс (Esc)";
        btnClear.UseVisualStyleBackColor = false;

        btnHelp.BackColor = bgSurface;
        btnHelp.FlatAppearance.BorderColor = borderSubtle;
        btnHelp.FlatAppearance.BorderSize = 1;
        btnHelp.FlatAppearance.MouseOverBackColor = bgSubtle;
        btnHelp.FlatStyle = FlatStyle.Flat;
        btnHelp.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnHelp.ForeColor = textPrimary;
        btnHelp.Location = new Point(24, 482);
        btnHelp.Size = new Size(220, 64);
        btnHelp.Text = "Справка (F1)";
        btnHelp.UseVisualStyleBackColor = false;

        btnTariffs.BackColor = bgSurface;
        btnTariffs.FlatAppearance.BorderColor = borderSubtle;
        btnTariffs.FlatAppearance.BorderSize = 1;
        btnTariffs.FlatAppearance.MouseOverBackColor = bgSubtle;
        btnTariffs.FlatStyle = FlatStyle.Flat;
        btnTariffs.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnTariffs.ForeColor = textPrimary;
        btnTariffs.Location = new Point(254, 482);
        btnTariffs.Size = new Size(220, 64);
        btnTariffs.Text = "Тарифы оператора";
        btnTariffs.UseVisualStyleBackColor = false;

        // History & Total
        lblHistoryTitle.AutoSize = false;
        lblHistoryTitle.Location = new Point(500, 86);
        lblHistoryTitle.Size = new Size(496, 22);
        lblHistoryTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblHistoryTitle.ForeColor = textSecondary;
        lblHistoryTitle.Text = "История операций за сессию";

        lbHistory.BackColor = bgSurface;
        lbHistory.BorderStyle = BorderStyle.FixedSingle;
        lbHistory.Font = new Font("Consolas", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lbHistory.ForeColor = textPrimary;
        lbHistory.FormattingEnabled = true;
        lbHistory.HorizontalScrollbar = true;
        lbHistory.ItemHeight = 18;
        lbHistory.Location = new Point(500, 112);
        lbHistory.Size = new Size(496, 278);

        btnDelete.BackColor = bgSurface;
        btnDelete.FlatAppearance.BorderColor = borderSubtle;
        btnDelete.FlatAppearance.BorderSize = 1;
        btnDelete.FlatAppearance.MouseOverBackColor = bgSubtle;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnDelete.ForeColor = Color.FromArgb(153, 27, 27);
        btnDelete.Location = new Point(500, 406);
        btnDelete.Size = new Size(240, 64);
        btnDelete.Text = "Удалить (Delete)";
        btnDelete.UseVisualStyleBackColor = false;

        lblTotal.BackColor = bgSurface;
        lblTotal.BorderStyle = BorderStyle.FixedSingle;
        lblTotal.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblTotal.ForeColor = textPrimary;
        lblTotal.Location = new Point(752, 406);
        lblTotal.Size = new Size(244, 64);
        lblTotal.Text = "Итого оплачено:\n0 руб.";
        lblTotal.TextAlign = ContentAlignment.MiddleCenter;

        // Animation & Status
        picHint.BackColor = bgSurface;
        picHint.BorderStyle = BorderStyle.FixedSingle;
        picHint.Location = new Point(500, 482);
        picHint.Size = new Size(496, 64);
        picHint.SizeMode = PictureBoxSizeMode.Zoom;

        lblHint.AutoSize = false;
        lblHint.BackColor = bgMain;
        lblHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblHint.ForeColor = textSecondary;
        lblHint.Location = new Point(24, 560);
        lblHint.Size = new Size(972, 28);
        lblHint.Text = "Подсказка: введите номер (9XX...), выберите сумму и нажмите \"Оплатить\" или Enter.";
        lblHint.TextAlign = ContentAlignment.MiddleLeft;

        lblStatus.BackColor = bgSurface;
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblStatus.ForeColor = textPrimary;
        lblStatus.Location = new Point(24, 596);
        lblStatus.Padding = new Padding(12, 8, 12, 8);
        lblStatus.Size = new Size(972, 102);
        lblStatus.Text = "Готов к работе. Введите номер абонента \"Говорун Мобайл\" и сумму пополнения.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;

        // Help Overlay
        rtfDoc.BackColor = bgSurface;
        rtfDoc.BorderStyle = BorderStyle.FixedSingle;
        rtfDoc.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);
        rtfDoc.ForeColor = textPrimary;
        rtfDoc.Location = new Point(24, 84);
        rtfDoc.ReadOnly = true;
        rtfDoc.Size = new Size(972, 466);
        rtfDoc.Visible = false;

        // Timer
        tmrAnimation.Interval = 120;

        Controls.Add(rtfDoc);
        Controls.Add(pnlHeader);
        Controls.Add(lblPhoneTitle);
        Controls.Add(tbPhone);
        Controls.Add(lblAmountTitle);
        Controls.Add(tbAmount);
        Controls.Add(btnAdd100);
        Controls.Add(lblPresetsTitle);
        Controls.Add(lbPresets);
        Controls.Add(btnPay);
        Controls.Add(btnClear);
        Controls.Add(btnHelp);
        Controls.Add(btnTariffs);
        Controls.Add(lblHistoryTitle);
        Controls.Add(lbHistory);
        Controls.Add(btnDelete);
        Controls.Add(lblTotal);
        Controls.Add(picHint);
        Controls.Add(lblHint);
        Controls.Add(lblStatus);

        pnlHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picHint).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
