using Job.Core.Context;
using Job.Repository.Implementation;
using Job.Repository.Interface;
using Job.Services.Implementation;
using Job.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Services
{
    public static class ConfigureService
    {
        public static void RegisterService(IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<JobContext>(option =>
            {
                option.UseSqlServer(config.GetConnectionString("Db_Connection"));
            });
            services.AddScoped<DbContext, JobContext>();
            services.AddScoped<IUserRepo, UserRepo>();
            services.AddScoped<IJobRepo, JobRepo>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJobService, JobService>();
            services.AddScoped<IJobSeekerRepo, JobSeekerRepo>();
            services.AddScoped<IResumeService, ResumeService>();
            services.AddScoped<IJobApplicationRepo, JobApplicationRepo>();
            services.AddScoped<IJobApplicationService, JobApplicationService>();

        }
    }
}

