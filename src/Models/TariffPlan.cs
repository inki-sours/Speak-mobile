namespace GovorunMobileTerminal.Models;

public sealed class TariffPlan
{
    public string Code { get; }
    public string Name { get; }
    public decimal MonthlyFee { get; }
    public string InternetQuota { get; }
    public int Minutes { get; }
    public int SmsCount { get; }
    public string Description { get; }

    public TariffPlan(
        string code,
        string name,
        decimal monthlyFee,
        string internetQuota,
        int minutes,
        int smsCount,
        string description)
    {
        Code = code;
        Name = name;
        MonthlyFee = monthlyFee;
        InternetQuota = internetQuota;
        Minutes = minutes;
        SmsCount = smsCount;
        Description = description;
    }

    public override string ToString()
        => $"{Name} - {MonthlyFee:N0} руб./мес ({InternetQuota}, {Minutes} мин, {SmsCount} SMS)";
}
