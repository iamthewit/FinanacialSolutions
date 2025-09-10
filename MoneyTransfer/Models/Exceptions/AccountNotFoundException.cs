using System;

namespace MoneyTransfer.Models.Exceptions;

public class AccountNotFoundException : Exception
{
    public AccountNotFoundException(string message) : base(message) { }
}

