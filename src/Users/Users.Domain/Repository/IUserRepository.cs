using Order.Core.Data;
using Users.Domain.Models;

namespace Users.Domain.Repository
{
    public interface IUserRepository : IRepository
    {
        Task CriarUsuario(User user);
    }
}
