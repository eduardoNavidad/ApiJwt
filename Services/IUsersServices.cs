using ApiJwt.Models.Entities;

namespace ApiJwt.Services
{
    public interface IUsersServices
    {
        Task<IEnumerable<Users>> GetAllAsync();

        Task<Users?> GetUsersById(int id);

        Task<Users> CreateUsersAsync(Users users);

        Task<Users> UpdateUsersAsync(Users users);

        Task<IEnumerable<Users>> DeleteUsersAsyn(int id);
    }
}
