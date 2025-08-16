using System;
using System.ComponentModel.DataAnnotations;

namespace ContactsManager.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Contact Name")]
        public string ContactName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Group Name")]
        public string? GroupName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Hire date")]
        public DateTime? HireDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Birthday { get; set; }
    }
}