using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoProgra.Models
{
    [Table("Reserva")]
    public class Reserva
    {
        private string idReserva = "";

        private string nombreReserva = "";

        private string tipoHabitat = "";

        private string nivelProteccion = "";

        private string ubicacion = "";

        private string barrerasMagicas = "";

        private double costoConservacion;

        public Reserva(string idReserva, string nombreReserva, string tipoHabitat, string nivelProteccion,
                       string ubicacion, string barrerasMagicas)
        {
            this.IdReserva = idReserva;
            this.NombreReserva = nombreReserva;
            this.TipoHabitat = tipoHabitat;
            this.NivelProteccion = nivelProteccion;
            this.Ubicacion = ubicacion;
            this.BarrerasMagicas = barrerasMagicas;
            this.CostoConservacion = 0;
        }

        public Reserva()
        {
            this.IdReserva = "";
            this.NombreReserva = "";
            this.TipoHabitat = "";
            this.NivelProteccion = "";
            this.Ubicacion = "";
            this.BarrerasMagicas = "";
            this.CostoConservacion = 0;
        }

        // Lo genera el sistema (RM-01, RM-02...), nunca se pide en el formulario
        [Key]
        [MaxLength(10)]
        [Display(Name = "Id reserva")]
        public string IdReserva { get => idReserva; set => idReserva = value; }

        [Display(Name = "Nombre de la reserva")]
        [MaxLength(100, ErrorMessage = "El nombre de la reserva no puede tener más de 100 caracteres")]
        [Required(ErrorMessage = "Debe ingresar el nombre de la reserva")]
        public string NombreReserva { get => nombreReserva; set => nombreReserva = value; }

        [Display(Name = "Tipo de hábitat")]
        [Required(ErrorMessage = "Debe seleccionar el tipo de hábitat")]
        public string TipoHabitat { get => tipoHabitat; set => tipoHabitat = value; }

        [Display(Name = "Nivel de protección")]
        [Required(ErrorMessage = "Debe seleccionar el nivel de protección")]
        public string NivelProteccion { get => nivelProteccion; set => nivelProteccion = value; }

        [Display(Name = "Ubicación")]
        [MaxLength(150, ErrorMessage = "La ubicación no puede tener más de 150 caracteres")]
        [Required(ErrorMessage = "Debe ingresar la ubicación")]
        public string Ubicacion { get => ubicacion; set => ubicacion = value; }

        [Display(Name = "Barreras mágicas")]
        [Required(ErrorMessage = "Debe indicar si tiene barreras mágicas")]
        public string BarrerasMagicas { get => barrerasMagicas; set => barrerasMagicas = value; }

        [Display(Name = "Costo de conservación")]
        public double CostoConservacion { get => costoConservacion; set => costoConservacion = value; }

        public void calcularCostoConservacion()
        {
            double costoHabitat = 0;
            if (TipoHabitat == "Bosque protegido")
                costoHabitat = 1000;
            else if (TipoHabitat == "Reserva acuática")
                costoHabitat = 1500;
            else if (TipoHabitat == "Santuario de montaña")
                costoHabitat = 1200;
            else if (TipoHabitat == "Desierto mágico")
                costoHabitat = 1300;

            double costoProteccion = 0;
            if (NivelProteccion == "Básico")
                costoProteccion = 500;
            else if (NivelProteccion == "Reforzado")
                costoProteccion = 1500;
            else if (NivelProteccion == "Máximo")
                costoProteccion = 3000;

            double costoBarreras = 0;
            if (BarrerasMagicas == "Sí")
                costoBarreras = 1000;

            CostoConservacion = costoHabitat + costoProteccion + costoBarreras;
        }
    }
}
