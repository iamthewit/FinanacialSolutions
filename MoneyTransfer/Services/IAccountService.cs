// filepath: /home/ben.cross/Projects/dotnet/FinanacialSolutions/MoneyTransfer/Services/IAccountService.cs
using MoneyTransfer.Dto;
using MoneyTransfer.Models;

namespace MoneyTransfer.Services;

public interface IAccountService
{
    IEnumerable<AccountDto> GetAll();
    AccountDto? GetById(Guid id);
    AccountDto Add(Account account);
    AccountDto? Update(Guid id, Account updatedAccount);
    void Delete(Guid id);
    bool UpdatePartial(Guid id, AccountPatchDto accountPatchDto);
}
