using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Core.Entities
{
    public class Jobseeker
    {
        [Key]
        public int JobSeekerId { get; set; }

        public int UserId { get; set; }

        public string? Skills { get; set; }
        public int? Experience { get; set; }

        public string? ResumePath { get; set; }   
        public string? Location { get; set; }
    }
}
