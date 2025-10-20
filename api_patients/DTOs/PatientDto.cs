using System.ComponentModel.DataAnnotations;

namespace PatientsApi.DTOs
{
    public class PatientDto
    {
        [Required (ErrorMessage = "El tipo de documento es obligatorio")]
        [StringLength(10, ErrorMessage = "El tipo de documento no puede superar 10 caracteres")]
        public string DocumentType { get; set; } = null!;

        [Required (ErrorMessage = "El número de documento es obligatorio")]
        [StringLength(20, ErrorMessage = "El número de documento no puede superar 20 caracteres")]
        public string DocumentNumber { get; set; } = null!;

        [Required (ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres")]
        public string FirstName { get; set; } = null!;

        [Required (ErrorMessage = "El apellido es obligatorio")]
        [StringLength(80, ErrorMessage = "El apellido no puede superar 80 caracteres")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [PastDate(ErrorMessage = "La fecha de nacimiento no es valida")]
        public DateTime BirthDate { get; set; }

        [StringLength(20, ErrorMessage = "El número de teléfono no puede superar 20 caracteres")]
        public string? PhoneNumber { get; set; } = null!;

        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [StringLength(120, ErrorMessage = "El correo no puede superar 120 caracteres")]
        public string? Email { get; set; } = null!;
    }

    public class PastDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null) return true;
            if (value is DateTime date)
            {
                if(date <= DateTime.Today)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
