using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;
using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.usuario;
using GestorAsistencia.Models.materia;

namespace GestorAsistencia.Models.asistencia
{
    [Table("asistencia")]
    public class asistencia
	{
        [Key]
        public int idAsistencia { get; set; }

        [Required]
        public string idEstudianteSeccion { get; set; }

        [Required]
        public string idDocenteSeccion { get; set; }

        [Required]
        public string idSeccionMateria { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public bool Asistencia { get; set; }

        [StringLength(255)]
        [DisplayName("Comentario")]
        public string comentario { get; set; }

        public DateTime? fechaRegistro { get; set; }

        public string usuarioRegistro { get; set; }

        [ForeignKey("idEstudianteSeccion")]
        public virtual seccionEstudiante SeccionEstudiante { get; set; }

        [ForeignKey("idDocenteSeccion")]
        public virtual seccionDocente SeccionDocente { get; set; }

        [ForeignKey("idSeccionMateria")]
        public virtual seccionMateria SeccionMateria { get; set; }

        [ForeignKey("usuarioRegistro")]
        public virtual usuario.usuario UsuarioRegistro { get; set; }

        public asistencia()
        {
            fechaRegistro = DateTime.Now;
            Asistencia = false;
        }

        public class HistorialAsistenciaViewModel
        {
            public string IdDocente { get; set; }
            public string NombreDocente { get; set; }
            public string NombreMateria { get; set; }
            public string CodigoSeccion { get; set; }

            public List<AsistenciaHistoricoViewModel> RegistrosAsistencia { get; set; } = new List<AsistenciaHistoricoViewModel>();
        }

        public class AsistenciaHistoricoViewModel
        {
            public int IdAsistencia { get; set; }
            public string NombreAlumno { get; set; }
            public string Materia { get; set; }
            public string SeccionCodigo { get; set; }
            public DateTime FechaRegistro { get; set; }
            public bool Asistio { get; set; }
            public string Comentario { get; set; }
            public string IdSeccionMateria { get; set; }
        }
    }
}