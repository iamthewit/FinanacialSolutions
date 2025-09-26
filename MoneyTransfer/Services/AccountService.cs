// filepath: /home/ben.cross/Projects/dotnet/FinanacialSolutions/MoneyTransfer/Services/AccountService.cs
using MoneyTransfer.Dto;
using MoneyTransfer.Repositories;
using MoneyTransfer.Models;

namespace MoneyTransfer.Services;

public class AccountService(IAccountRepository repository) : IAccountService
{
    public IEnumerable<AccountDto> GetAll()
    {
        var accounts = repository.GetAll();
        return accounts.Select(a => new AccountDto
        {
            Id = a.Id,
            AccountBalance = a.AccountBalance,
            AccountType = a.AccountType,
            UserId = a.UserId
        });
    }

    public AccountDto? GetById(Guid id)
    {
        var account = repository.GetById(id);
        if (account == null) return null;
        return new AccountDto
        {
            Id = account.Id,
            AccountBalance = account.AccountBalance,
            AccountType = account.AccountType,
            UserId = account.UserId
        };
    }

    public AccountDto Add(Account account)
    {
        repository.Add(account);
        repository.SaveChanges();
        return new AccountDto
        {
            Id = account.Id,
            AccountBalance = account.AccountBalance,
            AccountType = account.AccountType,
            UserId = account.UserId
        };
    }

    public AccountDto? Update(Guid id, Account updatedAccount)
    {
        var account = repository.GetById(id);
        if (account == null) return null;
        account.AccountBalance = updatedAccount.AccountBalance;
        account.AccountType = updatedAccount.AccountType;
        account.UserId = updatedAccount.UserId;
        repository.Update(account);
        repository.SaveChanges();
        return new AccountDto
        {
            Id = account.Id,
            AccountBalance = account.AccountBalance,
            AccountType = account.AccountType,
            UserId = account.UserId
        };
    }

    public bool UpdatePartial(Guid id, MoneyTransfer.Dto.AccountPatchDto accountPatchDto)
    {
        var account = repository.GetById(id);
        if (account == null) return false;

        if (accountPatchDto.AccountBalance.HasValue)
            account.AccountBalance = accountPatchDto.AccountBalance.Value;
        if (accountPatchDto.AccountType.HasValue)
            account.AccountType = accountPatchDto.AccountType.Value;
        if (accountPatchDto.UserId.HasValue)
            account.UserId = accountPatchDto.UserId.Value;

        repository.Update(account);
        repository.SaveChanges();
        return true;
    }

    public void Delete(Guid id)
    {
        var account = repository.GetById(id);
        if (account == null) return;
        repository.Delete(account);
        repository.SaveChanges();
    }
}
