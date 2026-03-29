using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GestorAsistencia.Models;
using GestorAsistencia.Models.Auth;
using System.Security.Cryptography;
using System.Text;

namespace GestorAsistencia.Controllers
{
    public class AuthController : Controller
    {
        GestorAsistenciaEntities db = new GestorAsistenciaEntities();

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // ActionResult para mostrar la vista de inicio de sesión
        [HttpPost]
        public ActionResult Index(Auth auth)
        {
            // Validamos que coloque la contraseña
            if (string.IsNullOrEmpty(auth.contrasena))
            {
                ModelState.AddModelError("contrasena", "La contraseña es obligatoria.");
                return View();
            }

            // Verifica que la contrsena tenga hash
            string hashedInputPassword = Sha256Hash(auth.contrasena);
            var query = db.usuario.SingleOrDefault(x => x.email == auth.email && x.contrasena == hashedInputPassword);
            if (query != null)
            {
                // Guardar datos básicos del usuario en sesión
                Session["idUsuario"] = query.idUsuario;
                Session["nombreUsuario"] = query.nombre;
                Session["idRol"] = query.idRol;

                Response.Write("<script>alert('Acceso concedido')</script>");
                if (query.idRol == 1)
                {
                    Response.Write("<script>alert('ACCESO ADMIN')</script>");

                    //Redirige al controlador de acción en lugar de retornar la vista de manera directamente
                    return RedirectToAction("Index", "Usuario");
                }
                else if (query.idRol == 2)
                {
                    // Usuario docente - Necesitamos obtener su ID de docente
                    var docente = db.usuario.SingleOrDefault(d => d.idUsuario == query.idUsuario);

                    if (docente != null)
                    {
                        // Guardar información del docente en la sesión
                        Session["idDocente"] = docente.idUsuario;
                        Session["nombreDocente"] = docente.nombre; // O usa query.nombre si prefieres
                    }

                    Response.Write("<script>alert('DOCENTE')</script>");
                    return RedirectToAction("Index", "Asistencia");
                }
                else
                {
                    return View();
                }
            }
            else
            {
                Response.Write("<script>alert('contraseña incorrecta')</script>");
                return View();
            }
        }

        // Encripta un mensaje colocada
        public string Sha256Hash(string value)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}