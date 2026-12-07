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
        public void agregarReserva(Reserva reserva)
        {
            // El nombre no se puede repetir porque las otras tablas lo usan
            if (reservas.Any(r => r.NombreReserva == reserva.NombreReserva))
                throw new Exception("Ya existe una reserva con ese nombre");
            reserva.IdReserva = generarIdReserva();
            reserva.calcularCostoConservacion();
            reservas.Add(reserva);
            SaveChanges();
        }

        public List<Reserva> mostrarReservas()
        {
            return reservas.ToList();
        }

        public List<Reserva> filtrarReservas(string tipoHabitat)
        {
            return reservas.Where(r => r.TipoHabitat == tipoHabitat).ToList();
        }

        public Reserva buscarReserva(string id)
        {
            var reservaBuscada = reservas.FirstOrDefault(r => r.IdReserva == id);
            if (reservaBuscada != null)
                return reservaBuscada;
            else throw new Exception("Esa reserva no se encuentra registrada");
        }

        public void eliminarReserva(Reserva reserva)
        {
            if (criaturas.Any(c => c.ReservaMagica == reserva.NombreReserva))
                throw new Exception("No se puede eliminar la reserva porque tiene criaturas mágicas asignadas");
            if (inspecciones.Any(i => i.ReservaMagica == reserva.NombreReserva))
                throw new Exception("No se puede eliminar la reserva porque tiene inspecciones registradas");
            reservas.Remove(reserva);
            SaveChanges();
        }

        public void actualizarReserva(Reserva reserva)
        {
            var reservaBuscada = reservas.FirstOrDefault(r => r.IdReserva == reserva.IdReserva);
            if (reservaBuscada != null)
            {
                string nombreAnterior = reservaBuscada.NombreReserva;
                if (nombreAnterior != reserva.NombreReserva)
                {
                    if (reservas.Any(r => r.NombreReserva == reserva.NombreReserva))
                        throw new Exception("Ya existe una reserva con ese nombre");
                    // Se cambia el nombre también en criaturas e inspecciones
                    foreach (var criatura in criaturas.Where(c => c.ReservaMagica == nombreAnterior).ToList())
                        criatura.ReservaMagica = reserva.NombreReserva;
                    foreach (var inspeccion in inspecciones.Where(i => i.ReservaMagica == nombreAnterior).ToList())
                        inspeccion.ReservaMagica = reserva.NombreReserva;
                }
                reservaBuscada.NombreReserva = reserva.NombreReserva;
                reservaBuscada.TipoHabitat = reserva.TipoHabitat;
                reservaBuscada.NivelProteccion = reserva.NivelProteccion;
                reservaBuscada.Ubicacion = reserva.Ubicacion;
                reservaBuscada.BarrerasMagicas = reserva.BarrerasMagicas;
                reservaBuscada.calcularCostoConservacion();
                SaveChanges();
            }
            else throw new Exception("No se encontraron registros de esa reserva");
        }

        // Busca el número más alto y le suma 1
        private string generarIdReserva()
        {
            int mayor = 0;
            foreach (var reserva in reservas.ToList())
            {
                int numero = int.Parse(reserva.IdReserva!.Substring(3));
                if (numero > mayor)
                    mayor = numero;
            }
            return "RM-" + (mayor + 1).ToString("D2");
        }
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
        public void agregarInspeccion(Inspeccion inspeccion)
        {
            if (!reservas.Any(r => r.NombreReserva == inspeccion.ReservaMagica))
                throw new Exception("La reserva mágica seleccionada no existe");
            inspeccion.IdInspeccion = generarIdInspeccion();
            inspecciones.Add(inspeccion);
            SaveChanges();
        }

        public List<Inspeccion> mostrarInspecciones()
        {
            return inspecciones.ToList();
        }

        public List<Inspeccion> filtrarInspecciones(string estado)
        {
            return inspecciones.Where(i => i.Estado == estado).ToList();
        }

        public Inspeccion buscarInspeccion(string id)
        {
            var inspeccionBuscada = inspecciones.FirstOrDefault(i => i.IdInspeccion == id);
            if (inspeccionBuscada != null)
                return inspeccionBuscada;
            else throw new Exception("Esa inspección no se encuentra registrada");
        }

        public void eliminarInspeccion(Inspeccion inspeccion)
        {
            inspecciones.Remove(inspeccion);
            SaveChanges();
        }

        public void actualizarInspeccion(Inspeccion inspeccion)
        {
            var inspeccionBuscada = inspecciones.FirstOrDefault(i => i.IdInspeccion == inspeccion.IdInspeccion);
            if (inspeccionBuscada != null)
            {
                if (!reservas.Any(r => r.NombreReserva == inspeccion.ReservaMagica))
                    throw new Exception("La reserva mágica seleccionada no existe");
                inspeccionBuscada.Fecha = inspeccion.Fecha;
                inspeccionBuscada.Estado = inspeccion.Estado;
                inspeccionBuscada.ReservaMagica = inspeccion.ReservaMagica;
                inspeccionBuscada.Observaciones = inspeccion.Observaciones;
                SaveChanges();
            }
            else throw new Exception("No se encontraron registros de esa inspección");
        }

        // Busca el número más alto y le suma 1
        private string generarIdInspeccion()
        {
            int mayor = 0;
            foreach (var inspeccion in inspecciones.ToList())
            {
                int numero = int.Parse(inspeccion.IdInspeccion!.Substring(4));
                if (numero > mayor)
                    mayor = numero;
            }
            return "INS-" + (mayor + 1).ToString("D2");
        }
        #endregion

        #region Metodos del usuario
        // Integrante 1
        #endregion
    }
}

// Prueba de conexion con GitHub
