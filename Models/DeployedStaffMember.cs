using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMvcProject.Models
{
    public class DeployedStaffMember
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Staff name is required.")]
        public string? StaffName { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string? StaffDesignation { get; set; }

        public int WorkServiceFormViewModelId { get; set; }

        [ForeignKey("WorkServiceFormViewModelId")]
        public WorkServiceFormViewModel? WorkServiceForm { get; set; }
    }
}