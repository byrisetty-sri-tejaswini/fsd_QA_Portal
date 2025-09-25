using AutoMapper;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{

    public class AuthService : IAuthService
    {
        private readonly QAPortalDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthService(QAPortalDbContext context, IConfiguration configuration, 
                         IHttpContextAccessor httpContextAccessor, IMapper mapper)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<UserDTO> Register(UserCreateDTO userCreateDTO, bool autoApprove=false)
        {
            if (await UserExists(userCreateDTO.Username))
                throw new Exception("Username already exists");

           var user = _mapper.Map<User>(userCreateDTO);
            user.Password = HashPassword(userCreateDTO.Password);
            user.CreatedAt = DateTime.UtcNow;
            user.IsApproved = autoApprove;  // false for self-reg, true for admin-added
            user.Role = UserRole.Default; 

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Use AutoMapper to return DTO
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<ResponseDto> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null || !VerifyPassword(password,user.Password))
                throw new Exception("Invalid username or password");
            
            return new ResponseDto
            {
                Token = CreateToken(user),
                Role = user.Role.ToString()
            };
        }

        public async Task<bool> UserExists(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }

        
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == storedHash;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}