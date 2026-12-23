using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Report
    {
        // Unique ID for the report.
        public int Id { get; set; }

        // Associated rental agreement.
        [Required]
        public Order? Order { get; set; }

        // Report description (max 500 characters).
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        // Creation date of the report.
        public DateTime DateReport { get; set; } = DateTime.Now;

        // Report category (e.g., Maintenance, Security).
        [Required(ErrorMessage = "Category is required")]
        public ReportCategory? Category { get; set; }

        // Current status of the report (default: Pending).
        public ReportStatus? Status { get; set; } = ReportStatus.Pending;

        // Picture related to the report (e.g., image of the location).
        public string? Picture { get; set; }

        // Priority level of the report (default: Medium).
        public PriorityLevel? Priority { get; set; } = PriorityLevel.Medium;

        // Optional resolution note (max 1000 characters).
        [StringLength(1000, ErrorMessage = "Resolution note cannot exceed 1000 characters")]
        public string? ResolutionNote { get; set; }

        // Default constructor.
        public Report() { }


      
    }

    // Add these enums (create a new file or place at bottom)
    public enum ReportCategory
    {
        Maintenance,
        Security,
        Cleaning,
        Billing,
        Noise,
        Safety,
        Other
    }

    public enum ReportStatus
    {
        Pending,
        InProgress,
        Resolved,
        Escalated
    }

    public enum PriorityLevel
    {
        Low,
        Medium,
        High,
        Emergency
    }
}
