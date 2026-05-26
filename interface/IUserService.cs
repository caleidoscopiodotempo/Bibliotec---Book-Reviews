using MVC_Biblioteca.Models;
using MVC_Biblioteca.Interfaces;

namespace MVC_Biblioteca.Interfaces
{
    public interface IUsuarioService
    {
        Task<User?> AutenticarUsuario(string email, string senha);
    }
}