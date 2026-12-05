namespace ProyectoProgra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CriaturaMagica",
                c => new
                    {
                        IdCriatura = c.String(nullable: false, maxLength: 10),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        NivelExtincion = c.String(nullable: false),
                        Categoria = c.String(nullable: false),
                        CostoBaseAtencion = c.Double(nullable: false),
                        TipoAlimentacion = c.String(nullable: false),
                        NivelAdaptacion = c.Int(nullable: false),
                        ReservaMagica = c.String(nullable: false),
                        CuidadorAsignado = c.String(nullable: false),
                        CostoAtencion = c.Double(nullable: false),
                        NivelDocilidad = c.String(),
                        RequierePermisoEspecial = c.String(),
                        RegionOrigen = c.String(),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.IdCriatura);
            
            CreateTable(
                "dbo.CuidadorMagico",
                c => new
                    {
                        IdCuidador = c.String(nullable: false, maxLength: 10),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Especialidad = c.String(nullable: false),
                        AniosExperiencia = c.Int(nullable: false),
                        NivelCertificacion = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.IdCuidador);
            
            CreateTable(
                "dbo.Inspeccion",
                c => new
                    {
                        IdInspeccion = c.String(nullable: false, maxLength: 10),
                        Fecha = c.DateTime(nullable: false),
                        Estado = c.String(nullable: false),
                        ReservaMagica = c.String(nullable: false),
                        Observaciones = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.IdInspeccion);
            
            CreateTable(
                "dbo.Reserva",
                c => new
                    {
                        IdReserva = c.String(nullable: false, maxLength: 10),
                        NombreReserva = c.String(nullable: false, maxLength: 100),
                        TipoHabitat = c.String(nullable: false),
                        NivelProteccion = c.String(nullable: false),
                        Ubicacion = c.String(nullable: false, maxLength: 150),
                        BarrerasMagicas = c.String(nullable: false),
                        CostoConservacion = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.IdReserva);
            
            CreateTable(
                "dbo.Usuario",
                c => new
                    {
                        Cedula = c.String(nullable: false, maxLength: 20),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Cargo = c.String(nullable: false),
                        FechaRegistro = c.DateTime(nullable: false),
                        Estado = c.String(nullable: false),
                        Contrasena = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Cedula);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Usuario");
            DropTable("dbo.Reserva");
            DropTable("dbo.Inspeccion");
            DropTable("dbo.CuidadorMagico");
            DropTable("dbo.CriaturaMagica");
        }
    }
}
