using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoProgra.Models
{
    [Table("Inspeccion")]
    public class Inspeccion
    {
        private string idInspeccion = "";

        private DateTime fecha;

        private string estado = "";

        private string reservaMagica = "";

        private string observaciones = "";

        public Inspeccion(string idInspeccion, DateTime fecha, string estado, string reservaMagica, string observaciones)
        {
            this.IdInspeccion = idInspeccion;
            this.Fecha = fecha;
            this.Estado = estado;
            this.ReservaMagica = reservaMagica;
            this.Observaciones = observaciones;
        }

        public Inspeccion()
        {
            this.IdInspeccion = "";
            this.Fecha = DateTime.Today;
            this.Estado = "";
            this.ReservaMagica = "";
            this.Observaciones = "";
        }

        // Lo genera el sistema (INS-01, INS-02...), nunca se pide en el formulario
        [Key]
        [MaxLength(10)]
        [Display(Name = "Id inspección")]
        public string IdInspeccion { get => idInspeccion; set => idInspeccion = value; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Debe ingresar la fecha")]
        public DateTime Fecha { get => fecha; set => fecha = value; }

        [Required(ErrorMessage = "Debe seleccionar el estado")]
        public string Estado { get => estado; set => estado = value; }

        // Guarda el nombre de la reserva seleccionada
        [Display(Name = "Reserva mágica")]
        [Required(ErrorMessage = "Debe seleccionar la reserva mágica")]
        public string ReservaMagica { get => reservaMagica; set => reservaMagica = value; }

        [MaxLength(500, ErrorMessage = "Las observaciones no pueden tener más de 500 caracteres")]
        [Required(ErrorMessage = "Debe ingresar las observaciones")]
        public string Observaciones { get => observaciones; set => observaciones = value; }
    }
}
