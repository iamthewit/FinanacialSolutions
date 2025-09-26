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
        account.Id = Guid.NewGuid();
        var dto = accountService.Add(account);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, Account updatedAccount)
    {
        var dto = accountService.Update(id, updatedAccount);
        if (dto == null) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id:guid}")]
    public IActionResult UpdatePartial(Guid id, [FromBody] AccountPatchDto accountPatchDto)
    {
        var updated = accountService.UpdatePartial(id, accountPatchDto);
        if (!updated) return NotFound();
        return NoContent();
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