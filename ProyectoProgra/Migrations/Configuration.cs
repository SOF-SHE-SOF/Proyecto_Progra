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
                new Usuario("111111111", "Administrador del sistema", "Administrador", new DateTime(2026, 12, 1), "Activo", "Admin2026", "Admin2026"),
                new Usuario("119980486", "Sherry Sofía Avalos Aburto", "Administrador", new DateTime(2026, 12, 9), "Activo", "saburto", "saburto"));

            // Costo = hábitat + nivel de protección + barreras mágicas
            var reserva1 = new Reserva("RM-01", "Bosque de los Susurros", "Bosque protegido", "Reforzado", "Monteverde, Puntarenas", "Sí");
            reserva1.CostoConservacion = 1000 + 1500 + 1000;
            var reserva2 = new Reserva("RM-02", "Laguna Cristalina", "Reserva acuática", "Básico", "Tortuguero, Limón", "No");
            reserva2.CostoConservacion = 1500 + 500;
            context.reservas.AddOrUpdate(r => r.IdReserva, reserva1, reserva2);

            context.cuidadores.AddOrUpdate(c => c.IdCuidador,
                new CuidadorMagico("CM-01", "Elena Mora", "Tierra", 8, "Alto"),
                new CuidadorMagico("CM-02", "Diego Rojas", "Agua", 3, "Medio"));

            // Una criatura de cada categoría; el costo se calcula con calcularCostoAtencion()
            var criatura1 = new CriaturaDomestica("CRI-01", "Escarbato", "Medio", 150, "Omnívora", 80, "Bosque de los Susurros", "Elena Mora", "Alto");
            var criatura2 = new CriaturaSalvaje("CRI-02", "Hipogrifo", "Bajo", 400, "Carnívora", 55, "Bosque de los Susurros", "Elena Mora", "Montañas del norte");
            var criatura3 = new CriaturaPeligrosa("CRI-03", "Serpiente de agua", "Alto", 600, "Carnívora", 20, "Laguna Cristalina", "Diego Rojas", "Sí");
            criatura1.calcularCostoAtencion();
            criatura2.calcularCostoAtencion();
            criatura3.calcularCostoAtencion();
            context.criaturas.AddOrUpdate(c => c.IdCriatura, criatura1, criatura2, criatura3);

            context.inspecciones.AddOrUpdate(i => i.IdInspeccion,
                new Inspeccion("INS-01", new DateTime(2026, 12, 5), "Realizada", "Bosque de los Susurros", "Barreras en buen estado"),
                new Inspeccion("INS-02", new DateTime(2026, 12, 15), "Programada", "Laguna Cristalina", "Revisión mensual del agua"));
        }
    }
}
