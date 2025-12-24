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
    public class JobSeekerRepo : IJobSeekerRepo
    {
        private readonly JobContext _context;

        public JobSeekerRepo(JobContext context)
        {
            _context = context;
        }

     

        public void Update(Jobseeker jobSeeker)
        {
            _context.JobSeekers.Update(jobSeeker);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
        public void Add(Jobseeker jobSeeker)
        { 
             _context.JobSeekers.Add(jobSeeker);
        }
        public Jobseeker GetByUserId(int userId)
        {
            return _context.JobSeekers
                .FirstOrDefault(x => x.UserId == userId);
        }

        public bool HasResumeByUserId(int userId)
        {
            return _context.JobSeekers
                .Any(x => x.UserId == userId && !string.IsNullOrEmpty(x.ResumePath));
        }





    }
}
