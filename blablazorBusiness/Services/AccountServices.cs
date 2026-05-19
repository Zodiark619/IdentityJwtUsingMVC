using blablazorBusiness.Services.IServices;
using blablazorModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace blablazorBusiness.Services
{
    public class AccountServices : IAccountServices
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AccountServices(UserManager<IdentityUser> userManager,SignInManager<IdentityUser> signInManager,IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }
        public async Task<AuthResponse> Login(AuthRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return new AuthResponse
                {
                    Success = false,
                    Message = "no user found"
                };

            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                request.Password,
                false);


            if (!result.Succeeded)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "invliad password"
                };
            }
            var token = GenerateJwtToken(user);

            return new AuthResponse
            {
                Success = true,
                Message = "login success",
                Token = token
            };
        }

        public async Task<AuthResponse> Logout()
        {
              await _signInManager.SignOutAsync();
            return new AuthResponse
            {
                Success = true,
                Message = "logout success"
            };
        }

        public async Task<AuthResponse> Register(AuthRequest request)
        {
            var user = new IdentityUser
            {
                UserName = request.Email,
                Email = request.Email
            };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = string.Join(", ",
                        result.Errors.Select(e => e.Description))
                };
            }
            var token = GenerateJwtToken(user);

            return new AuthResponse
            {
                Success = true,
                Message = "Register success",
                Token = token
            };
        }
        private string GenerateJwtToken(IdentityUser user)
        {
            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
