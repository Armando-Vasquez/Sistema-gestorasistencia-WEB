using GestorAsistencia.Models.materia;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models.usuario
{
    [Table("docenteSeccion ")]
    public class seccionDocente
	{
        [Key]
        [Required(ErrorMessage = "El ID de la sección del docente es obligatoria")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "El ID de la seccion del docente debe tener al menos 6 caracteres")]
        [DisplayName("ID Sección Docente")]
        public string idDocenteSeccion { get; set; }

        [Required(ErrorMessage = "El id del docente es obligatorio")]
        [StringLength(12, MinimumLength = 3, ErrorMessage = "El ID debe tener entre 3 y 12 caracteres")]
        [DisplayName("ID Docente")]
        public string idDocente { get; set; }

        [Required(ErrorMessage = "El ID de la sección es obligatorio")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "El ID de la seccion debe tener al menos 6 caracteres")]
        [DisplayName("ID Sección")]
        public string idSeccionMateria { get; set; }

        [ForeignKey("idDocente")]
        public virtual usuario Usuario { get; set; }

        [ForeignKey("idSeccionMateria")]
        public virtual seccionMateria SeccionMateria { get; set; }
    }
}