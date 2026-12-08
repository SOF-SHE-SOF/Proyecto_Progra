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
        // Verifica que la cédula no esté registrada y guarda el usuario en la base.
        public void agregarUsuario(Usuario usuario)
        {
            if (usuarios.Any(u => u.Cedula == usuario.Cedula))
                throw new InvalidOperationException("Ya existe un usuario con esa cédula.");
            usuarios.Add(usuario);
            SaveChanges();
        }

        // Combina los filtros indicados; si están vacíos devuelve todos los usuarios.
        public List<Usuario> mostrarUsuarios(string? nombre, string? cargo, string? estado)
        {
            var consulta = usuarios.AsQueryable();
            if (!string.IsNullOrWhiteSpace(nombre))
                consulta = consulta.Where(u => u.Nombre.Contains(nombre));
            if (!string.IsNullOrWhiteSpace(cargo))
                consulta = consulta.Where(u => u.Cargo == cargo);
            if (!string.IsNullOrWhiteSpace(estado))
                consulta = consulta.Where(u => u.Estado == estado);
            return consulta.ToList();
        }

        // Busca por la cédula, que es la clave del usuario.
        public Usuario buscarUsuario(string cedula)
        {
            return usuarios.FirstOrDefault(u => u.Cedula == cedula)
                ?? throw new InvalidOperationException("No se encontró el usuario.");
        }

        // Modifica los datos permitidos y conserva la cédula y la contraseña.
        public void actualizarUsuario(Usuario usuario)
        {
            var usuarioBuscado = buscarUsuario(usuario.Cedula);
            usuarioBuscado.Nombre = usuario.Nombre;
            usuarioBuscado.Cargo = usuario.Cargo;
            usuarioBuscado.FechaRegistro = usuario.FechaRegistro;
            usuarioBuscado.Estado = usuario.Estado;
            // EF valida también la confirmación no persistida antes de guardar.
            usuarioBuscado.ConfirmacionContrasena = usuarioBuscado.Contrasena;
            SaveChanges();
        }

        // Cambia la contraseña del usuario buscado por cédula.
        public void actualizarContrasena(string cedula, string contrasena)
        {
            var usuarioBuscado = buscarUsuario(cedula);
            usuarioBuscado.Contrasena = contrasena;
            usuarioBuscado.ConfirmacionContrasena = contrasena;
            SaveChanges();
        }

        // Elimina el usuario encontrado y guarda el cambio.
        public void eliminarUsuario(Usuario usuario)
        {
            usuarios.Remove(usuario);
            SaveChanges();
        }

        // Autoriza el ingreso solo si existe la cédula, está activa y la contraseña coincide.
        public Usuario login(string cedula, string contrasena)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Cedula == cedula);
            if (usuario == null || usuario.Estado != "Activo" ||
                !string.Equals(usuario.Contrasena, contrasena, StringComparison.Ordinal))
                throw new InvalidOperationException("Cédula o contraseña incorrecta, o usuario inactivo.");
            return usuario;
        }
        #endregion
    }
}

// Prueba de conexion con GitHub
