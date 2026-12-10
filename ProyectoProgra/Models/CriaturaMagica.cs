using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoProgra.Models
{
    // Clase padre: CriaturaDomestica, CriaturaSalvaje y CriaturaPeligrosa heredan de ella
    // y se guardan todas en la misma tabla
    [Table("CriaturaMagica")]
    public class CriaturaMagica 
    {
        private string idCriatura = "";

        private string nombre = "";

        private string nivelExtincion = "";

        private string categoria = "";

        private double costoBaseAtencion;

        private string tipoAlimentacion = "";

        private int nivelAdaptacion;

        private string reservaMagica = "";

        private string cuidadorAsignado = "";

        private double costoAtencion;

        public CriaturaMagica(string idCriatura, string nombre, string nivelExtincion, string categoria, double costoBaseAtencion,
                              string tipoAlimentacion, int nivelAdaptacion, string reservaMagica, string cuidadorAsignado)
        {
            this.IdCriatura = idCriatura;
            this.Nombre = nombre;
            this.NivelExtincion = nivelExtincion;
            this.Categoria = categoria;
            this.CostoBaseAtencion = costoBaseAtencion;
            this.TipoAlimentacion = tipoAlimentacion;
            this.NivelAdaptacion = nivelAdaptacion;
            this.ReservaMagica = reservaMagica;
            this.CuidadorAsignado = cuidadorAsignado;
            this.CostoAtencion = 0;
        }

        public CriaturaMagica()
        {
            this.IdCriatura = "";
            this.Nombre = "";
            this.NivelExtincion = "";
            this.Categoria = "";
            this.CostoBaseAtencion = 0;
            this.TipoAlimentacion = "";
            this.NivelAdaptacion = 1;
            this.ReservaMagica = "";
            this.CuidadorAsignado = "";
            this.CostoAtencion = 0;
        }

        // Lo genera el sistema (CRI-01, CRI-02...), nunca se pide en el formulario
        [Key]
        [MaxLength(10)]
        [Display(Name = "Id criatura")]
        public string IdCriatura { get => idCriatura; set => idCriatura = value; }

        [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Required(ErrorMessage = "Debe ingresar el nombre")]
        public string Nombre { get => nombre; set => nombre = value; }

        [Display(Name = "Nivel de extinción")]
        [Required(ErrorMessage = "Debe seleccionar el nivel de extinción")]
        public string NivelExtincion { get => nivelExtincion; set => nivelExtincion = value; }

        [Display(Name = "Categoría")]
        [Required(ErrorMessage = "Debe seleccionar la categoría")]
        public string Categoria { get => categoria; set => categoria = value; }

        [Display(Name = "Costo base de atención")]
        [Required(ErrorMessage = "Debe ingresar el costo base de atención")]
        [Range(0, double.MaxValue, ErrorMessage = "El costo base de atención no puede ser negativo")]
        public double CostoBaseAtencion { get => costoBaseAtencion; set => costoBaseAtencion = value; }

        [Display(Name = "Tipo de alimentación")]
        [Required(ErrorMessage = "Debe seleccionar el tipo de alimentación")]
        public string TipoAlimentacion { get => tipoAlimentacion; set => tipoAlimentacion = value; }

        [Display(Name = "Nivel de adaptación")]
        [Required(ErrorMessage = "Debe ingresar el nivel de adaptación")]
        [Range(1, 100, ErrorMessage = "El nivel de adaptación debe estar entre 1 y 100")]
        public int NivelAdaptacion { get => nivelAdaptacion; set => nivelAdaptacion = value; }

        // Guarda el nombre de la reserva seleccionada
        [Display(Name = "Reserva mágica")]
        [Required(ErrorMessage = "Debe seleccionar la reserva mágica")]
        public string ReservaMagica { get => reservaMagica; set => reservaMagica = value; }

        // Guarda el nombre del cuidador seleccionado
        [Display(Name = "Cuidador asignado")]
        [Required(ErrorMessage = "Debe seleccionar el cuidador asignado")]
        public string CuidadorAsignado { get => cuidadorAsignado; set => cuidadorAsignado = value; }

        [Display(Name = "Costo de atención")]
        public double CostoAtencion
        {
            get => costoAtencion; set => costoAtencion = value;
        }

        public void calcularCostoAtencion()
        {
            double costo = this.CostoBaseAtencion;

            // Según el tipo de alimentación
            switch (this.TipoAlimentacion)
            {
                case "Herbívora": costo += 100; break;
                case "Carnívora": costo += 350; break;
                case "Omnívora": costo += 200; break;
            }

            // Según el nivel de adaptación
            if (this.NivelAdaptacion <= 30)
                costo += 500;
            else if (this.NivelAdaptacion <= 70)
                costo += 300;
            else
                costo += 150;

            this.CostoAtencion = costo;
        }
    }
    }

