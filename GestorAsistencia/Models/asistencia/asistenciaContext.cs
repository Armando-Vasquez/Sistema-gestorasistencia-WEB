using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.materia;
using GestorAsistencia.Models.usuario;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models.asistencia
{
	public class asistenciaContext : DbContext
    {
        public asistenciaContext() : base("GACONN") { }
        public DbSet<asistencia> asistencias { get; set; }
        public DbSet<seccionDocente> SeccionDocente { get; set; }
        public DbSet<seccionEstudiante> seccionEstudiante { get; set; }
        public DbSet<seccionMateria> seccionMateria { get; set; }

        // Configurarion de las llaves foraneas
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<asistencia>()
                .HasRequired(a => a.SeccionDocente)
                .WithMany()
                .HasForeignKey(a => a.idDocenteSeccion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<asistencia>()
                .HasRequired(a => a.SeccionEstudiante)
                .WithMany()
                .HasForeignKey(a => a.idEstudianteSeccion)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<asistencia>()
                .HasRequired(a => a.SeccionMateria)
                .WithMany()
                .HasForeignKey(a => a.idSeccionMateria)
                .WillCascadeOnDelete(false);

            // ÍNDICE ÚNICO compuesto para evitar duplicados
            modelBuilder.Entity<asistencia>()
                .HasIndex(a => new { a.idEstudianteSeccion, a.idDocenteSeccion, a.idSeccionMateria })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}