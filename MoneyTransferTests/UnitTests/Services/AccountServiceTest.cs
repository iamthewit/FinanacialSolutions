using System;
using System.Collections.Generic;
using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Repositories;
using MoneyTransfer.Services;
using MoneyTransfer.Models.Exceptions;
using Moq;
using Xunit;

namespace MoneyTransferTests.UnitTests.Services;

public class AccountServiceTest
{
    private static AccountDto GetTestAccountDto(Guid userId) => new AccountDto
    {
        AccountBalance = 100.0m,
        AccountType = AccountType.Student,
        UserId = userId
    };

    private static Account GetTestAccount(Guid id, Guid userId) => new Account
    {
        Id = id,
        AccountBalance = 100.0m,
        AccountType = AccountType.Student,
        UserId = userId
    };

    [Fact]
    public void Create_ShouldThrowIfUserDoesNotExist()
    {
        var userId = Guid.NewGuid();
        var accountDto = GetTestAccountDto(userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        userRepoMock.Setup(r => r.GetById(userId)).Returns((User)null!);
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        Assert.Throws<UserNotFoundException>(() => service.Create(accountDto));
        repoMock.Verify(r => r.Add(It.IsAny<Account>()), Times.Never);
        repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void Update_ShouldThrowIfUserDoesNotExist()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var accountDto = GetTestAccountDto(userId);
        var account = GetTestAccount(id, userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns(account);
        userRepoMock.Setup(r => r.GetById(userId)).Returns((User)null!);
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        Assert.Throws<UserNotFoundException>(() => service.Update(id, accountDto));
        repoMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void Update_ShouldThrowIfAccountDoesNotExist()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var accountDto = GetTestAccountDto(userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns((Account)null!);
        userRepoMock.Setup(r => r.GetById(userId)).Returns(new User {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            EmailAddress = "test@example.com",
            Password = "password",
            PhoneNumber = "+10000000000"
        });
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        Assert.Throws<AccountNotFoundException>(() => service.Update(id, accountDto));
        repoMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void UpdatePartial_ShouldThrowIfAccountDoesNotExist()
    {
        var id = Guid.NewGuid();
        var patchDto = new AccountPatchDto { AccountBalance = 200.0m };
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns((Account)null!);
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        Assert.Throws<AccountNotFoundException>(() => service.UpdatePartial(id, patchDto));
        repoMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void Delete_ShouldThrowIfAccountDoesNotExist()
    {
        var id = Guid.NewGuid();
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns((Account)null!);
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        Assert.Throws<AccountNotFoundException>(() => service.Delete(id));
        repoMock.Verify(r => r.Delete(It.IsAny<Account>()), Times.Never);
        repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void Create_ShouldMapDtoAndCallRepository()
    {
        var userId = Guid.NewGuid();
        var accountDto = GetTestAccountDto(userId);
        var expectedAccount = GetTestAccount(Guid.NewGuid(), userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        userRepoMock.Setup(r => r.GetById(userId)).Returns(new User {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            EmailAddress = "test@example.com",
            Password = "password",
            PhoneNumber = "+10000000000"
        });
        repoMock.Setup(r => r.Add(It.IsAny<Account>())).Callback<Account>(a => a.Id = expectedAccount.Id);
        repoMock.Setup(r => r.SaveChanges());
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        var result = service.Create(accountDto);
        Assert.Equal(accountDto.AccountBalance, result.AccountBalance);
        Assert.Equal(accountDto.AccountType, result.AccountType);
        Assert.Equal(accountDto.UserId, result.UserId);
        Assert.NotEqual(Guid.Empty, result.Id);
        repoMock.Verify(r => r.Add(It.IsAny<Account>()), Times.Once);
        repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Update_ShouldUpdateIfFound()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var accountDto = GetTestAccountDto(userId);
        var account = GetTestAccount(id, userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns(account);
        userRepoMock.Setup(r => r.GetById(userId)).Returns(new User {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            EmailAddress = "test@example.com",
            Password = "password",
            PhoneNumber = "+10000000000"
        });
        repoMock.Setup(r => r.Update(account));
        repoMock.Setup(r => r.SaveChanges());
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        var result = service.Update(id, accountDto);
        Assert.True(result);
        Assert.Equal(accountDto.AccountBalance, account.AccountBalance);
        Assert.Equal(accountDto.AccountType, account.AccountType);
        Assert.Equal(accountDto.UserId, account.UserId);
        repoMock.Verify(r => r.Update(account), Times.Once);
        repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void UpdatePartial_ShouldUpdateSpecifiedFields()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var account = GetTestAccount(id, userId);
        var patchDto = new AccountPatchDto { AccountBalance = 200.0m };
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns(account);
        repoMock.Setup(r => r.Update(account));
        repoMock.Setup(r => r.SaveChanges());
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        var result = service.UpdatePartial(id, patchDto);
        Assert.True(result);
        Assert.Equal(200.0m, account.AccountBalance);
        repoMock.Verify(r => r.Update(account), Times.Once);
        repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Delete_ShouldDeleteIfFound()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var account = GetTestAccount(id, userId);
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns(account);
        repoMock.Setup(r => r.Delete(account));
        repoMock.Setup(r => r.SaveChanges());
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        var result = service.Delete(id);
        Assert.True(result);
        repoMock.Verify(r => r.Delete(account), Times.Once);
        repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void GetAll_ShouldReturnAccounts()
    {
        var accounts = new List<Account> { GetTestAccount(Guid.NewGuid(), Guid.NewGuid()) };
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetAll()).Returns(accounts);
        var service = new AccountService(repoMock.Object, userRepoMock.Object);
        var result = service.GetAll();
        Assert.Equal(accounts, result);
    }

    [Fact]
    public void GetById_ShouldReturnAccountOrNull()
    {
        var id = Guid.NewGuid();
        var account = GetTestAccount(id, Guid.NewGuid());
        var repoMock = new Mock<IAccountRepository>();
        var userRepoMock2 = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetById(id)).Returns(account);
        var service2 = new AccountService(repoMock.Object, userRepoMock2.Object);
        var found = service2.GetById(id);
        Assert.Equal(account, found);
        repoMock.Setup(r => r.GetById(id)).Returns((Account)null!);
        var notFound = service2.GetById(id);
        Assert.Null(notFound);
    }
}
