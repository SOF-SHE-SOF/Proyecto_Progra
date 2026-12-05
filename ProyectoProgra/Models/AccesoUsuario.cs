using System.ComponentModel.DataAnnotations;

namespace ProyectoProgra.Models
{
    public class AccesoUsuario
    {
        [Display(Name = "Cédula")]
        [Required(ErrorMessage = "Debe ingresar la cédula")]
        public string Cedula { get; set; } = "";

        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe ingresar la contraseña")]
        public string Contrasena { get; set; } = "";
    }

    public class CambioContrasena
    {
        [Display(Name = "Contraseña nueva")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe ingresar la contraseña nueva")]
        public string Contrasena { get; set; } = "";

        [Display(Name = "Confirmación de contraseña")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [Compare(nameof(Contrasena), ErrorMessage = "La contraseña y su confirmación no coinciden")]
        public string ConfirmacionContrasena { get; set; } = "";
    }
}
