using Microsoft.AspNetCore.Mvc;
using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using MoneyTransfer.Services;

namespace MoneyTransfer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController(IAccountService accountService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<AccountDto>> GetAll()
    {
        var accounts = accountService.GetAll();
        return Ok(accounts);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<AccountDto> GetById(Guid id)
    {
        var account = accountService.GetById(id);
        if (account == null) return NotFound();
        return Ok(account);
    }

    [HttpPost]
    public ActionResult<AccountDto> Create(Account account)
    {
        try
        {
            account.Id = Guid.NewGuid();
            var dto = accountService.Add(account);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, Account updatedAccount)
    {
        try
        {
            var dto = accountService.Update(id, updatedAccount);
            if (dto == null) return NotFound();
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:guid}")]
    public IActionResult UpdatePartial(Guid id, [FromBody] AccountPatchDto accountPatchDto)
    {
        try
        {
            var updated = accountService.UpdatePartial(id, accountPatchDto);
            if (!updated) return NotFound();
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var account = accountService.GetById(id);
        if (account == null) return NotFound();
        accountService.Delete(id);
        return NoContent();
    }
}