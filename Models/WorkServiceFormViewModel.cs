using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcProject.Models
{
    public class WorkServiceFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Reference Number is required.")]
        [StringLength(100)]
        public string? RefNo { get; set; }

        [Required(ErrorMessage = "Recorded By is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? RecordedBy { get; set; }

        [Required(ErrorMessage = "Officer Incharge is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? OfficerIncharge { get; set; }

        [Required(ErrorMessage = "Name Tasked is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? NameTasked { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string? Designation { get; set; }

        // 🔥 Yahan fix add kiya gaya hai taake SQL database ko format samajh aa jaye 🔥
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EstimatedCost { get; set; }

        [Required(ErrorMessage = "Details attached at is required.")]
        public string? DetailsAttachedAt { get; set; }

        [Required(ErrorMessage = "Verified By Officer is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? VerifiedByOfficer { get; set; }

        [Required(ErrorMessage = "Please select Store Status.")]
        public string? StoreStatus { get; set; }

        [Required(ErrorMessage = "Recommendation is required.")]
        public string? Recommendation { get; set; }

        [Required(ErrorMessage = "Please select a Sanction Type.")]
        public string? SanctionType { get; set; }

        [Required(ErrorMessage = "Technical Sanction Dir(W&S) is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? TechnicalSanctionDir { get; set; }

        [Required(ErrorMessage = "Execution Officer Incharge is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? ExecutionOfficerIncharge { get; set; }

        [Required(ErrorMessage = "Execution Officer Designation is required.")]
        public string? ExecutionOfficerDesignation { get; set; }

        [Required(ErrorMessage = "Recoupment Dir(W&S) is required.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Numbers are not allowed. Please use letters only.")]
        public string? RecoupmentDirWS { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public string? ProfilePicPath { get; set; }

        [NotMapped]
        public IFormFile? ProfileImage { get; set; }

        // 🔥 NAYA: Form kisne banaya hai, uska record rakhne ke liye 🔥
        public string? CreatorUsername { get; set; }

        // One-to-Many Relation for Team Members
        public ICollection<DeployedStaffMember> DeployedStaffMembers { get; set; } = new List<DeployedStaffMember>();
    }
}