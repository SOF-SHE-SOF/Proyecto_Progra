using System.ComponentModel.DataAnnotations;

namespace ProyectoProgra.Models
{
    public class CriaturaPeligrosa : CriaturaMagica
    {
        private string requierePermisoEspecial = "";

        public CriaturaPeligrosa(string idCriatura, string nombre, string nivelExtincion, double costoBaseAtencion,
                                 string tipoAlimentacion, int nivelAdaptacion, string reservaMagica, string cuidadorAsignado,
                                 string requierePermisoEspecial)
            : base(idCriatura, nombre, nivelExtincion, "Peligrosa", costoBaseAtencion, tipoAlimentacion, nivelAdaptacion, reservaMagica, cuidadorAsignado)
        {
            this.RequierePermisoEspecial = requierePermisoEspecial;
        }

        public CriaturaPeligrosa() : base()
        {
            this.Categoria = "Peligrosa";
            this.RequierePermisoEspecial = "";
        }

        [Display(Name = "Requiere permiso especial")]
        [Required(ErrorMessage = "Debe indicar si requiere permiso especial")]
        public string RequierePermisoEspecial { get => requierePermisoEspecial; set => requierePermisoEspecial = value; }
    }
}
