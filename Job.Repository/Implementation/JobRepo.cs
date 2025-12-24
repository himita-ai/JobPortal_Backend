using Job.Core.Context;
using Job.Repository.Interface;
using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Repository.Implementation
{
    public class JobRepo : IJobRepo
    {
        private readonly JobContext _context;

        public JobRepo(JobContext context)
        {
            _context = context;
        }

        public IEnumerable<Jobs> GetAll()
            => _context.Jobs.ToList();

        public void Add(Jobs job)
            => _context.Jobs.Add(job);

        public void Save()
            => _context.SaveChanges();
    }
}
