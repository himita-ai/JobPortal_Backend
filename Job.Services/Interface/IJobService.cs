using Job.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Interface
{
    public interface IJobService
    {
        IEnumerable<JobResponseDto> GetJobs();
        void CreateJob(JobCreateDto dto);
    }
}
