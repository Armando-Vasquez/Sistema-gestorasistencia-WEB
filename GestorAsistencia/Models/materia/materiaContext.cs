using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models.materia
{
	public class materiaContext : DbContext
	{
        public materiaContext() : base("GACONN") { }

        public DbSet<materia> materias { get; set; }
        public DbSet<seccionMateria> seccionesMateria { get; set; }
        public DbSet<cicloAcademico> ciclosAcademicos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuración de la relación entre materia y seccionMateria
            modelBuilder.Entity<seccionMateria>() 
                .HasRequired(s => s.Materia)
                .WithMany(m => m.Secciones)
                .HasForeignKey(s => s.idMateria)
                .WillCascadeOnDelete(false);

            // Configuración de la restricción única
            modelBuilder.Entity<seccionMateria>()
                .HasIndex(s => new { s.idMateria, s.idCiclo })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}