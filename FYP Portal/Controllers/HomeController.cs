using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using FYP_Portal.App_Start;
using FYP_Portal.Models;
using FYP_Portal.Helper;

namespace FYP_Portal.Controllers
{
     [CustomAuthorize("Employee")]
    public class HomeController : Controller
    {
        private LearningContext db = new LearningContext();
        
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DashBoard()
        {
            return View();
        }
        
        

    }
}
