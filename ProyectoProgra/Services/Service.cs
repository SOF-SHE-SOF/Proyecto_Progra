using System.Data.Entity;
using ProyectoProgra.Models;

namespace ProyectoProgra.Services
{
    public class Service : DbContext
    {
        public DbSet<Usuario> usuarios { get; set; }
        public DbSet<Reserva> reservas { get; set; }
        public DbSet<CuidadorMagico> cuidadores { get; set; }
        public DbSet<CriaturaMagica> criaturas { get; set; }
        public DbSet<Inspeccion> inspecciones { get; set; }

        public Service() : base("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RegistroCriaturasMagicas;Integrated Security=True;")
        {
            usuarios = Set<Usuario>();
            reservas = Set<Reserva>();
            cuidadores = Set<CuidadorMagico>();
            criaturas = Set<CriaturaMagica>();
            inspecciones = Set<Inspeccion>();
        }

        #region Metodos de la reserva
        // Integrante 2
        #endregion

        #region Metodos de la criatura magica
        // Integrante 3
        #endregion

        #region Metodos del cuidador magico
        public void agregarCuidador(CuidadorMagico cuidador)
        {
            cuidador.IdCuidador = generarIdCuidador();
            cuidadores.Add(cuidador);
            SaveChanges();
        }

        public List<CuidadorMagico> mostrarCuidadores()
        {
            return cuidadores.ToList();
        }

        public List<CuidadorMagico> filtrarCuidadores(string especialidad)
        {
            return cuidadores.Where(c => c.Especialidad == especialidad).ToList();
        }

        public CuidadorMagico buscarCuidador(string id)
        {
            var cuidadorBuscado = cuidadores.FirstOrDefault(c => c.IdCuidador == id);
            if (cuidadorBuscado != null)
                return cuidadorBuscado;
            else throw new Exception("Ese cuidador no se encuentra registrado");
        }

        public void eliminarCuidador(CuidadorMagico cuidador)
        {
            cuidadores.Remove(cuidador);
            SaveChanges();
        }

        public void actualizarCuidador(CuidadorMagico cuidador)
        {
            var cuidadorBuscado = cuidadores.FirstOrDefault(c => c.IdCuidador == cuidador.IdCuidador);
            if (cuidadorBuscado != null)
            {
                // El IdCuidador nunca se actualiza, solo se usa para buscar el registro
                cuidadorBuscado.Nombre = cuidador.Nombre;
                cuidadorBuscado.Especialidad = cuidador.Especialidad;
                cuidadorBuscado.AniosExperiencia = cuidador.AniosExperiencia;
                cuidadorBuscado.NivelCertificacion = cuidador.NivelCertificacion;
                SaveChanges();
            }
            else throw new Exception("No se encontraron registros de ese cuidador");
        }

        // Toma el número más alto registrado y le suma 1, así no se repite aunque se eliminen cuidadores
        private string generarIdCuidador()
        {
            int mayor = 0;
            foreach (var cuidador in cuidadores.ToList())
            {
                int numero = int.Parse(cuidador.IdCuidador!.Substring(3));
                if (numero > mayor)
                    mayor = numero;
            }
            return "CM-" + (mayor + 1).ToString("D2");
        }

        #endregion

        #region Metodos de la inspeccion
        // Integrante 2
        #endregion

        #region Metodos del usuario
        // Integrante 1
        #endregion
    }
}

// Prueba de conexion con GitHub
