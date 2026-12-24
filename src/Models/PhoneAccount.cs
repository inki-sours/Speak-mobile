using System.Text;

namespace GovorunMobileTerminal.Models;

public sealed class PhoneAccount
{
    public string PhoneNumber { get; }
    public decimal Balance { get; private set; }
    public TariffPlan Tariff { get; }

    public PhoneAccount(string phoneNumber, TariffPlan tariff, decimal initialBalance = 0m)
    {
        PhoneNumber = phoneNumber;
        Tariff = tariff;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения должна быть положительной.");
        }

        Balance += amount;
    }

    public static string ExtractDigits(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var sb = new StringBuilder(input.Length);
        foreach (char ch in input)
        {
            if (char.IsDigit(ch))
            {
                sb.Append(ch);
            }
        }

        return sb.ToString();
    }

    public static bool TryNormalize(string? rawPhone, out string normalizedPhone, out string errorMessage)
    {
        normalizedPhone = string.Empty;
        string digits = ExtractDigits(rawPhone);

        if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
        {
            digits = digits[1..];
        }

        if (digits.Length != 10)
        {
            errorMessage = "Введите 10-значный номер абонента в формате +7 (9XX) XXX-XX-XX.";
            return false;
        }

        if (digits[0] != '9')
        {
            errorMessage = "Номер «Говорун Мобайл» должен начинаться с кода 9XX.";
            return false;
        }

        normalizedPhone = $"+7 ({digits[..3]}) {digits[3..6]}-{digits[6..8]}-{digits[8..10]}";
        errorMessage = string.Empty;
        return true;
    }
}
