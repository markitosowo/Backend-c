using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.DTOs;
using Backend.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]

public class AuthController : ControllerBase
{

    private readonly IValidator<LoginDto> _loginValidator;
    private readonly IConfiguration _configuration;

    public AuthController(IValidator<LoginDto> loginValidator, IConfiguration configuration)
    {
        _loginValidator = loginValidator;
        _configuration = configuration;

    }

    [HttpPost("login")]

    public async Task<ActionResult> Login(LoginDto loginDto)
    {

        var validationResult = await _loginValidator.ValidateAsync(loginDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        if (loginDto.User != "admin" || loginDto.Password != "12345")
        {
            return Unauthorized();
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] { new Claim(ClaimTypes.Name, loginDto.User) };
        var token = new JwtSecurityToken(

            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials

        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new { token = tokenString });

    }

}
