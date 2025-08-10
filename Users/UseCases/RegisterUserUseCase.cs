using AutoMapper;
using barber_saas.Data;
using barber_saas.Users.DAL;
using barber_saas.Users.DTOS;
using barber_saas.Users.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace barber_saas.Users.UseCases;

public class RegisterUserUseCase
{
    private readonly UserDAL _userDal;
    private readonly IMapper _mapper;

    public RegisterUserUseCase(UserDAL userDal, IMapper mapper)
    {
        _userDal = userDal;
        _mapper = mapper;
    }

    public async Task<User> Execute(RegisterDTO registerDto)
    {
        bool emailExists = await _userDal.EmailExistsAsync(registerDto.Email);
        if (emailExists)
            throw new InvalidOperationException("Email já está em uso.");

        var user = _mapper.Map<User>(registerDto);
        await _userDal.CreateUser(user);
        return user;
    }
}

