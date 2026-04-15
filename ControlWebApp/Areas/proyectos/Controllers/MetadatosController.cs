using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DBModelSQL.DataModel;
using ControlDefiniciones.enums;
using System.Data.Entity.Validation;
using Angle.Models;
using System.IO;
using ControlViewModel.Proyectos.Admin;

namespace Angle.Areas.proyectos.Controllers
{
    public class MetadatosController : Controller
    {
        // GET: proyectos/Metadatos
        public ActionResult Index()
        {
            return View();
        }
    }
}