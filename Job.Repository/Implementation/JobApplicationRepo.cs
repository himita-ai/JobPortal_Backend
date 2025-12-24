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
    public class JobApplicationRepo : IJobApplicationRepo
    {
        private readonly JobContext _context;

        public JobApplicationRepo(JobContext context)
        {
            _context = context;
        }

        public bool AlreadyApplied(int jobId, int jobSeekerId)
        {
            return _context.JobApplications
                .Any(x => x.JobId == jobId && x.JobSeekerId == jobSeekerId);
        }

        public void Apply(JobApplication application)
        {
            _context.JobApplications.Add(application);
        }

        public List<JobApplication> GetAppliedJobs(int jobSeekerId)
        {
            return _context.JobApplications
                .Where(x => x.JobSeekerId == jobSeekerId)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }

}
