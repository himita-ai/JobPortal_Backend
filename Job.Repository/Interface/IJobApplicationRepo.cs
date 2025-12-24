using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Repository.Interface
{
    public interface IJobApplicationRepo
    {
        bool AlreadyApplied(int jobId, int jobSeekerId);
        void Apply(JobApplication application);
        List<JobApplication> GetAppliedJobs(int jobSeekerId);
        void Save();
    }
}
