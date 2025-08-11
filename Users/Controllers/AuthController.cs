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

    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO registerDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userResponse = await _registerUserUseCase.Execute(registerDto);
        return Ok(userResponse);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var token = await _loginUseCase.Execute(loginDto);
        return Ok(new { token });
    }

    
}