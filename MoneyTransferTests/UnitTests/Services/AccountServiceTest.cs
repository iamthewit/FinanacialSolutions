// filepath: /home/ben.cross/Projects/dotnet/FinanacialSolutions/MoneyTransferTests/UnitTests/Services/AccountServiceTest.cs
using MoneyTransfer.Models;
using MoneyTransfer.Repositories;
using MoneyTransfer.Services;
using MoneyTransfer.Dto;
using Moq;

namespace MoneyTransferTests.UnitTests.Services;

public class AccountServiceTest
{
    private readonly Mock<IAccountRepository> _repoMock;
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly AccountService _service;

    public AccountServiceTest()
    {
        _repoMock = new Mock<IAccountRepository>();
        _userRepoMock = new Mock<IUserRepository>();
        _service = new AccountService(_repoMock.Object, _userRepoMock.Object);
    }

    [Fact]
    public void GetAll_ReturnsAccountDtos()
    {
        // Arrange
        var accounts = new List<Account> {
            new Account {
                Id = Guid.NewGuid(),
                AccountBalance = 100.50m,
                AccountType = AccountType.Personal,
                UserId = Guid.NewGuid()
            }
        };
        _repoMock.Setup(r => r.GetAll()).Returns(accounts);

        // Act
        var result = _service.GetAll().ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(accounts[0].Id, result[0].Id);
    }

    [Fact]
    public void GetById_ReturnsAccountDto_WhenFound()
    {
        // Arrange
        var account = new Account {
            Id = Guid.NewGuid(),
            AccountBalance = 200m,
            AccountType = AccountType.Savings,
            UserId = Guid.NewGuid()
        };
        _repoMock.Setup(r => r.GetById(account.Id)).Returns(account);

        // Act
        var result = _service.GetById(account.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(account.Id, result!.Id);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenNotFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(It.IsAny<Guid>())).Returns((Account?)null);

        // Act
        var result = _service.GetById(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Add_AddsAccount_AndReturnsDto()
    {
        // Arrange
        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountBalance = 50m,
            AccountType = AccountType.Personal,
            UserId = Guid.NewGuid()
        };
        // Ensure user exists
        _userRepoMock.Setup(u => u.GetById(account.UserId)).Returns(new User { Id = account.UserId, FirstName = "Test", LastName = "User", EmailAddress = "t@example.com", Password = "secret123", PhoneNumber = "+10000000000" });
        _repoMock.Setup(r => r.Add(It.IsAny<Account>()));
        _repoMock.Setup(r => r.SaveChanges());

        // Act
        var dto = _service.Add(account);

        // Assert
        Assert.Equal(account.Id, dto.Id);
        _repoMock.Verify(r => r.Add(It.Is<Account>(a => a.Id == account.Id)), Times.Once);
        _repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Update_UpdatesAccountAndReturnsDto_WhenFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var account = new Account
        {
            Id = id,
            AccountBalance = 75m,
            AccountType = AccountType.Savings,
            UserId = Guid.NewGuid()
        };
        var updated = new Account
        {
            AccountBalance = 150m,
            AccountType = AccountType.Personal,
            UserId = Guid.NewGuid()
        };
        _repoMock.Setup(r => r.GetById(id)).Returns(account);
        // Ensure user exists for updated.UserId
        _userRepoMock.Setup(u => u.GetById(updated.UserId)).Returns(new User { Id = updated.UserId, FirstName = "Test", LastName = "User", EmailAddress = "t@example.com", Password = "secret123", PhoneNumber = "+10000000000" });
        _repoMock.Setup(r => r.Update(account));
        _repoMock.Setup(r => r.SaveChanges());

        // Act
        var dto = _service.Update(id, updated);

        // Assert
        Assert.NotNull(dto);
        Assert.Equal(updated.AccountBalance, dto!.AccountBalance);
        _repoMock.Verify(r => r.Update(account), Times.Once);
        _repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Update_ReturnsNull_WhenAccountNotFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(It.IsAny<Guid>())).Returns((Account?)null);
        var updated = new Account
        {
            AccountBalance = 1m,
            AccountType = AccountType.Personal,
            UserId = Guid.NewGuid()
        };

        // Act
        var dto = _service.Update(Guid.NewGuid(), updated);

        // Assert
        Assert.Null(dto);
        _repoMock.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }

    [Fact]
    public void Delete_DeletesAccount_WhenFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var account = new Account {
            Id = id,
            AccountBalance = 10m,
            AccountType = AccountType.Personal,
            UserId = Guid.NewGuid()
        };
        _repoMock.Setup(r => r.GetById(id)).Returns(account);
        _repoMock.Setup(r => r.Delete(account));
        _repoMock.Setup(r => r.SaveChanges());

        // Act
        _service.Delete(id);

        // Assert
        _repoMock.Verify(r => r.Delete(account), Times.Once);
        _repoMock.Verify(r => r.SaveChanges(), Times.Once);
    }

    [Fact]
    public void Delete_DoesNothing_WhenAccountNotFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(It.IsAny<Guid>())).Returns((Account?)null);

        // Act
        _service.Delete(Guid.NewGuid());

        // Assert
        _repoMock.Verify(r => r.Delete(It.IsAny<Account>()), Times.Never);
        _repoMock.Verify(r => r.SaveChanges(), Times.Never);
    }
}
