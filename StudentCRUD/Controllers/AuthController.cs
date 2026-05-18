using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCRUD.Model.Context;
using StudentCRUD.Model.DTOs;
using StudentCRUD.Repository;

namespace StudentCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthRepository _repo;

        public AuthController(AuthRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            await _repo.RegisterAsync(dto);
            return Ok("User Registered");
        }

        public async Task<IActionResult> Login(LoginDTO dto)
        {            
            return Ok(_repo.LoginAsync(dto));
        }
    }
}
