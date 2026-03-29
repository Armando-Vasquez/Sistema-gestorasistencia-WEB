using GestorAsistencia.Models.materia;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models.estudiante
{
    [Table("estudianteSeccion")]
    public class seccionEstudiante
	{
        [Key]
        [Required(ErrorMessage = "El ID de la sección del estudiante es obligatoria")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "El ID de la seccion del estudiante debe tener al menos 6 caracteres")]
        [DisplayName("ID Sección Estudiante")]
        public string idEstudianteSeccion { get; set; }

        [Required(ErrorMessage = "El carnet del estudiante es obligatorio")]
        [StringLength(12, MinimumLength = 6, ErrorMessage = "El carnet debe tener 12 caracteres")]
        [DisplayName("Carnet")]
        public string carnet { get; set; }

        [Required(ErrorMessage = "El ID de la sección es obligatorio")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "El ID de la seccion debe tener al menos 6 caracteres")]
        [DisplayName("ID Sección")]
        public string idSeccionMateria { get; set; }

        [ForeignKey("carnet")]
        public virtual estudiante Estudiante { get; set; }

        [ForeignKey("idSeccionMateria")]
        public virtual seccionMateria SeccionMateria { get; set; }
    }
}