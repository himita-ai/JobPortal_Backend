using Job.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Core.Context
{
    public class JobContext: DbContext
    {
        public JobContext(DbContextOptions<JobContext> option)
           : base(option)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Jobs> Jobs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Jobseeker> JobSeekers{ get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobApplication>()
                .HasKey(x => x.ApplicationId);

            base.OnModelCreating(modelBuilder);
       
            modelBuilder.Entity<Jobs>()
                .HasKey(j => j.JobId);


            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
               .HasKey(u => u.UserId);

            base.OnModelCreating(modelBuilder);
        }
    }


    
}
