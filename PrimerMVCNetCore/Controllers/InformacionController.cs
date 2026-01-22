using Microsoft.AspNetCore.Mvc;
using PrimerMVCNetCore.Models;

namespace PrimerMVCNetCore.Controllers
{
    public class InformacionController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ViewControllerPost()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ViewControllerPost
            (Persona persona,string aficiones)
        {
            ViewData["MENSAJE"] = $"Nombre: {persona.Nombre}, Email: {persona.Email}, Edad: {persona.Edad} - Aficiones: {aficiones}";
            return View();
        }
        //recibir informacion mediante VIEWCONTROLLERGET
        public IActionResult VistaControladorGet
            (string saludo, int? year)
        {
            //Solo podemos admitir nulos con System.nullable
            System.Nullable<int> num = null;
            string dato = null;

            if (saludo != null)
            {
                //PARA COMPROBAR QUE HEMOS RECIBIDO LOS DATOS MEDIANTE
                // UN ACTIONLINK, DEVOLVEMOS UN MENSAJE A LA VISTA PARA DIBUJARLO
                ViewData["MENSAJE"] = saludo + " en el año " + year;
            }
            //En todos los tipos primitivos no podemos tener null por lo que sera 0
            //exceptuando que usemos el System.nullable o poniento int?
            else if (year != 0 || year != null){
                ViewData["MENSAJE"] = saludo + " sin year";
            }
            else
            {
                ViewData["MENSAJE"] = "Aqui nadie saluda ya... pero hay year " + year;
            }

                return View();
        }
        
        public IActionResult ControladorVista()
        {
            // VAMOS A ENVIAR INFORMACION SIMPLE A NUESTRA VISTA
            ViewData["NOMBRE"] = "Alumno";
            ViewData["edad"] = 25;
            ViewBag.DiaSemana = "Juernes";
            return View();
        }
        public IActionResult ControladorVistaModel()
        {
            Persona persona = new Persona();
            persona.Nombre = "Angel";
            persona.Email = "angel.pinto@tajamar365.com";
            persona.Edad = 20;
            // si en el return no enviamos persona y lo usamos en la vista nos dara error
            return View(persona);
        }
    }
}
