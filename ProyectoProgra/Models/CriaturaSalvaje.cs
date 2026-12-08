using System.ComponentModel.DataAnnotations;

namespace ProyectoProgra.Models
{
    public class CriaturaSalvaje : CriaturaMagica
    {
        private string regionOrigen = "";

        public CriaturaSalvaje(string idCriatura, string nombre, string nivelExtincion, double costoBaseAtencion,
                               string tipoAlimentacion, int nivelAdaptacion, string reservaMagica, string cuidadorAsignado,
                               string regionOrigen)
            : base(idCriatura, nombre, nivelExtincion, "Salvaje", costoBaseAtencion, tipoAlimentacion, nivelAdaptacion, reservaMagica, cuidadorAsignado)
        {
            this.RegionOrigen = regionOrigen;
        }

        public CriaturaSalvaje() : base()
        {
            this.Categoria = "Salvaje";
            this.RegionOrigen = "";
        }

    

        [Display(Name = "Región de origen")]
        [Required(ErrorMessage = "Debe ingresar la región de origen")]
        public string RegionOrigen { get => regionOrigen; set => regionOrigen = value; }
    }
}
