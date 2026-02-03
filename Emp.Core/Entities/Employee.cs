using System.ComponentModel.DataAnnotations;

namespace Emp.Core.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(4, MinimumLength = 4, ErrorMessage = "Employee code must be 4 characters.")]
        public string EmployeeCode { get; set; }

        [Required(ErrorMessage = "Name is required"), StringLength(100, MinimumLength = 3, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage ="date is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
		[Required(ErrorMessage = "Gender is required.")]
		public string Gender { get; set; }

		[Required(ErrorMessage ="salary is required.")]
        [Range(0, double. MaxValue, ErrorMessage ="salary must be numerc")]
        public decimal Salary { get; set; }
	}
}
