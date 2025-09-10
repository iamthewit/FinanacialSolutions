using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Services;

namespace MoneyTransfer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController(IAccountService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Account>> GetAll()
    {
        return Ok(service.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Account> GetById(Guid id)
    {
        var account = service.GetById(id);
        if (account == null) return NotFound();
        return Ok(account);
    }

    [HttpPost]
    public ActionResult<Account> Create(AccountDto accountDto)
    {
        var createdAccount = service.Create(accountDto);
        return CreatedAtAction(nameof(GetById), new { id = createdAccount.Id }, createdAccount);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, AccountDto accountDto)
    {
        var success = service.Update(id, accountDto);
        if (!success) return NotFound();
        return NoContent();
    }
    
    [HttpPatch("{id:guid}")]
    public IActionResult UpdatePartial(Guid id, [FromBody] AccountPatchDto accountPatchDto)
    {
        var success = service.UpdatePartial(id, accountPatchDto);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var success = service.Delete(id);
        if (!success) return NotFound();
        return NoContent();
    }
}