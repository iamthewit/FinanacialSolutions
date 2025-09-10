using System.ComponentModel.DataAnnotations;
using MoneyTransfer.Models;

namespace MoneyTransfer.Dto;

public class AccountDto
{
    [Range(0.01, double.MaxValue, ErrorMessage = "Account balance must be positive.")]
    public decimal AccountBalance { get; set; }

    [EnumDataType(typeof(AccountType), ErrorMessage = "Invalid account type.")]
    public AccountType AccountType { get; set; }

    [Required]
    public Guid UserId { get; set; }
}
