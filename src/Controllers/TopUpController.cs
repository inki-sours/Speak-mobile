using GovorunMobileTerminal.Models;

namespace GovorunMobileTerminal.Controllers;

public sealed class TopUpController
{
    public const decimal MinAmount = 50m;
    public const decimal MaxAmount = 15000m;
    public const decimal CommissionRate = 0m;

    private readonly List<TopUpTransaction> _transactions = [];
    private readonly Dictionary<string, PhoneAccount> _accounts = new(StringComparer.Ordinal);

    public IReadOnlyList<decimal> PresetAmounts { get; } = [100m, 300m, 500m, 1000m];

    public bool ValidatePhone(string rawPhone, out string normalizedPhone, out string errorMessage)
        => PhoneAccount.TryNormalize(rawPhone, out normalizedPhone, out errorMessage);

    public bool ExecuteTopUp(
        string rawPhone,
        decimal amount,
        out TopUpTransaction? transaction,
        out string errorMessage)
    {
        transaction = null;

        if (!ValidatePhone(rawPhone, out string normalizedPhone, out errorMessage))
        {
            return false;
        }

        if (amount < MinAmount || amount > MaxAmount)
        {
            errorMessage = $"Сумма пополнения должна быть от {MinAmount:N0} ₽ до {MaxAmount:N0} ₽.";
            return false;
        }

        if (!_accounts.TryGetValue(normalizedPhone, out PhoneAccount? account))
        {
            TariffPlan tariff = TariffCatalog.GetByPhone(normalizedPhone);
            account = new PhoneAccount(normalizedPhone, tariff);
            _accounts[normalizedPhone] = account;
        }

        decimal commission = decimal.Round(amount * CommissionRate, 2);
        account.Deposit(amount);

        transaction = new TopUpTransaction(normalizedPhone, amount, commission, account.Tariff.Name);
        _transactions.Add(transaction);

        errorMessage = string.Empty;
        return true;
    }

    public bool RemoveTransaction(int index)
    {
        if (index < 0 || index >= _transactions.Count)
        {
            return false;
        }

        _transactions.RemoveAt(index);
        return true;
    }

    public IReadOnlyList<TopUpTransaction> GetHistory() => _transactions.AsReadOnly();

    public decimal GetTotalPaid()
    {
        decimal total = 0m;
        foreach (TopUpTransaction item in _transactions)
        {
            total += item.TotalPaid;
        }

        return total;
    }
}
