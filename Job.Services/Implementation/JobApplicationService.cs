using Job.Core.Entities;
using Job.Repository.Interface;
using Job.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Implementation
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepo _repo;

        public JobApplicationService(IJobApplicationRepo repo)
        {
            _repo = repo;
        }

        public void ApplyJob(int jobId, int jobSeekerId)
        {
            if (_repo.AlreadyApplied(jobId, jobSeekerId))
                throw new Exception("Already applied to this job");

            var application = new JobApplication
            {
                JobId = jobId,
                JobSeekerId = jobSeekerId,
                AppliedDate = DateTime.Now
            };

            _repo.Apply(application);
            _repo.Save();
        }

        public List<JobApplication> GetAppliedJobs(int jobSeekerId)
        {
            return _repo.GetAppliedJobs(jobSeekerId);
        }
    }

}
