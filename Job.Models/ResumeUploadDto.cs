using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Job.Models
{
    public class ResumeUploadDto
    {
        public int UserId { get; set; }
        public IFormFile Resume { get; set; }
        public string? Skills { get; set; }
        public int? Experience { get; set; }
        public string? Location { get; set; }
    }
}
