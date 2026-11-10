using Order.Core.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Users.Domain.Models;
using Users.Domain.Repository;

namespace Users.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }

        public IUnityOfWork UnityOfWork => _context;

        public async Task CriarUsuario(User user)
        {
            await _context.AddAsync(user);
        }
    }
}
