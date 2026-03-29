using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using GestorAsistencia.Models.materia;

namespace GestorAsistencia.Models.estudiante
{
	public class estudianteContext : DbContext
	{
        public estudianteContext() : base("GACONN") { }

        public DbSet<estudiante> estudiantes { get; set; }
        public DbSet<seccionEstudiante> seccionEstudiantes { get; set; }
        public DbSet<seccionMateria> seccionMaterias { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuración de la relación seccionEstudiante con Estudiante
            modelBuilder.Entity<seccionEstudiante>()
                .HasRequired(se => se.Estudiante)
                .WithMany()
                .HasForeignKey(se => se.carnet)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<seccionEstudiante>()
                .HasRequired(se => se.SeccionMateria)
                .WithMany()
                .HasForeignKey(se => se.idSeccionMateria)
                .WillCascadeOnDelete(false);

            // Eliminamos la configuración de muchos a muchos que está causando el problema
            // Ya que seccionEstudiante ya maneja esta relación

            // Configuración de la clave única compuesta en seccionEstudiante
            modelBuilder.Entity<seccionEstudiante>()
                .HasIndex(se => new { se.carnet, se.idSeccionMateria })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}