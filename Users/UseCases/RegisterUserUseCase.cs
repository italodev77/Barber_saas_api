using AutoMapper;
using barber_saas.Data;
using barber_saas.Users.DAL;
using barber_saas.Users.DTOS;
using barber_saas.Users.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace barber_saas.Users.UseCases;

public class RegisterUserUseCase
{
    private readonly UserDAL _userDal;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;

    public RegisterUserUseCase(UserDAL userDal, IPasswordHasher<User> passwordHasher, IMapper mapper)
    {
        _userDal = userDal;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<UserResponseDTO> Execute(RegisterDTO registerDto)
    {
        bool emailExists = await _userDal.EmailExistsAsync(registerDto.Email);
        if (emailExists)
            throw new InvalidOperationException("Email já está em uso.");

        var user = _mapper.Map<User>(registerDto);
        user.hashPassword = _passwordHasher.HashPassword(user, registerDto.Password);

        await _userDal.CreateUser(user);

        return _mapper.Map<UserResponseDTO>(user);
    }
}


