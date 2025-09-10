using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Services;
using MoneyTransfer.Models.Exceptions;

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
        try
        {
            var createdAccount = service.Create(accountDto);
            return CreatedAtAction(nameof(GetById), new { id = createdAccount.Id }, createdAccount);
        }
        catch (UserNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, AccountDto accountDto)
    {
        try
        {
            service.Update(id, accountDto);
            return NoContent();
        }
        catch (AccountNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UserNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPatch("{id:guid}")]
    public IActionResult UpdatePartial(Guid id, [FromBody] AccountPatchDto accountPatchDto)
    {
        try
        {
            service.UpdatePartial(id, accountPatchDto);
            return NoContent();
        }
        catch (AccountNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        try
        {
            service.Delete(id);
            return NoContent();
        }
        catch (AccountNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}