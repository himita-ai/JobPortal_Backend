using Job.Core.Context;
using Job.Core.Entities;
using Job.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Repository.Implementation
{
    public class UserRepo : IUserRepo
    {
        private readonly JobContext _context;

        public UserRepo(JobContext context)
        {
            _context = context;
        }

        public User GetByEmail(string email)
            => _context.Users.FirstOrDefault(x => x.Email == email);

        public void Add(User user)
            => _context.Users.Add(user);

        public void Save()
            => _context.SaveChanges();
    }
}
