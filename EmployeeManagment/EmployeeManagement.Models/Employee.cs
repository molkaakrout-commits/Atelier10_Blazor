using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 100 caractères.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "La date de naissance est obligatoire.")]
        public DateTime DateOfBrith { get; set; }

        public Gender Gender { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un département.")]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        [Required(ErrorMessage = "Le nom de la photo est obligatoire.")]
        public string? PhotoPath { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
