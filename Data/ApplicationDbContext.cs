using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PruebaEvaluacion02.Models;

namespace PruebaEvaluacion02.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas (DbSet)
        public DbSet<Inmueble> Inmuebles { get; set; } = null!;
        public DbSet<Visita> Visitas { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Restricción única: Codigo
            builder.Entity<Inmueble>()
                .HasIndex(i => i.Codigo)
                .IsUnique();

            // Semilla de datos (4 inmuebles)
            builder.Entity<Inmueble>().HasData(
                new Inmueble
                {
                    Id = 1,
                    Codigo = "INM-001",
                    Titulo = "Departamento céntrico",
                    Ciudad = "Lima",
                    Direccion = "Av. Principal 123",
                    Dormitorios = 2,
                    Banos = 1,
                    MetrosCuadrados = 60,
                    Precio = 120000,
                    Activo = true,
                    Imagen = "/images/depto1.jpg"
                },
                new Inmueble
                {
                    Id = 2,
                    Codigo = "INM-002",
                    Titulo = "Casa familiar",
                    Ciudad = "Arequipa",
                    Direccion = "Calle Falsa 456",
                    Dormitorios = 3,
                    Banos = 2,
                    MetrosCuadrados = 110,
                    Precio = 250000,
                    Activo = true,
                    Imagen = "/images/casa1.jpg"
                },
                new Inmueble
                {
                    Id = 3,
                    Codigo = "INM-003",
                    Titulo = "Oficina moderna",
                    Ciudad = "Cusco",
                    Direccion = "Cll. Oficina 10",
                    Dormitorios = 0,
                    Banos = 1,
                    MetrosCuadrados = 45,
                    Precio = 80000,
                    Activo = true,
                    Imagen = "/images/oficina1.jpg"
                },
                new Inmueble
                {
                    Id = 4,
                    Codigo = "INM-004",
                    Titulo = "Local comercial",
                    Ciudad = "Lima",
                    Direccion = "Av. Comercio 77",
                    Dormitorios = 0,
                    Banos = 1,
                    MetrosCuadrados = 70,
                    Precio = 150000,
                    Activo = true,
                    Imagen = "/images/local1.jpg"
                }
            );
        }
    }
}

