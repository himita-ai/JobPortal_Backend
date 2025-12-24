using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Interface
{
    public interface IJobApplicationService
    {
        void ApplyJob(int jobId, int jobSeekerId);
        List<JobApplication> GetAppliedJobs(int jobSeekerId);
    }


}
