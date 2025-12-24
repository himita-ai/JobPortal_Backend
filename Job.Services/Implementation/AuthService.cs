using Job.Core.Entities;
using Job.Models;
using Job.Repository.Implementation;
using Job.Repository.Interface;
using Job.Services.Helpers;
using Job.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepo _repo;
        // Add a private readonly field for IJobSeekerRepo
        private readonly IJobSeekerRepo _jobSeekerRepo;
        public AuthService(IUserRepo repo, IJobSeekerRepo jobSeekerRepo)
        {
            _repo = repo;
            _jobSeekerRepo = jobSeekerRepo;
        }


        public bool Register(RegisterDto dto)
        {
            if (_repo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHelper.Hash(dto.Password),
                Phone = dto.Phone,
                UserType = dto.UserType,
                CreatedAt = DateTime.Now
            };

            _repo.Add(user);
            _repo.Save();
            var savedUser = _repo.GetByEmail(dto.Email);


           if (dto.UserType == "JobSeeker")
           {
             var jobSeeker = new Jobseeker
             {
            UserId = user.UserId,
            Skills = null,
            Experience = 0,
            ResumePath = null,
            Location = null
        };

        _jobSeekerRepo.Add(jobSeeker);
        _jobSeekerRepo.Save();
    }
      return true;  

        }

        public object Login(LoginDto dto)
        {
            var user = _repo.GetByEmail(dto.Email);
            if (user == null)
                throw new Exception("Invalid credentials");

            if (user.PasswordHash != PasswordHelper.Hash(dto.Password))
                throw new Exception("Invalid credentials");

            return new { user.UserId, user.FullName, user.Email };
        }

        // Update the constructor to accept IJobSeekerRepo as a parameter
    
    }
}
