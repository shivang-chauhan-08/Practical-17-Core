using StudentCRUD.Model.DTOs;

namespace StudentCRUD.Repository
{
    public interface IAuthRepository
    {
        Task RegisterAsync(RegisterDTO dto);
        Task<string> LoginAsync(LoginDTO dto);
    }
}
