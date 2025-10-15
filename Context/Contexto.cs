using Microsoft.EntityFrameworkCore;
using GestionPrestamos.Api.Models;

namespace GestionPrestamos.Context
{
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }

        public virtual DbSet<Prestamos> Prestamos { get; set; }
    }
}