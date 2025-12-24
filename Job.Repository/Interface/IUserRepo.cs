using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Repository.Interface
{
    
        public interface IUserRepo
        {
            User GetByEmail(string email);
            void Add(User user);
            void Save();
        }
    
}
