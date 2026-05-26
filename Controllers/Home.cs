using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace MVC_Biblioteca.Controllers
{
    [Route("[controller]")]
    public class HomeController : Controller    
    {
        public IActionResult Index()
        {
            return View();
        }

    
    }
}