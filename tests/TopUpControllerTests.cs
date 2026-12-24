using GovorunMobileTerminal.Controllers;
using GovorunMobileTerminal.Models;

namespace GovorunMobileTerminal.Tests;

public class TopUpControllerTests
{
    [Fact]
    public void ExecuteTopUp_ValidInput_AddsTransactionAndUpdatesTotal()
    {
        var controller = new TopUpController();

        bool ok = controller.ExecuteTopUp("9161234567", 500m, out TopUpTransaction? tx, out string error);

        Assert.True(ok);
        Assert.Equal(string.Empty, error);
        Assert.NotNull(tx);
        Assert.Equal("+7 (916) 123-45-67", tx.PhoneNumber);
        Assert.Equal(500m, tx.TotalPaid);
        Assert.Single(controller.GetHistory());
        Assert.Equal(500m, controller.GetTotalPaid());
    }

    [Theory]
    [InlineData(10)]
    [InlineData(49.99)]
    [InlineData(15000.01)]
    public void ExecuteTopUp_AmountOutOfRange_ReturnsFalse(decimal amount)
    {
        var controller = new TopUpController();

        bool ok = controller.ExecuteTopUp("9161234567", amount, out TopUpTransaction? tx, out string error);

        Assert.False(ok);
        Assert.Null(tx);
        Assert.False(string.IsNullOrWhiteSpace(error));
        Assert.Empty(controller.GetHistory());
    }

    [Fact]
    public void ExecuteTopUp_InvalidPhone_ReturnsFalse()
    {
        var controller = new TopUpController();

        bool ok = controller.ExecuteTopUp("123", 300m, out TopUpTransaction? tx, out string error);

        Assert.False(ok);
        Assert.Null(tx);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void RemoveTransaction_ValidAndInvalidIndex_BehavesCorrectly()
    {
        var controller = new TopUpController();
        controller.ExecuteTopUp("9161234567", 100m, out _, out _);
        controller.ExecuteTopUp("9991112233", 300m, out _, out _);

        bool removedFirst = controller.RemoveTransaction(0);
        bool removedInvalid = controller.RemoveTransaction(99);

        Assert.True(removedFirst);
        Assert.False(removedInvalid);
        Assert.Single(controller.GetHistory());
        Assert.Equal(300m, controller.GetTotalPaid());
    }
}
