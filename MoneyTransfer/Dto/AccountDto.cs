// filepath: /home/ben.cross/Projects/dotnet/FinanacialSolutions/MoneyTransfer/Dto/AccountDto.cs
using System;
using MoneyTransfer.Models;

namespace MoneyTransfer.Dto;

public class AccountDto
{
    public Guid Id { get; set; }
    public decimal AccountBalance { get; set; }
    public AccountType AccountType { get; set; }
    public Guid UserId { get; set; }
}

