namespace GovorunMobileTerminal.Models;

public static class TariffCatalog
{
    private static readonly IReadOnlyList<TariffPlan> Plans =
    [
        new TariffPlan(
            "START",
            "Говорун Старт",
            350m,
            "15 ГБ",
            300,
            50,
            "Подходит для звонков и базового общения"),
        new TariffPlan(
            "UNLIM",
            "Говорун Безлимит",
            690m,
            "Безлимит 4G/5G",
            800,
            200,
            "Безлимитный доступ к видео и соцсетям"),
        new TariffPlan(
            "FAMILY",
            "Говорун Семейный",
            950m,
            "60 ГБ (до 4 номеров)",
            1500,
            300,
            "Общий пакет ГБ и минут для всей семьи"),
        new TariffPlan(
            "BUSINESS",
            "Говорун Бизнес",
            1490m,
            "100 ГБ + приоритет",
            3000,
            500,
            "Выделенная линия поддержки 24/7 и детализация")
    ];

    public static IReadOnlyList<TariffPlan> GetPlans() => Plans;

    public static TariffPlan? FindByCode(string code)
    {
        foreach (TariffPlan plan in Plans)
        {
            if (string.Equals(plan.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                return plan;
            }
        }

        return null;
    }

    public static TariffPlan GetByPhone(string normalizedPhone)
    {
        if (string.IsNullOrEmpty(normalizedPhone))
        {
            return Plans[0];
        }

        int checksum = 0;
        foreach (char ch in normalizedPhone)
        {
            if (char.IsDigit(ch))
            {
                checksum += ch - '0';
            }
        }

        return Plans[checksum % Plans.Count];
    }
}
