using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Controllers;
using MoneyTransfer.Models;
using MoneyTransfer.Services;
using MoneyTransfer.Dto;
using Moq;

namespace MoneyTransferTests.UnitTests.Controllers;

public class AccountsControllerTest
{
    [Fact]
    public void ItCreatesAnAccount()
    {
        var account = new Account()
        {
            Id = Guid.NewGuid(),
            AccountBalance = 1000.00m,
            AccountType = AccountType.Student,
            UserId = Guid.NewGuid()
        };

        var mockService = new Mock<IAccountService>();
        mockService.Setup(s => s.Add(It.IsAny<Account>())).Returns((Account a) => new AccountDto { Id = a.Id, AccountBalance = a.AccountBalance, AccountType = a.AccountType, UserId = a.UserId });

        var controller = new AccountsController(mockService.Object);
        var response = controller.Create(account);
        var result = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal(201, result.StatusCode);
        mockService.Verify(s => s.Add(It.Is<Account>(x => x.Id == account.Id)), Times.Once);
    }
}