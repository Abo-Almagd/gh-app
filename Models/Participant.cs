using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParticipantsApp.Models;

public class Participant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1000, 10_000_000, ErrorMessage = "Salary must be a positive amount.")]
    [Column(TypeName = "decimal(12,2)")]
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [Required]
    [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Mobile number is required.")]
    [Phone]
    [StringLength(20)]
    [Display(Name = "Mobile Number")]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job description is required.")]
    [StringLength(500)]
    [Display(Name = "Job Description")]
    public string JobDescription { get; set; } = string.Empty;
}
