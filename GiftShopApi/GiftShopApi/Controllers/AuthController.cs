using GiftShopApi.DTOs;
using GiftShopApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization; // Za Authorize, ako želimo neki endpoint samo za autentifikovane

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (registerDto.Lozinka != registerDto.PotvrdaLozinke)
            {
                return BadRequest(new { message = "Lozinke se ne podudaraju." });
            }

            try
            {
                // Registrujemo korisnika sa ulogom "Customer" po defaultu
                var authResponse = await _authService.RegisterAsync(registerDto, "Customer");
                return Ok(authResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var authResponse = await _authService.LoginAsync(loginDto);
                return Ok(authResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Genericka greska za server-side probleme
                return StatusCode(500, new { message = "Došlo je do greške prilikom prijave." });
            }
        }

        // Opcioni endpoint za registraciju admina (može biti samo za developere ili skriven)
        // [HttpPost("register-admin")]
        // public async Task<ActionResult<AuthResponseDto>> RegisterAdmin(RegisterDto registerDto)
        // {
        //     if (!ModelState.IsValid)
        //     {
        //         return BadRequest(ModelState);
        //     }

        //     if (registerDto.Lozinka != registerDto.PotvrdaLozinke)
        //     {
        //         return BadRequest(new { message = "Lozinke se ne podudaraju." });
        //     }

        //     try
        //     {
        //         var authResponse = await _authService.RegisterAsync(registerDto, "Admin");
        //         return Ok(authResponse);
        //     }
        //     catch (ArgumentException ex)
        //     {
        //         return BadRequest(new { message = ex.Message });
        //     }
        // }
    }
}