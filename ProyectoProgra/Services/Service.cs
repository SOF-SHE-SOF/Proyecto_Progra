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

        #region Metodos de la criatura magica
        public void agregarCriatura(CriaturaMagica criatura)
        {
            validarReservaYCuidador(criatura);
            asignarCategoria(criatura);
            criatura.IdCriatura = generarIdCriatura();
            criatura.calcularCostoAtencion();
            criaturas.Add(criatura);
            SaveChanges();
        }

        public List<CriaturaMagica> mostrarCriaturas()
        {
            return criaturas.ToList();
        }

        public List<CriaturaMagica> filtrarCriaturas(string categoria)
        {
            return criaturas.Where(c => c.Categoria == categoria).ToList();
        }

        public CriaturaMagica buscarCriatura(string id)
        {
            var criaturaBuscada = criaturas.FirstOrDefault(c => c.IdCriatura == id);
            if (criaturaBuscada != null)
                return criaturaBuscada;
            else throw new Exception("Esa criatura no se encuentra registrada");
        }

        public void eliminarCriatura(CriaturaMagica criatura)
        {
            criaturas.Remove(criatura);
            SaveChanges();
        }

        public void actualizarCriatura(CriaturaMagica criatura)
        {
            var criaturaBuscada = criaturas.FirstOrDefault(c => c.IdCriatura == criatura.IdCriatura);
            if (criaturaBuscada != null)
            {
                validarReservaYCuidador(criatura);

                // El IdCriatura nunca se actualiza, solo se usa para buscar el registro
                // La categoría tampoco cambia: la define la clase de la criatura
                criaturaBuscada.Nombre = criatura.Nombre;
                criaturaBuscada.NivelExtincion = criatura.NivelExtincion;
                criaturaBuscada.CostoBaseAtencion = criatura.CostoBaseAtencion;
                criaturaBuscada.TipoAlimentacion = criatura.TipoAlimentacion;
                criaturaBuscada.NivelAdaptacion = criatura.NivelAdaptacion;
                criaturaBuscada.ReservaMagica = criatura.ReservaMagica;
                criaturaBuscada.CuidadorAsignado = criatura.CuidadorAsignado;

                // Los datos propios de cada categoría
                if (criaturaBuscada is CriaturaDomestica domesticaBuscada && criatura is CriaturaDomestica domestica)
                    domesticaBuscada.NivelDocilidad = domestica.NivelDocilidad;
                else if (criaturaBuscada is CriaturaSalvaje salvajeBuscada && criatura is CriaturaSalvaje salvaje)
                    salvajeBuscada.RegionOrigen = salvaje.RegionOrigen;
                else if (criaturaBuscada is CriaturaPeligrosa peligrosaBuscada && criatura is CriaturaPeligrosa peligrosa)
                    peligrosaBuscada.RequierePermisoEspecial = peligrosa.RequierePermisoEspecial;

                criaturaBuscada.calcularCostoAtencion();
                SaveChanges();
            }
            else throw new Exception("No se encontraron registros de esa criatura");
        }

        // Nombres para las listas desplegables del módulo de criaturas
        public List<string> nombresReservas()
        {
            return reservas.Select(r => r.NombreReserva).ToList();
        }

        public List<string> nombresCuidadores()
        {
            return cuidadores.Select(c => c.Nombre).ToList();
        }

        // La reserva y el cuidador deben estar previamente registrados
        private void validarReservaYCuidador(CriaturaMagica criatura)
        {
            if (!reservas.Any(r => r.NombreReserva == criatura.ReservaMagica))
                throw new Exception("La reserva mágica seleccionada no existe");

            if (!cuidadores.Any(c => c.Nombre == criatura.CuidadorAsignado))
                throw new Exception("El cuidador asignado seleccionado no existe");
        }

        // La categoría la define la clase de la criatura
        private void asignarCategoria(CriaturaMagica criatura)
        {
            if (criatura is CriaturaDomestica)
                criatura.Categoria = "Doméstica";
            else if (criatura is CriaturaSalvaje)
                criatura.Categoria = "Salvaje";
            else if (criatura is CriaturaPeligrosa)
                criatura.Categoria = "Peligrosa";
        }

        // Toma el número más alto registrado y le suma 1, así no se repite aunque se eliminen criaturas
        private string generarIdCriatura()
        {
            int mayor = 0;
            foreach (var criatura in criaturas.ToList())
            {
                int numero = int.Parse(criatura.IdCriatura!.Substring(4));
                if (numero > mayor)
                    mayor = numero;
            }
            return "CRI-" + (mayor + 1).ToString("D2");
        }

        #endregion
    }
}

