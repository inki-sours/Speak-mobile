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
        TariffPlan tariff = TariffCatalog.GetPlans()[0];
        var account = new PhoneAccount("+7 (916) 111-22-33", tariff, 100m);

        account.Deposit(250m);

        Assert.Equal(350m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Credit_NonPositiveAmount_Throws(decimal amount)
    {
        TariffPlan tariff = TariffCatalog.GetPlans()[0];
        var account = new PhoneAccount("+7 (916) 111-22-33", tariff);

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(amount));
    }

    [Fact]
    public void TariffCatalog_GetPlansFindByCodeAndGetByPhone_ReturnExpectedPlans()
    {
        IReadOnlyList<TariffPlan> all = TariffCatalog.GetPlans();
        TariffPlan byPhone = TariffCatalog.GetByPhone("+7 (916) 123-45-67");

        Assert.Equal(4, all.Count);
        Assert.Contains(byPhone, all);
        Assert.Equal("Говорун Безлимит", TariffCatalog.FindByCode("unlim")?.Name);
        Assert.Null(TariffCatalog.FindByCode("UNKNOWN"));
    }

    [Fact]
    public void TopUpTransaction_Id_IsIncremented()
    {
        var first = new TopUpTransaction("+7 (916) 123-45-67", 100m, 0m, "Говорун Старт");
        var second = new TopUpTransaction("+7 (916) 123-45-67", 200m, 0m, "Говорун Старт");

        Assert.True(second.Id > first.Id);
    }
}
