using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.materia;

namespace GestorAsistencia.Models.usuario
{
    public class usuarioContext : DbContext
    {
        public usuarioContext() : base("GACONN") { }

        public DbSet<usuario> usuarios { get; set; }
        public DbSet<seccionDocente> seccionDocentes { get; set; }
        public DbSet<seccionMateria> seccionMaterias { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuración de la relación seccionEstudiante con Estudiante
            modelBuilder.Entity<seccionDocente>()
                .HasRequired(sd => sd.Usuario)
                .WithMany()
                .HasForeignKey(sd => sd.idDocente)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<seccionDocente>()
                .HasRequired(sd => sd.SeccionMateria)
                .WithMany()
                .HasForeignKey(sd => sd.idSeccionMateria)
                .WillCascadeOnDelete(false);

            // Eliminamos la configuración de muchos a muchos que está causando el problema
            // Ya que seccionEstudiante ya maneja esta relación

            // Configuración de la clave única compuesta en seccionEstudiante
            modelBuilder.Entity<seccionDocente>()
                .HasIndex(sd => new { sd.idDocente, sd.idSeccionMateria })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}