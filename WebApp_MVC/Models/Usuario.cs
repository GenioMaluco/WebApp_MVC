using System.ComponentModel.DataAnnotations;

namespace WebApp_MVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="El email es Obligatorio")]
        [EmailAddress(ErrorMessage ="El formato de correo no es valido")]
        public string Email {  get; set; }

        [Required(ErrorMessage ="La contraña es obligatoria")]
        [StringLength(100,MinimumLength = 6, ErrorMessage ="La contraseña debe tener al menos 6 caracteres")]
        public string Password {  get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }
    }
}
