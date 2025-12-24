using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Job.Core.Entities;


namespace Job.Repository.Interface
{
    public interface IJobRepo
    {
        IEnumerable<Jobs> GetAll();
        void Add(Jobs job);
        void Save();
    }
}
