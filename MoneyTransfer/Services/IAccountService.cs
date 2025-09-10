using MoneyTransfer.Dto;
using MoneyTransfer.Models;

namespace MoneyTransfer.Services;

public interface IAccountService
{
    IEnumerable<Account> GetAll();
    Account? GetById(Guid id);
    Account Create(AccountDto accountDto);
    bool Update(Guid id, AccountDto accountDto);
    bool UpdatePartial(Guid id, AccountPatchDto accountPatchDto);
    bool Delete(Guid id);
}
