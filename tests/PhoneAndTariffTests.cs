using GovorunMobileTerminal.Models;

namespace GovorunMobileTerminal.Tests;

public class PhoneAndTariffTests
{
    [Theory]
    [InlineData("9161234567", "+7 (916) 123-45-67")]
    [InlineData("89161234567", "+7 (916) 123-45-67")]
    [InlineData("+7 (999) 555-12-34", "+7 (999) 555-12-34")]
    public void TryNormalize_ValidRussianMobileNumber_ReturnsNormalized(string raw, string expected)
    {
        bool ok = PhoneAccount.TryNormalize(raw, out string normalized, out string error);

        Assert.True(ok);
        Assert.Equal(expected, normalized);
        Assert.Equal(string.Empty, error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("+7 (812) 123-45-67")]
    [InlineData("abc")]
    public void TryNormalize_InvalidNumber_ReturnsFalseWithMessage(string raw)
    {
        bool ok = PhoneAccount.TryNormalize(raw, out string normalized, out string error);

        Assert.False(ok);
        Assert.Equal(string.Empty, normalized);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void Credit_PositiveAmount_IncreasesBalance()
    {
        TariffPlan tariff = TariffCatalog.GetAll()[0];
        var account = new PhoneAccount("+7 (916) 111-22-33", tariff, 100m);

        account.Credit(250m);

        Assert.Equal(350m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Credit_NonPositiveAmount_Throws(decimal amount)
    {
        TariffPlan tariff = TariffCatalog.GetAll()[0];
        var account = new PhoneAccount("+7 (916) 111-22-33", tariff);

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Credit(amount));
    }

    [Fact]
    public void TariffCatalog_GetAllAndGetByPhone_ReturnExpectedPlans()
    {
        IReadOnlyList<TariffPlan> all = TariffCatalog.GetAll();
        TariffPlan byPhone = TariffCatalog.GetByPhone("+7 (916) 123-45-67");

        Assert.Equal(4, all.Count);
        Assert.Contains(byPhone, all);
    }
}
