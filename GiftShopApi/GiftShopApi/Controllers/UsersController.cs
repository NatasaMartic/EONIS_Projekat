using GiftShopApi.Data;
using GiftShopApi.DTOs;
using GiftShopApi.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GiftShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // JWT obavezan
    public class UsersController : ControllerBase
    {
        private readonly StoreContext _ctx;
        private readonly ILogger<UsersController> _logger;

        public UsersController(StoreContext ctx, ILogger<UsersController> logger)
        {
            _ctx = ctx;
            _logger = logger;
        }

        private int? CurrentUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue("sub");
            return int.TryParse(idStr, out var id) ? id : null;
        }
        // GET: api/Users  (lista svih korisnika)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var list = await _ctx.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Ime = u.Ime ?? "",
                    Prezime = u.Prezime ?? "",
                    Email = u.Email,
                    Uloga = u.Uloga
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/Users/me
        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> GetMe()
        {
            var uid = CurrentUserId();
            if (uid == null) return Unauthorized();

            var u = await _ctx.Users.FirstOrDefaultAsync(x => x.Id == uid.Value);
            if (u == null) return NotFound();

            var dto = new UserDto
            {
                Id = u.Id,
                Ime = u.Ime ?? "",
                Prezime = u.Prezime ?? "",
                Email = u.Email,
                Uloga = u.Uloga
            };
            return Ok(dto);
        }

        // PUT: api/Users/me
        [HttpPut("me")]
        public async Task<ActionResult<UserDto>> UpdateMe([FromBody] UserUpdateDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var uid = CurrentUserId();
            if (uid == null) return Unauthorized();

            var u = await _ctx.Users.FirstOrDefaultAsync(x => x.Id == uid.Value);
            if (u == null) return NotFound();

            // Ako korisnik menja email – provjera jedinstvenosti
            if (!string.Equals(dto.Email, u.Email, StringComparison.OrdinalIgnoreCase))
            {
                var exists = await _ctx.Users.AnyAsync(x => x.Email == dto.Email && x.Id != u.Id);
                if (exists)
                    return BadRequest(new { message = "Nalog sa unetim emailom već postoji." });
                u.Email = dto.Email;
            }

            u.Ime = dto.Ime;
            u.Prezime = dto.Prezime;

            // Opcionalna promena lozinke
            if (!string.IsNullOrWhiteSpace(dto.NewPassword) ||
                !string.IsNullOrWhiteSpace(dto.ConfirmNewPassword))
            {
                if (dto.NewPassword != dto.ConfirmNewPassword)
                    return BadRequest(new { message = "Nove lozinke se ne podudaraju." });

                // (po želji dodaj kompleksnost/dužinu)
                u.LozinkaHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }

            await _ctx.SaveChangesAsync();

            // Vrati svež DTO
            var outDto = new UserDto
            {
                Id = u.Id,
                Ime = u.Ime ?? "",
                Prezime = u.Prezime ?? "",
                Email = u.Email,
                Uloga = u.Uloga
            };
            return Ok(outDto);
        }
    }
}
