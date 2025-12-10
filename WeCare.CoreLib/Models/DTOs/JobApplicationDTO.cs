using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class JobApplicationDTO
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public int WorkerId { get; set; }
        public string ProposalMessage { get; set; } = string.Empty;
        public decimal? ProposedRate { get; set; }
        public DateTime? ResponsedAt { get; set; }
    }

    public class CreateJobApplicationDTO
    {
        public int JobId { get; set; }
        public int WorkerId { get; set; }
        public string ProposalMessage { get; set; } = string.Empty;
        public decimal? ProposedRate { get; set; }
    }

    public class UpdateJobApplicationDTO
    {
        public string? ProposalMessage { get; set; }
        public decimal? ProposedRate { get; set; }
        public DateTime? ResponsedAt { get; set; }
    }
}