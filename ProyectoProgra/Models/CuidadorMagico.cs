using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoProgra.Models
{
    [Table("CuidadorMagico")]
    public class CuidadorMagico
    {
        private string idCuidador = "";

        private string nombre = "";

        private string especialidad = "";

        private int aniosExperiencia;

        private string nivelCertificacion = "";

        public CuidadorMagico(string idCuidador, string nombre, string especialidad, int aniosExperiencia, string nivelCertificacion)
        {
            this.IdCuidador = idCuidador;
            this.Nombre = nombre;
            this.Especialidad = especialidad;
            this.AniosExperiencia = aniosExperiencia;
            this.NivelCertificacion = nivelCertificacion;
        }

        public CuidadorMagico()
        {
            this.IdCuidador = "";
            this.Nombre = "";
            this.Especialidad = "";
            this.AniosExperiencia = 0;
            this.NivelCertificacion = "";
        }

        // Lo genera el sistema (CM-01, CM-02...), nunca se pide en el formulario
        [Key]
        [MaxLength(10)]
        [Display(Name = "Id cuidador")]
        public string IdCuidador { get => idCuidador; set => idCuidador = value; }

        [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Required(ErrorMessage = "Debe ingresar el nombre")]
        public string Nombre { get => nombre; set => nombre = value; }

        [Required(ErrorMessage = "Debe seleccionar la especialidad")]
        public string Especialidad { get => especialidad; set => especialidad = value; }

        [Display(Name = "Años de experiencia")]
        [Required(ErrorMessage = "Debe ingresar los años de experiencia")]
        [Range(0, 100, ErrorMessage = "Los años de experiencia deben estar entre 0 y 100")]
        public int AniosExperiencia { get => aniosExperiencia; set => aniosExperiencia = value; }

        [Display(Name = "Nivel de certificación")]
        [Required(ErrorMessage = "Debe seleccionar el nivel de certificación")]
        public string NivelCertificacion { get => nivelCertificacion; set => nivelCertificacion = value; }
    }
}
