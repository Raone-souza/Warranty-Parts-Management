using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Wpm_warranty_control.Controllers
{
    public class AccountController : Controller
    {



        public IActionResult Login()
        {
            return View();
        }


        
        public IActionResult ForgotPassword()
        {
            return View();
        }
    }
}