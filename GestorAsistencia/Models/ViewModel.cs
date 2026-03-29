using GestorAsistencia.Models.materia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models
{
    // ViewModel para la vista principal de materias
    public class materiaViewModel
    {
        // Lista de materias con sus secciones
        public List<materia.materia> Materias { get; set; }

        // Filtros para búsqueda
        public string Filtro { get; set; }
        public int? FiltroCicloId { get; set; }

        public materiaViewModel()
        {
            Materias = new List<materia.materia>();
        }
    }

    // ViewModel para ver los estudiantes de una sección específica
    public class SeccionEstudiantesViewModel
    {
        public string IdSeccion { get; set; }
        public string NombreMateria { get; set; }
        public string SeccionCodigo { get; set; }
        public string Horario { get; set; }
        public DateTime Fecha { get; set; }
        public List<EstudianteAsistenciaViewModel> Estudiantes { get; set; }

        // Nuevo campo para la sección de materia
        public string IdSeccionMateria { get; set; }

        public SeccionEstudiantesViewModel()
        {
            Estudiantes = new List<EstudianteAsistenciaViewModel>();
            Fecha = DateTime.Today;
        }
    }

    // ViewModel para cada estudiante en la lista de asistencia
    public class EstudianteAsistenciaViewModel
    {
        public string IdEstudianteSeccion { get; set; }
        public string NombreEstudiante { get; set; }
        public string SeccionCodigo { get; set; }
        public bool Asistencia { get; set; }
        public string Comentario { get; set; }

        // Nuevo campo para la sección de materia
        public string IdSeccionMateria { get; set; }

        // Id del docente sección para la asistencia
        public string IdDocenteSeccion { get; set; }
    }

    // ViewModel para el registro histórico de asistencia por docente
    public class RegistroAsistenciaDocenteViewModel
    {
        public string IdDocente { get; set; }
        public string NombreDocente { get; set; }
        public List<AsistenciaHistoricoViewModel> RegistrosAsistencia { get; set; }

        public RegistroAsistenciaDocenteViewModel()
        {
            RegistrosAsistencia = new List<AsistenciaHistoricoViewModel>();
        }
    }

    // Modelo mejorado para el reporte
    public class AsistenciaHistoricoViewModel
    {
        public string NombreAlumno { get; set; }
        public string Materia { get; set; }
        public string Aula { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string FechaFormateada => FechaRegistro.ToString("dd/MM/yyyy");
        public bool Asistio { get; set; }
        public string AsistenciaTexto => Asistio ? "Presente" : "Ausente";
        public string Comentario { get; set; }
        public string Docente { get; set; }
        public string Seccion { get; set; }
        public string Carnet { get; set; }
    }

    // Modelo principal simplificado para la vista de historial de asistencia
    public class HistorialAsistenciaViewModel
    {
        public string IdDocente { get; set; }
        public string NombreDocente { get; set; }
        public string NombreMateria { get; set; }
        public string CodigoSeccion { get; set; }
        public List<AsistenciaHistoricoViewModel> RegistrosAsistencia { get; set; }

        public HistorialAsistenciaViewModel()
        {
            RegistrosAsistencia = new List<AsistenciaHistoricoViewModel>();
        }
    }

    // Nuevo ViewModel para guardar la asistencia
    public class GuardarAsistenciaViewModel
    {
        public List<asistencia.asistencia> Asistencias { get; set; }
        public string IdDocenteSeccion { get; set; }
        public string IdSeccionMateria { get; set; }
        public DateTime Fecha { get; set; }

        public GuardarAsistenciaViewModel()
        {
            Asistencias = new List<asistencia.asistencia>();
            Fecha = DateTime.Today;
        }
    }

    // ViewModel creado pero no utilizado
    public class AsistenciaEntradaViewModel
    {
        public string idEstudianteSeccion { get; set; }
        public bool Asistio { get; set; }
        public string Comentario { get; set; }
    }

    // ViewModel para el reporte de asistencia
    public class ReporteAsistenciaViewModel
    {
        public string Nombre { get; set; }
        public string Materia { get; set; }
        public string Aula { get; set; }
        public DateTime Fecha { get; set; }
        public bool Asistio { get; set; }
        public string Asistencia => Asistio ? "Presente" : "Ausente";
        public string Comentario { get; set; }
    }
}