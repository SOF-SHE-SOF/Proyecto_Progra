using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoProgra.Models
{
    // Representa los datos de acceso y gestión que se guardan en la tabla Usuario.
    [Table("Usuario")]
    public class Usuario
    {
        private string cedula = "";

        private string nombre = "";

        private string cargo = "";

        private DateTime fechaRegistro;

        private string estado = "";

        private string contrasena = "";

        private string confirmacionContrasena = "";

        // Permite crear un usuario con todos sus datos, incluidos los de prueba.
        public Usuario(string cedula, string nombre, string cargo, DateTime fechaRegistro, string estado,
                       string contrasena, string confirmacionContrasena)
        {
            this.Cedula = cedula;
            this.Nombre = nombre;
            this.Cargo = cargo;
            this.FechaRegistro = fechaRegistro;
            this.Estado = estado;
            this.Contrasena = contrasena;
            this.ConfirmacionContrasena = confirmacionContrasena;
        }

        // Inicializa los campos para que MVC pueda construir el modelo del formulario.
        public Usuario()
        {
            this.Cedula = "";
            this.Nombre = "";
            this.Cargo = "";
            this.FechaRegistro = DateTime.Today;
            this.Estado = "";
            this.Contrasena = "";
            this.ConfirmacionContrasena = "";
        }

        // La cédula es el usuario para iniciar sesión
        [Key]
        [Display(Name = "Cédula")]
        [MaxLength(20, ErrorMessage = "La cédula no puede tener más de 20 caracteres")]
        [Required(ErrorMessage = "Debe ingresar la cédula")]
        // Valida que la cédula contenga únicamente dígitos.
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "La cédula solo debe contener números.")]
        public string Cedula { get => cedula; set => cedula = value; }

        // Nombre del usuario que se muestra en el listado.
        [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Required(ErrorMessage = "Debe ingresar el nombre")]
        public string Nombre { get => nombre; set => nombre = value; }

        // Cargo que identifica la función del usuario.
        [Required(ErrorMessage = "Debe seleccionar el cargo")]
        public string Cargo { get => cargo; set => cargo = value; }

        // Fecha en que se registra el usuario.
        [Display(Name = "Fecha de registro")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Debe ingresar la fecha de registro")]
        public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }

        // El estado indica si el usuario puede ingresar.
        [Required(ErrorMessage = "Debe seleccionar el estado")]
        public string Estado { get => estado; set => estado = value; }

        // La contraseña se utiliza para validar el ingreso.
        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe ingresar la contraseña")]
        public string Contrasena { get => contrasena; set => contrasena = value; }

        // Solo se usa para validar en el formulario, no se guarda en la base de datos
        [NotMapped]
        [Display(Name = "Confirmación de contraseña")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [Compare("Contrasena", ErrorMessage = "La contraseña y su confirmación no coinciden")]
        public string ConfirmacionContrasena { get => confirmacionContrasena; set => confirmacionContrasena = value; }
    }
}
