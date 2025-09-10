using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Repositories;
using MoneyTransfer.Models.Exceptions;

namespace MoneyTransfer.Services;

public class AccountService(IAccountRepository repository, IUserRepository userRepository) : IAccountService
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
        var user = userRepository.GetById(accountDto.UserId);
        if (user == null) throw new UserNotFoundException($"User with ID {accountDto.UserId} not found.");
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
        if (account == null) throw new AccountNotFoundException($"Account with ID {id} not found.");
        var user = userRepository.GetById(accountDto.UserId);
        if (user == null) throw new UserNotFoundException($"User with ID {accountDto.UserId} not found.");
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
        if (account == null) throw new AccountNotFoundException($"Account with ID {id} not found.");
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
        if (account == null) throw new AccountNotFoundException($"Account with ID {id} not found.");
        repository.Delete(account);
        repository.SaveChanges();
        return true;
    }
}
