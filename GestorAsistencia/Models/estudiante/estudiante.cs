using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using GestorAsistencia.Models.materia;

namespace GestorAsistencia.Models.estudiante
{
    [Table("estudiante")] // Especifica el nombre exacto de la tabla en la base de datos
    public class estudiante
    {
        public estudiante()
        {
            activo = true;
            // Cambiamos la inicialización para usar la colección de inscripciones en vez de secciones directamente
            SeccionesEstudiantes = new HashSet<seccionEstudiante>();
        }

        [Key] // Indica que este campo es la clave primaria
        [Required(ErrorMessage = "El carnet de estudiante es obligatorio")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "El carnet debe tener 12 caracteres")]
        [DisplayName("Carnet")]
        public string carnet { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder los 150 caracteres")]
        [DisplayName("Nombre")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "La carrera es obligatoria")]
        [StringLength(100, ErrorMessage = "La carrera no puede exceder los 100 caracteres")]
        [DisplayName("Carrera")]
        public string carrera { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [StringLength(100, ErrorMessage = "El email no puede exceder los 100 caracteres")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        [DisplayName("Email")]
        public string email { get; set; }

        [DisplayName("Activo")]
        public bool activo { get; set; }

        [NotMapped]
        public string activoDescripcion
        {
            get
            {
                // Si activo es true, retorna "Sí", si es false, retorna "No"
                return activo ? "Sí" : "No";
            }
        }

        // Relación con seccionEstudiante en lugar de seccionMateria directamente
        [InverseProperty("Estudiante")]
        public virtual ICollection<seccionEstudiante> SeccionesEstudiantes { get; set; }

        // Propiedad no mapeada para facilitar el acceso a las secciones
        [NotMapped]
        public virtual ICollection<seccionMateria> Secciones { get; set; }
    }
}