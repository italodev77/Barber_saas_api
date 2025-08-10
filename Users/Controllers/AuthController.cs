using barber_saas.Users.DTOS;
using barber_saas.Users.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace barber_saas.Users.Controllers;

[Route("api/Auth")]
[ApiController]
public class AuthController: ControllerBase
{
    private readonly RegisterUserUseCase _registerUserUseCase;
    private readonly LoginUseCase _loginUseCase;
    
    public AuthController(RegisterUserUseCase registerUserUseCase, LoginUseCase loginUseCase)
    {
        _registerUserUseCase = registerUserUseCase;
        _loginUseCase = loginUseCase;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO registerDto)
    {
        var newUser =  await _registerUserUseCase.Execute(registerDto);
        return Ok(newUser);
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
    {
        try
        {
            var token = await _loginUseCase.Execute(loginDto);
            return Ok(new { token }); // retorna { "token": "jwt.aqui" }
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "Erro interno." });
        }
    }
    
}