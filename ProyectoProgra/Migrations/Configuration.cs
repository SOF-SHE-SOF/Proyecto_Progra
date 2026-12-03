namespace ProyectoProgra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using ProyectoProgra.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<ProyectoProgra.Services.Service>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            ContextKey = "ProyectoProgra.Services.Service";
        }

        protected override void Seed(ProyectoProgra.Services.Service context)
        {
            // Datos de prueba: se cargan cada vez que se ejecuta update-database y no se duplican

            context.usuarios.AddOrUpdate(u => u.Cedula,
                new Usuario("111111111", "Administrador del sistema", "Administrador", new DateTime(2026, 12, 1), "Activo", "Admin2026", "Admin2026"));

            // Costo = hábitat + nivel de protección + barreras mágicas
            var reserva1 = new Reserva("RM-01", "Bosque de los Susurros", "Bosque protegido", "Reforzado", "Monteverde, Puntarenas", "Sí");
            reserva1.CostoConservacion = 1000 + 1500 + 1000;
            var reserva2 = new Reserva("RM-02", "Laguna Cristalina", "Reserva acuática", "Básico", "Tortuguero, Limón", "No");
            reserva2.CostoConservacion = 1500 + 500;
            context.reservas.AddOrUpdate(r => r.IdReserva, reserva1, reserva2);

            context.cuidadores.AddOrUpdate(c => c.IdCuidador,
                new CuidadorMagico("CM-01", "Elena Mora", "Tierra", 8, "Alto"),
                new CuidadorMagico("CM-02", "Diego Rojas", "Agua", 3, "Medio"));
        }
    }
}
