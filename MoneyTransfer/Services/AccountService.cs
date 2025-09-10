using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Repositories;

namespace MoneyTransfer.Services;

public class AccountService(IAccountRepository repository) : IAccountService
{
    public IEnumerable<Account> GetAll()
    {
        return repository.GetAll();
    }

    public Account? GetById(Guid id)
    {
        return repository.GetById(id);
    }

    public Account Create(AccountDto accountDto)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountBalance = accountDto.AccountBalance,
            AccountType = accountDto.AccountType,
            UserId = accountDto.UserId
        };
        repository.Add(account);
        repository.SaveChanges();
        return account;
    }

    public bool Update(Guid id, AccountDto accountDto)
    {
        var account = repository.GetById(id);
        if (account == null) return false;
        account.AccountBalance = accountDto.AccountBalance;
        account.AccountType = accountDto.AccountType;
        account.UserId = accountDto.UserId;
        repository.Update(account);
        repository.SaveChanges();
        return true;
    }

    public bool UpdatePartial(Guid id, AccountPatchDto accountPatchDto)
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

    public bool Delete(Guid id)
    {
        var account = repository.GetById(id);
        if (account == null) return false;
        repository.Delete(account);
        repository.SaveChanges();
        return true;
    }
}
