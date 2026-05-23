using Ein.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;


namespace EinRedMesh.Data.DataContext
{
    public class EinDataContext:DbContext 
    {
        public EinDataContext(DbContextOptions<EinDataContext> options) : base(options)
        {

        }
        public DbSet<AlumnoEntity> Alumnos { get; set; }
        public DbSet<GeneracionEntity> Generacion { get; set; }
        public DbSet<GrupoEntity> Grupo   { get; set; }

    }
}
