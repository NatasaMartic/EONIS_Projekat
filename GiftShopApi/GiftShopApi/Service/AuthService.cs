using AutoMapper;
using GiftShopApi.Data;
using GiftShopApi.DTOs;
using GiftShopApi.Entities; // Da bi koristio User entitet
using GiftShopApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Za JWT konfiguraciju
using Microsoft.IdentityModel.Tokens; // Za JWT token
using System;
using System.IdentityModel.Tokens.Jwt; // Za JWT handler
using System.Security.Claims; // Za Claims
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net; // Za hashing lozinke

namespace GiftShopApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration; // Za pristup JWT postavkama iz appsettings.json

        public AuthService(StoreContext context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, string role)
        {
            // Proveri da li korisnik sa datim emailom već postoji
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                throw new ArgumentException("Korisnik sa datim emailom već postoji.");
            }

            // Hashing lozinke
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Lozinka);

            var user = new User
            {
                Ime = registerDto.Ime,
                Prezime = registerDto.Prezime,
                Email = registerDto.Email,
                LozinkaHash = passwordHash,
                Uloga = role // Postavljamo ulogu (npr. "Customer")
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generiši token za novoregistrovanog korisnika
            var token = GenerateJwtToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                Role = user.Uloga,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:LifetimeMinutes"])) // Rok trajanja tokena
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Lozinka, user.LozinkaHash))
            {
                throw new UnauthorizedAccessException("Nevažeći email ili lozinka.");
            }

            var token = GenerateJwtToken(user);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                Role = user.Uloga,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:LifetimeMinutes"]))
            };
        }

        public string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Uloga), // Dodavanje uloge u token
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:LifetimeMinutes"])),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}