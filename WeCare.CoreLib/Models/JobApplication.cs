using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class JobApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        // Foreign Keys
        [ForeignKey("JobId")]
        public int JobId { get; set; }

        [ForeignKey("WorkerId")]
        public int WorkerId { get; set; }



        // JobApplication Properties (from diagram)
        public string ProposalMessage { get; set; } = string.Empty;

        public decimal? ProposedRate { get; set; }

        public DateTime? ResponsedAt { get; set; }



        // Navigation Properties
        public Job? Job { get; set; }
        public Worker? Worker { get; set; }



        // NO relationship to Booking - removed collection navigation
    }
}
