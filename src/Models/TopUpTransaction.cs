namespace GovorunMobileTerminal.Models;

public sealed class TopUpTransaction
{
    private static int _lastId;

    public int Id { get; }
    public string PhoneNumber { get; }
    public decimal Amount { get; }
    public decimal Commission { get; }
    public decimal TotalPaid => Amount + Commission;
    public DateTime Timestamp { get; }
    public string TariffName { get; }

    public TopUpTransaction(
        string phoneNumber,
        decimal amount,
        decimal commission,
        string tariffName,
        DateTime? timestamp = null)
    {
        Id = Interlocked.Increment(ref _lastId);
        PhoneNumber = phoneNumber;
        Amount = amount;
        Commission = commission;
        TariffName = tariffName;
        Timestamp = timestamp ?? DateTime.Now;
    }

    public override string ToString()
        => $"{Timestamp:HH:mm:ss}  {PhoneNumber}  +{Amount:N0} ₽  {TariffName}";
}
