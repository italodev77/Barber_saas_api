using barber_saas.Users.Auth;
using barber_saas.Users.DAL;
using barber_saas.Users.DTOS;
using barber_saas.Users.Entities;
using Microsoft.AspNetCore.Identity;

namespace barber_saas.Users.UseCases;

public class LoginUseCase
{
    private readonly UserDAL _userDal;
    private readonly PasswordHasher<User> _passwordHasher;
    private readonly TokenService _tokenService;
    
    public LoginUseCase(UserDAL userDal, PasswordHasher<User> passwordHasher, TokenService tokenService)
    {
        _userDal = userDal;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<string> Execute(LoginDTO loginDto)
    {
        var user = await _userDal.GetByEmailAsync(loginDto.Email);
        if (user == null)
            throw new InvalidOperationException("Email não cadastrado.");

        var result = _passwordHasher.VerifyHashedPassword(user, user.hashPassword, loginDto.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new InvalidOperationException("Senha incorreta.");

        var token = _tokenService.GenerateToken(user);

        return token; // retorna o token JWT como string
    }
}
