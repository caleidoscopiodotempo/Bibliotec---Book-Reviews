using Microsoft.AspNetCore.Mvc;
using MVC_Biblioteca.Interfaces; 
using MVC_Biblioteca.Models; 

namespace MVC_Biblioteca.Controllers
{
    public class Login : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public Login(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost] 
        public async Task<IActionResult> Logar(string email, string senha)
        { 
            // Alterado de Usuario? para User?
            User? usuario = await _usuarioService.AutenticarUsuario(email, senha);
            
            if (usuario != null) // Agora o operador != vai funcionar perfeitamente!
            {
                return RedirectToAction("Index", "Home");
            }
            
            ModelState.AddModelError("", "Email ou senha inválidos.");
            return View("Index");
        }
    }
}