using Job.Models;
using Job.Repository.Interface;
using Job.Services.Interface;
using Microsoft.AspNetCore.Http;


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Implementation
{
    public class ResumeService : IResumeService
    {
        private readonly IJobSeekerRepo _repo;

        public ResumeService(IJobSeekerRepo repo)
        {
            _repo = repo;
        }

        //public void UploadResume(int userId, IFormFile file, string webRootPath)
        //{
        //    if (file == null || file.Length == 0)
        //        throw new Exception("Resume is required");

        //    var allowed = new[] { ".pdf", ".doc", ".docx" };
        //    var ext = Path.GetExtension(file.FileName).ToLower();

        //    if (!allowed.Contains(ext))
        //        throw new Exception("Invalid file type");

        //    var seeker = _repo.GetByUserId(userId);
        //    if (seeker == null)
        //        throw new Exception("JobSeeker not found");

        //    var folder = Path.Combine(webRootPath, "resumes");
        //    if (!Directory.Exists(folder))
        //        Directory.CreateDirectory(folder);

        //    var fileName = $"resume_{seeker.JobSeekerId}_{Guid.NewGuid()}{ext}";
        //    var path = Path.Combine(folder, fileName);

        //    using var stream = new FileStream(path, FileMode.Create);
        //    file.CopyTo(stream);

        //    seeker.ResumePath = "/resumes/" + fileName;
        //    seeker.Skills = dto.Skills;
        //    seeker.Experience = dto.Experience;
        //    seeker.Location = dto.Location;

        //    _repo.Update(seeker);
        //    _repo.Save();
        //}
        public void UploadResume(ResumeUploadDto dto, string webRootPath)
        {
            if (dto.Resume == null || dto.Resume.Length == 0)
                throw new Exception("Resume is required");

            var seeker = _repo.GetByUserId(dto.UserId);
            if (seeker == null)
                throw new Exception("JobSeeker not found");

            var ext = Path.GetExtension(dto.Resume.FileName).ToLower();
            var allowed = new[] { ".pdf", ".doc", ".docx" };
            if (!allowed.Contains(ext))
                throw new Exception("Invalid file type");

            var folder = Path.Combine(webRootPath, "resumes");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"resume_{seeker.JobSeekerId}_{Guid.NewGuid()}{ext}";
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            dto.Resume.CopyTo(stream);

            // ✅ Update all jobseeker fields
            seeker.ResumePath = "/resumes/" + fileName;
            seeker.Skills = dto.Skills;
            seeker.Experience = dto.Experience;
            seeker.Location = dto.Location;

            _repo.Update(seeker);
            _repo.Save();
        }
        public bool HasResume(int userId)
        {
            return _repo.HasResumeByUserId(userId);
        }


    }
}