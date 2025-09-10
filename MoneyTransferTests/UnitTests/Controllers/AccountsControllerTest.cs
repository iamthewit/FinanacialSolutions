using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Controllers;
using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Services;
using Moq;

namespace MoneyTransferTests.UnitTests.Controllers;

public class AccountsControllerTest
{
    [Fact]
    public void ItCreatesAnAccount()
    {
        var accountDto = new AccountDto()
        {
            AccountBalance = 1000.00m,
            AccountType = AccountType.Student,
            UserId = Guid.NewGuid()
        };
        var account = new Account()
        {
            Id = Guid.NewGuid(),
            AccountBalance = accountDto.AccountBalance,
            AccountType = accountDto.AccountType,
            UserId = accountDto.UserId
        };
        var mockService = new Mock<IAccountService>();
        mockService.Setup(s => s.Create(It.IsAny<AccountDto>())).Returns(account).Verifiable();
        var controller = new AccountsController(mockService.Object);
        var response = controller.Create(accountDto);
        var result = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal(201, result.StatusCode);
        mockService.Verify(s => s.Create(It.IsAny<AccountDto>()), Times.Once);
    }
}