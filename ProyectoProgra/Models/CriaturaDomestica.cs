using System.ComponentModel.DataAnnotations;

namespace ProyectoProgra.Models
{
    public class CriaturaDomestica : CriaturaMagica
    {
        private string nivelDocilidad = "";

        public CriaturaDomestica(string idCriatura, string nombre, string nivelExtincion, double costoBaseAtencion,
                                 string tipoAlimentacion, int nivelAdaptacion, string reservaMagica, string cuidadorAsignado,
                                 string nivelDocilidad)
            : base(idCriatura, nombre, nivelExtincion, "Doméstica", costoBaseAtencion, tipoAlimentacion, nivelAdaptacion, reservaMagica, cuidadorAsignado)
        {
            this.NivelDocilidad = nivelDocilidad;
        }

        public CriaturaDomestica() : base()
        {
            this.Categoria = "Doméstica";
            this.NivelDocilidad = "";
        }

        [Display(Name = "Nivel de docilidad")]
        [Required(ErrorMessage = "Debe seleccionar el nivel de docilidad")]
        public string NivelDocilidad { get => nivelDocilidad; set => nivelDocilidad = value; }
    }
}
