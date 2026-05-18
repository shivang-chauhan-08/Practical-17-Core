using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentCRUD.Model.Context;
using StudentCRUD.Model.DTOs;
using StudentCRUD.Model.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentCRUD.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _config;

        public AuthRepository(ApplicationDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public async Task RegisterAsync(RegisterDTO dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);
            if (user != null)
            {
                throw new Exception("User Already Exists !!");
            }

            var newUser = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Mobile = dto.Mobile,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = dto.RoleId
            };
            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();
        }

        public async Task<string> LoginAsync(LoginDTO dto)
        {
            var user = _context.Users.Include(x => x.Role).FirstOrDefault(x => x.Email == dto.Email);
            if(user == null)
            {
                throw new Exception("User Not Found");
            }

            bool verifyPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!verifyPassword)
            {
                throw new Exception("Wrong Password");
            }

            var token = GenerateToken(user);

            return token;
        }

        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role.RoleName),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
