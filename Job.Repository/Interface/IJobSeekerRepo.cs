using Job.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Repository.Interface
{ 
    public interface IJobSeekerRepo
    {
        
        Jobseeker GetByUserId(int userId);
        bool HasResumeByUserId(int userId);

        void Update(Jobseeker jobSeeker);
        void Save();
        void Add(Jobseeker jobSeeker);
      
    }
}
