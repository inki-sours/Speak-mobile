namespace GovorunMobileTerminal.Models;

public sealed class TariffPlan
{
    public string Name { get; }
    public decimal MonthlyFee { get; }
    public string InternetQuota { get; }
    public int Minutes { get; }
    public int SmsCount { get; }
    public string Features { get; }

    public TariffPlan(
        string name,
        decimal monthlyFee,
        string internetQuota,
        int minutes,
        int smsCount,
        string features)
    {
        Name = name;
        MonthlyFee = monthlyFee;
        InternetQuota = internetQuota;
        Minutes = minutes;
        SmsCount = smsCount;
        Features = features;
    }

    public override string ToString()
        => $"{Name} — {MonthlyFee:N0} ₽/мес ({InternetQuota}, {Minutes} мин, {SmsCount} SMS)";
}
