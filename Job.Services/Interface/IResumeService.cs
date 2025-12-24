using Job.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Interface
{ 
   
    
        public interface IResumeService
        {
        bool HasResume(int userId);
        //void UploadResume(int userId, IFormFile file, string webRootPath);
        void UploadResume(ResumeUploadDto dto, string webRootPath);

    }


}
