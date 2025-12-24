using Job.Models;
using Job.Repository.Interface;
using Job.Services.Interface;
using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Implementation
{
    public class JobService : IJobService
    {
        private readonly IJobRepo _repo;

        public JobService(IJobRepo repo)
        {
            _repo = repo;
        }

        public void CreateJob(JobCreateDto dto)
        {
            var job = new Jobs
            {
                RecruiterId = dto.RecruiterId,
                JobTitle = dto.JobTitle,
                JobDescription = dto.JobDescription,
                Location = dto.Location,
                Salary = dto.Salary,
                ExperienceRequired = dto.ExperienceRequired,
                JobType = dto.JobType,
                CreatedDate = DateTime.Now
               
            };

            _repo.Add(job);
            _repo.Save();
        }

        public IEnumerable<JobResponseDto> GetJobs()
        {
            return _repo.GetAll().Select(j => new JobResponseDto
            {
                JobId = j.JobId,
                JobTitle = j.JobTitle,
                Location = j.Location,
                Salary = j.Salary,
                JobType = j.JobType,

            });
        }
    }
}
