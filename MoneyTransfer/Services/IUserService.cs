using MoneyTransfer.Dto;
using MoneyTransfer.Models;
using System;
using System.Collections.Generic;

namespace MoneyTransfer.Services;

public interface IUserService
{
    IEnumerable<UserDto> GetAll();
    UserDto? GetById(Guid id);
    UserDto Add(MoneyTransfer.Dto.UserRequestDto userDto);
    UserDto? Update(Guid id, MoneyTransfer.Dto.UserRequestDto updatedUserDto);
    void Delete(Guid id);
}
