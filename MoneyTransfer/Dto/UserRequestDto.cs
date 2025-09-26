// filepath: /home/ben.cross/Projects/dotnet/FinanacialSolutions/MoneyTransfer/Dto/UserRequestDto.cs
using System.ComponentModel.DataAnnotations;

namespace MoneyTransfer.Dto;

public class UserRequestDto
{
    [Required]
    [MinLength(1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
}

