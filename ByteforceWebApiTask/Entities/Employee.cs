using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ByteforceWebApiTask.Entities
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeId { get; set; }


        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }


        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }


        [Required]
        [MaxLength(100)]
        public string Email { get; set; }


        public DateOnly? DateOfBirth { get; set; }


        public bool IsActive { get; set; } = true;


        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}