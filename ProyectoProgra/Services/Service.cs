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

        #region Metodos del cuidador magico
        public void agregarCuidador(CuidadorMagico cuidador)
        {
            // El nombre no se puede repetir porque las criaturas lo usan
            if (cuidadores.Any(c => c.Nombre == cuidador.Nombre))
                throw new Exception("Ya existe un cuidador con ese nombre");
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
            if (criaturas.Any(c => c.CuidadorAsignado == cuidador.Nombre))
                throw new Exception("No se puede eliminar el cuidador porque tiene criaturas mágicas asignadas");
            cuidadores.Remove(cuidador);
            SaveChanges();
        }

        public void actualizarCuidador(CuidadorMagico cuidador)
        {
            var cuidadorBuscado = cuidadores.FirstOrDefault(c => c.IdCuidador == cuidador.IdCuidador);
            if (cuidadorBuscado != null)
            {
                if (cuidadores.Any(c => c.Nombre == cuidador.Nombre && c.IdCuidador != cuidador.IdCuidador))
                    throw new Exception("Ya existe un cuidador con ese nombre");
                // El IdCuidador nunca se actualiza, solo se usa para buscar el registro
                // Si cambia el nombre, se cambia también en las criaturas que tiene asignadas
                foreach (var criatura in criaturas.Where(c => c.CuidadorAsignado == cuidadorBuscado.Nombre).ToList())
                    criatura.CuidadorAsignado = cuidador.Nombre;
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
        public Usuario loginUsuario(string cedula, string contrasena)
        {
            var usuarioLogueado = usuarios.FirstOrDefault(u => u.Cedula == cedula);
            if (usuarioLogueado == null)
                throw new Exception("El usuario no existe, no se permite el ingreso al sistema");
            else if (usuarioLogueado.Contrasena != contrasena)
                throw new Exception("La contraseña es incorrecta, no se permite el ingreso al sistema");
            else if (usuarioLogueado.Estado != "Activo")
                throw new Exception("El usuario se encuentra inactivo, no se permite el ingreso al sistema");
            else
                return usuarioLogueado;
        }

        public void agregarUsuario(Usuario usuario)
        {
            // La cédula no se puede repetir porque es el usuario para ingresar
            if (usuarios.Any(u => u.Cedula == usuario.Cedula))
                throw new Exception("Ya existe un usuario con esa cédula");
            usuarios.Add(usuario);
            SaveChanges();
        }

        public List<Usuario> mostrarUsuarios()
        {
            return usuarios.ToList();
        }

        public List<Usuario> filtrarUsuarios(string nombre, string cargo, string estado)
        {
            var listaUsuarios = usuarios.ToList();
            if (!string.IsNullOrEmpty(nombre))
                listaUsuarios = listaUsuarios.Where(u => u.Nombre.ToLower().Contains(nombre.ToLower())).ToList();
            if (!string.IsNullOrEmpty(cargo))
                listaUsuarios = listaUsuarios.Where(u => u.Cargo == cargo).ToList();
            if (!string.IsNullOrEmpty(estado))
                listaUsuarios = listaUsuarios.Where(u => u.Estado == estado).ToList();
            return listaUsuarios;
        }

        public Usuario buscarUsuario(string cedula)
        {
            var usuarioBuscado = usuarios.FirstOrDefault(u => u.Cedula == cedula);
            if (usuarioBuscado != null)
                return usuarioBuscado;
            else throw new Exception("Ese usuario no se encuentra registrado");
        }

        public void eliminarUsuario(Usuario usuario)
        {
            usuarios.Remove(usuario);
            SaveChanges();
        }

        public void actualizarUsuario(Usuario usuario)
        {
            var usuarioBuscado = usuarios.FirstOrDefault(u => u.Cedula == usuario.Cedula);
            if (usuarioBuscado != null)
            {
                // La cédula y la contraseña no se actualizan
                usuarioBuscado.Nombre = usuario.Nombre;
                usuarioBuscado.Cargo = usuario.Cargo;
                usuarioBuscado.FechaRegistro = usuario.FechaRegistro;
                usuarioBuscado.Estado = usuario.Estado;
                // La confirmación no se guarda en la base, pero debe coincidir para poder guardar
                usuarioBuscado.ConfirmacionContrasena = usuarioBuscado.Contrasena;
                SaveChanges();
            }
            else throw new Exception("No se encontraron registros de ese usuario");
        }

        public void actualizarContrasena(string cedula, string contrasena, string confirmacionContrasena)
        {
            if (string.IsNullOrEmpty(contrasena))
                throw new Exception("Debe ingresar la contraseña");
            if (contrasena != confirmacionContrasena)
                throw new Exception("La contraseña y su confirmación no coinciden");
            var usuarioBuscado = usuarios.FirstOrDefault(u => u.Cedula == cedula);
            if (usuarioBuscado != null)
            {
                usuarioBuscado.Contrasena = contrasena;
                usuarioBuscado.ConfirmacionContrasena = confirmacionContrasena;
                SaveChanges();
            }
            else throw new Exception("Ese usuario no se encuentra registrado");
        }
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

