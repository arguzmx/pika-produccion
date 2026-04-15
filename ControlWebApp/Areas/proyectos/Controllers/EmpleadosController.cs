
using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlUtil.Secutity;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.Admin;
using ControlViewModel.Proyectos.EmpleadosModelo;
using DBModelSQL.DataModel;
using ExcelDataReader;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace Angle.Areas.proyectos.Controllers
{
    public class EmpleadosController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();
        private Random rd;

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R')]
        public ActionResult _ImagenEmpleado(string IdEmpleado)
        {
            return base.PartialView(IdEmpleado);
        }


        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R')]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _ImagenEmpleado(string id, bool? c)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                ViewBag.logo = me.GetFotoEmpleado(id);

                return PartialView();
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _UploadCsvEmpleados()
        {
            return base.PartialView();
        }



         

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieData = CookieManager.readUserCookie(this.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string IdProyecto = this.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso;
            if (cookieData.SysAdmin)
                permisosAcceso = new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                };
            else
                permisosAcceso = UserCache.GetUser(cookieData.IdEmpleado).Permisos.Where<PermisosAcceso>((Func<PermisosAcceso, bool>)(x => x.IdModuloSistema == "ADMIN-EMPLEADOS" && x.IdProyecto == IdProyecto)).First<PermisosAcceso>();
            return permisosAcceso;
        }





        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R')]
        public async Task<ActionResult> Index(bool todos = false)
        {
            ModeloEmpleados helper = new ModeloEmpleados();
            var pr = CookieManager.readProyectoCookie(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);


            helper.ObtieneEmpleados(todos, pr.IdProyecto );

            if (todos)
            {
                ViewData["chbTodos"] = "checked";
            }
            else
            {
                ViewData["chbTodos"] = "";
            }

            ViewBag.PageSize = ConfigurationManager.AppSettings["base-page-size"];
            return View(helper.ListaEmpleados);
        }





        #region MassUPload

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R')]
        [HttpGet]
        public async Task<ActionResult> GetMassUploadCSV()
        {
            string f = Path.Combine(Server.MapPath("~"), "Content\\Templates\\empleados.xlsx");
            byte[] fileBytes = System.IO.File.ReadAllBytes(f);
            string fileName = "employees.xlsx";
            await Task.Delay(5);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'W', IsAjax = true)]
        [HttpPost]
        public async Task<ActionResult> MassUpload()
        {
          

            if (Request.Files.Count > 0)
            {

                try
                {
                    string tmpfile = System.Guid.NewGuid().ToString().Replace("-", "") + ".xlsx";
                    if (!Directory.Exists(Server.MapPath("~/Temp"))) Directory.CreateDirectory(Server.MapPath("~/Temp"));

                    string path = Path.Combine(Server.MapPath("~/Temp"), tmpfile);

                    Request.Files[0].SaveAs(path);
                    List<Empleado> lista = new List<Empleado>();

                    using (var stream = System.IO.File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            bool primera = true;
                            do
                            {
                                while (reader.Read())
                                {


                                    if (primera)
                                    {
                                        primera = !primera;
                                    }
                                    else
                                    {
                                        Empleado emp = new Empleado();
                                        emp.IdEmpleado = System.Guid.NewGuid().ToString();
                                        emp.IdUnico = reader.GetValue(0) == null ? "" : reader.GetValue(0).ToString();
                                        emp.Nombre = reader.GetValue(1) == null ? "" : reader.GetValue(1).ToString();
                                        emp.Apellidos = reader.GetValue(2) == null ? "" : reader.GetValue(2).ToString();
                                        emp.Genero = ((reader.GetValue(3) == null ? "" : reader.GetValue(3).ToString()).ToUpper() == "M") ? (short)0 : (short)1;

                                        List<string> partes = (reader.GetValue(4) == null ? "" : reader.GetValue(4).ToString()).Split(' ')[0].Split('/').ToList();

                                        if (partes.Count == 3)
                                        {

                                            try
                                            {
                                                emp.FechaNamiento = new DateTime(int.Parse(partes[2]), int.Parse(partes[1]), int.Parse(partes[0]));
                                            }
                                            catch (Exception ex)
                                            {
                                            }
                                        }
                                        else {
                                            emp.FechaNamiento = new DateTime(2000, 1, 1);
                                        }

                                        emp.Contrasena = reader.GetValue(5) == null ? "" : reader.GetValue(5).ToString();
                                        emp.Email = reader.GetValue(6) == null ? "" : reader.GetValue(6).ToString();

                                        emp.Email = emp.Email == "" ? "-" : emp.Email;

                                        if (emp.IdUnico != "") {
                                            lista.Add(emp);
                                        }
                                        
                                    }


                                }
                            } while (reader.NextResult());


                        }
                    }

                    try
                    {
                        System.IO.File.Delete(path);
                    }
                    catch (Exception ex)
                    {
 
                    }

                    List<Empleado> Aceptados = new List<Empleado>();
                    List<Empleado> Existentes = new List<Empleado>();
                    List<Empleado> ConErrorDatos = new List<Empleado>();
                    int SinId = 0;

                    if (lista.Count > 0)
                    {
                        foreach (Empleado empleado in lista)
                        {

                            if (empleado.IdUnico != "")
                            {
                                Empleado e = await db.Empleado.Where(x => x.IdUnico == empleado.IdUnico).SingleOrDefaultAsync();

                                if (e == null)
                                {

                                    if (empleado.Contrasena == "")
                                    {

                                        ConErrorDatos.Add(empleado);
                                    }
                                    else
                                    {

                                        empleado.IdEmpleado = System.Guid.NewGuid().ToString();
                                        empleado.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(empleado.Contrasena);
                                        empleado.Estado = (short)EstadoUsuario.activo;
                                        empleado.DeSistema = false;
                                        db.Empleado.Add(empleado);
                                        await db.SaveChangesAsync();
                                        Aceptados.Add(empleado);


                                    }
                                }
                                else
                                {
                                    Existentes.Add(empleado);
                                }
                            }
                            else {
                                SinId++;
                            }
                            

                        }
                        ViewBag.Aceptados = Aceptados;
                        ViewBag.Existentes = Existentes;
                        ViewBag.ConErrorDatos = ConErrorDatos;
                        ViewBag.SinId = SinId;
                            
                        return PartialView("_MassUploadResume");
                    }
                    else
                    {

                        return Content($"<span>Empleados inexistentes en el archivo enviado o formato incorrecto</span>");

                    }


                }
                catch (Exception ex)
                {
                    return Content($"<span>Error al crear el temporal {ex.Message}</span>");
                }

            } 
            else
            {
                return Content("<span>El archivo no es válido</span>");
            }
            

        }


        #endregion



        // GET: proyectos/Empleados/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = await db.Empleado.FindAsync(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            return View();
        }

        // GET: proyectos/Empleados/Create
        public ActionResult Create(string id = "")
        {

            Empleado empleado = new Empleado();
            empleado.IdEmpleado = Guid.NewGuid().ToString();
            List<Rol> roles = (from o in db.Rol orderby o.Nombre select o).ToList();


            ViewBag.IdRol = roles;
            ViewBag.logo = "";

            return View(empleado);
        }

        // POST: proyectos/Empleados/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdEmpleado,IdUnico,Nombre,Apellidos,Genero,FechaNamiento,Contrasena, Email, Foto, Nss, Curp, Compania, TipoMovimiento, FechaMovimiento, Sdi, Puesto, NoCreditoInfonavit, TipoDescuentoInfonavit, ValorDescuentoInfonavit, Edad, LugarNacimiento, EstadoCivil, Calle, Numero, Colonia, CP, Municipio, EstadoDireccion, LugarTrabajo, ProyectoCliente, Solicitante")] Empleado empleado, string ConfContrasena)
        {
                if (ModelState.IsValid)
                {
                    if (ConfContrasena == empleado.Contrasena)
                    {

                    if (!string.IsNullOrEmpty(empleado.Foto))
                    {
                        try
                        {

                            var pr = CookieManager.readProyectoCookie(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                            Empleado e = await db.Empleado.Where(x => x.IdUnico == empleado.IdUnico).SingleOrDefaultAsync();

                            if (e == null)
                            {
                                empleado.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(empleado.Contrasena);
                                empleado.Estado = (short)EstadoUsuario.activo;
                                empleado.DeSistema = false;
                                db.Empleado.Add(empleado);
                                await db.SaveChangesAsync();

                                

                                createBarcode(empleado);
                                ViewBag.logo = empleado.Foto;
                                return RedirectToAction("Index");

                            }
                            else {
                                ModelState.AddModelError("IdUnico", "El identificador único ya existe registrado");
                            }


                        }
                        catch (DbEntityValidationException dbEx)
                        {
                            foreach (var validationErrors in dbEx.EntityValidationErrors)
                            {
                                foreach (var validationError in validationErrors.ValidationErrors)
                                {

                                    ModelState.AddModelError(validationError.PropertyName, validationError.ErrorMessage);

                                }
                            }
                            
                        }
                      
                    }
                    else
                    {
                        ModelState.AddModelError("Foto", "Seleccione una foto para el empleado");
                    }
              
                    }
                    else
                    {
                        ModelState.AddModelError("Contrasena", "La contraseña y su confirmación no coinciden");
                    }
                }
         


            List<Rol> roles = (from o in db.Rol orderby o.Nombre select o).ToList();
            ViewBag.IdRol = roles;
            ViewBag.logo = empleado.Foto;
            return View(empleado);
        }

        private void createBarcode(Empleado empleado)
        {

            string filename = Server.MapPath("~/barcodes/empleados") + "\\" + empleado.IdEmpleado + ".png";
            if (System.IO.File.Exists(filename))
            {
                System.IO.File.Delete(filename);
            }

            barcodecs objbar = new barcodecs();
            string titulo = "";
            if (empleado.Nombre.Split(' ').ToList().Count > 1)
            {
                titulo = empleado.Nombre.Split(' ')[0];
            }
            else
            {
                titulo = empleado.Nombre;
            }

            if (empleado.Apellidos.Split(' ').ToList().Count > 1)
            {
                titulo += " " + empleado.Apellidos.Split(' ')[0];
            }
            else
            {
                titulo += " " + empleado.Apellidos;
            }

            byte[] bitmapBarcode = objbar.getBarcodeImage("*" + empleado.IdUnico + "*", titulo, true, filename);

        }


        public string[] ValidaEmpleado(Empleado data) {
            string[] resultado= new string[2];
            


            return resultado;
        }
        // GET: proyectos/Empleados/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = await db.Empleado.FindAsync(id);
            List<Rol> roles = (from o in db.Rol orderby o.Nombre select o).ToList();
            List<string> empRoles = (from o in db.RolEmpleado where o.IdEmpleado == id select o.IdRol).ToList();
            if (empleado == null)
            {
                return HttpNotFound();
            }
            ViewBag.empRoles = empRoles;
            ViewBag.IdRol = roles;

            string foto = !string.IsNullOrEmpty(empleado.Foto) ? empleado.Foto : "";

            ViewBag.logo = foto;

            return View(empleado);
        }


        public async Task<ActionResult> Barcode(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = await db.Empleado.FindAsync(id);

            barcodecs objbar = new barcodecs();

            createBarcode(empleado);


            ViewBag.bcurl = "~/barcodes/empleados/" + id + ".png";
            ViewBag.empleado = empleado;
            return View(empleado);
        }

        // POST: proyectos/Empleados/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "IdEmpleado,IdUnico,Nombre,Apellidos,Genero,FechaNamiento,Contrasena, Email, Foto, Nss, Curp, Compania, TipoMovimiento, FechaMovimiento, Sdi, Puesto, NoCreditoInfonavit, TipoDescuentoInfonavit, ValorDescuentoInfonavit, Edad, LugarNacimiento, EstadoCivil, Calle, Numero, Colonia, CP, Municipio, EstadoDireccion, LugarTrabajo, ProyectoCliente, Solicitante,Estado ")] Empleado empleado)
        {
            if (ModelState.IsValid)
            {

                Empleado e = await db.Empleado.Where(x => x.IdUnico == empleado.IdUnico && x.IdEmpleado != empleado.IdEmpleado).SingleOrDefaultAsync();
                if (e == null)
                {
                    db.Entry(empleado).State = EntityState.Modified;

                    createBarcode(empleado);

                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (DbEntityValidationException dbEx)
                    {
                        foreach (var validationErrors in dbEx.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                                ControlUtil.log.FileLog.Log("Prop: " + validationError.PropertyName + "    " + validationError.ErrorMessage);
                            }
                        }
                        //throw;
                    }

                    ViewBag.logo = empleado.Foto;
                    return RedirectToAction("Index");
                }
                else {
                    ModelState.AddModelError("IdUnico", "El identificador único ya existe registrado");
                }

              
            }
            ViewBag.logo = empleado.Foto;
            return View(empleado);
        }

        // GET: proyectos/Empleados/Delete/5
        public async Task<ActionResult> Recover(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = await db.Empleado.FindAsync(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            return View(empleado);
        }
        // POST: proyectos/Empleados/Delete/5
        [HttpPost, ActionName("Recover")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RecoverConfirmed(string id)
        {
            Empleado empleado = await db.Empleado.FindAsync(id);
           
            empleado.Estado = (short)EstadoUsuario.activo;
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }





        // GET: proyectos/Empleados/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Empleado empleado = await db.Empleado.FindAsync(id);
            if (empleado == null)
            {
                return HttpNotFound();
            }
            return View(empleado);
        }

        // POST: proyectos/Empleados/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            Empleado empleado = await db.Empleado.FindAsync(id);

            if (Request["permanente"] == "on")
            {
                db.Database.ExecuteSqlCommand($"delete from RolEmpleado where idempleado='{empleado.IdEmpleado}'", new SqlParameter("", ""));
                db.Database.ExecuteSqlCommand($"delete from HistorialProceso where idempleado='{empleado.IdEmpleado}'", new SqlParameter("", ""));
                db.Database.ExecuteSqlCommand($"delete from PermisoEtapa where idempleado='{empleado.IdEmpleado}'", new SqlParameter("", ""));
                db.Database.ExecuteSqlCommand($"delete from PermisoModulo where idempleado='{empleado.IdEmpleado}'", new SqlParameter("", ""));
                db.Database.ExecuteSqlCommand($"update caja set idempleado=null  where idempleado='{empleado.IdEmpleado}'", new SqlParameter("", ""));
                db.Empleado.Remove(empleado);
                await db.SaveChangesAsync();
            }
            else {
                empleado.Estado = (short)EstadoUsuario.inactivo;
                await db.SaveChangesAsync();
            }

          
         
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RestablecerContrasenasProyecto(string IdProyecto, string contrasena) {
            rd = new Random();
           List< Empleado> listaEmpleados = db.Database.SqlQuery<Empleado>("select *  from Empleado where idempleado in (select IdEmpleado  from rolempleado where idproyecto='" + IdProyecto + "')").ToList();
         
            foreach (Empleado emp in listaEmpleados) {
                
                emp.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(CreateRandomPassword(4));
                string sqls = "update Empleado set contrasena='" + emp.Contrasena + "' where IdEmpleado='" + emp.IdEmpleado + "'";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }
              
            return RedirectToAction("EmpleadosProyecto", "Empleados", new { Area = "proyectos", IdProyecto = IdProyecto });
        }


        private  string CreateRandomPassword(int passwordLength)
        {
            string allowedChars = "abcdefghijkmnopqrstuvwxyz0123456789";
            char[] chars = new char[passwordLength];
           

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImprimirContrasenasProyecto(string IdProyecto) {
            try
            {
                List<Empleado> listaEmpleados = db.Database.SqlQuery<Empleado>("select *  from Empleado where idempleado in (select IdEmpleado  from rolempleado where idproyecto='" + IdProyecto + "')").ToList();
                String pathFile = Path.Combine(Path.GetTempPath(), "Contrasenas.csv");
                if (System.IO.File.Exists(pathFile)) System.IO.File.Delete(pathFile);
                StreamWriter sw = System.IO.File.CreateText(pathFile);
                sw.WriteLine("\"Empleado\",\"Contrasena\"");

                foreach (Empleado emp in listaEmpleados)
                {
                    sw.WriteLine(string.Format("\"{0}\",\"{1}\",",
                            emp.Nombre + " " + emp.Apellidos,
                            ControlUtil.Secutity.RijndaelAlgorithm.Decrypt(emp.Contrasena)));
                }
                sw.Flush();
                sw.BaseStream.Seek(0, SeekOrigin.Begin);
                sw.Dispose();

                return Content("Contrasenas.csv");
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ContrasenasCSV " + ex.ToString());
                return Content("error");

            }
        }


        [HttpGet]
        public ActionResult DescargarContrasenasProyecto(String fileName)
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                String pathFile = Path.Combine(Path.GetTempPath(), fileName);
                if (System.IO.File.Exists(pathFile)) return File(pathFile, "text/csv", "Contrasenas.csv");
                return Content("NotDocument");
            }
            return Content("NotDocument");
        }
        public ActionResult HistorialEmpleado(string id)
        {

            Empleado e = db.Empleado.Find(id);
            List<HistorialCaja> historial = (from o in db.HistorialCaja where o.IdEmpleado == id orderby o.FechaInicio select o).ToList();
            ViewBag.empleado = e;
            return View(historial);

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


        public ViewResult CambiarContrasena(string IdEmpleado, string IdProyecto) {

            Empleado e = (from o in db.Empleado where o.IdEmpleado == IdEmpleado select o).First();
            CambioContrasena model = new CambioContrasena() {
                Contrasena = "", Confirmacion ="", IdEmpleado =IdEmpleado , IdProyecto = IdProyecto, NombreEmpleado = e.Nombre + " " + e.Apellidos
            };
            

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarContrasena(CambioContrasena modelo)
        {
            Empleado e = (from o in db.Empleado where o.IdEmpleado == modelo.IdEmpleado select o).First();
            string err = "";
         
            if (modelo.Contrasena != "")
            {
                if (modelo.Contrasena == modelo.Confirmacion)
                {
                    e.Contrasena = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(modelo.Contrasena);
                    db.SaveChanges();
                    return RedirectToAction("EmpleadosProyecto", "Empleados",  new { Area="proyectos", IdProyecto=modelo.IdProyecto  } );
                }
                else {
                    err = "La contraseña y su confirmación no coinciden";
                }

            }
            else {
                err = "No ha proporcionado una contraseña válida";
            }


            if (err != "") {
                modelo.NombreEmpleado = e.Nombre + " " + e.Apellidos;
                ModelState.AddModelError(string.Empty, err);
            }
            
            return View(modelo);
        }

        public async Task<ActionResult> EmpleadosProyecto(string IdProyecto, string filtro = "")
        {
            Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            ViewBag.SelectedTab = 1;
            ViewBag.SelectedProject = p;
            ViewBag.filtro = filtro;

            ModeloEmpleados helper = new ModeloEmpleados();
            List<Empleado> listaEmpleados;
            string conditions = "";
            if (!string.IsNullOrEmpty(filtro))
            {

                listaEmpleados = helper.BuscaEmpleado(filtro);
            }
            else
            {
                var pr = CookieManager.readProyectoCookie(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                listaEmpleados = helper.ObtieneEmpleados(false, pr.IdProyecto);
            }
        

            ViewData["listaEmpleados"] = listaEmpleados;
            ViewData["listaRoles"] = new SelectList(db.Rol.ToList().OrderBy(x => x.Nombre), "IdRol", "Nombre");
            ViewData["listaSitiosProyecto"] = new SelectList(db.SitioLaboral.Where(x => x.IdProyecto == p.IdProyecto).ToList().OrderBy(X => X.Nombre), "IdSitioLaboral", "Nombre");


            var listaRolEmpleado = db.RolEmpleado.Where(x => x.IdProyecto == IdProyecto).Include(l => l.Empleado).Include(l => l.Rol).Include(l => l.Proyecto).Include(l => l.SitioLaboral);


            return View(await listaRolEmpleado.OrderBy(x => x.SitioLaboral.Nombre).ToListAsync());
        }

        public async Task<ActionResult> AsignarHorario(int IdRolEmpleado, string IdProyecto) {
            RolEmpleado re;
            try
            {
                re = await db.RolEmpleado.FindAsync(IdRolEmpleado);
                TempData["hdnAsignarHorario"] = true;
                TempData["hdnIdEmpleado"] = re.IdEmpleado;
                TempData["hdnIdRol"] = re.IdRol;
                TempData["hdnIdSitioLaboral"] = re.IdSitioLaboral;

                ViewBag.hdnAsignarHorario = true;
                return RedirectToAction("EmpleadosProyecto", new { IdProyecto = re.IdProyecto });
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("AsignarHorario ERROR:  \n" + ex.ToString());
                ModelState.AddModelError("", "Ha ocurrido un error, intente de nuevo más tarde.");
                return RedirectToAction("EmpleadosProyecto", new { IdProyecto = IdProyecto });
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> agregarRolEmpleado(string IdEmpleado, string IdRol, string IdProyecto, string IdSitioLaboral, int IdHorarioLaboral, int IdTurnoHorarioLaboral, int IdRolEmpleado = 0, string addall="off")
        {
            try
            {
                if (ModelState.IsValid)
                {

                    List<Empleado> listaEmpleados = new List<Empleado>();
                    ModeloEmpleados helper = new ModeloEmpleados();
                    if (addall == "on")
                    {

                        var pr = CookieManager.readProyectoCookie(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                        listaEmpleados = helper.ObtieneEmpleados(false, pr.IdProyecto) ;
                    }
                    else {
                        if (!string.IsNullOrEmpty(IdEmpleado))
                        {
                            Empleado r = helper.BuscaEmpleadoId(IdEmpleado);
                            if (r != null)
                            {
                                listaEmpleados.Add(r);
                            }
                        }
                    }

                    


                    if ((listaEmpleados.Count>0) && !string.IsNullOrEmpty(IdRol)
                        && !string.IsNullOrEmpty(IdProyecto) && !string.IsNullOrEmpty(IdSitioLaboral))
                    {

                        foreach (Empleado emp in listaEmpleados) {
                            RolEmpleado rolE;

                            rolE = (from o in db.RolEmpleado where o.IdEmpleado == emp.IdEmpleado && o.IdProyecto == IdProyecto && o.IdSitioLaboral == IdSitioLaboral && o.IdRol == IdRol select o).FirstOrDefault();

                            if (rolE == null)
                            {
                                rolE = (from o in db.RolEmpleado where o.IdEmpleado == emp.IdEmpleado && o.IdProyecto == IdProyecto && o.IdSitioLaboral != IdSitioLaboral && o.IdRol == IdRol select o).FirstOrDefault();
                                if (rolE != null)
                                {
                                    Rol rol = await db.Rol.FindAsync(IdRol);
                                    if (rol != null && rol.EsSupervisor)
                                    {
                                        rolE = new RolEmpleado();

                                        rolE.IdEmpleado = emp.IdEmpleado;
                                        rolE.IdRol = IdRol;
                                        rolE.IdProyecto = IdProyecto;
                                        rolE.IdSitioLaboral = IdSitioLaboral;
                                        rolE.IdHorarioLaboral = IdHorarioLaboral;
                                        rolE.IdTurnoHorarioLaboral = IdTurnoHorarioLaboral;

                                        db.RolEmpleado.Add(rolE);

                                        //ModeloPermisos mp = new ModeloPermisos();
                                        //mp.establecerPermisosModuloRolEmpleado(IdRol, IdEmpleado);
                                        //mp.establecerPermisosEtapaRolEmpleado(IdRol, IdEmpleado);
                                    }
                                }
                                else
                                {
                                    rolE = new RolEmpleado();

                                    rolE.IdEmpleado = emp.IdEmpleado;
                                    rolE.IdRol = IdRol;
                                    rolE.IdProyecto = IdProyecto;
                                    rolE.IdSitioLaboral = IdSitioLaboral;
                                    rolE.IdHorarioLaboral = IdHorarioLaboral;
                                    rolE.IdTurnoHorarioLaboral = IdTurnoHorarioLaboral;

                                    db.RolEmpleado.Add(rolE);

                                    ModeloPermisos mp = new ModeloPermisos();
                                    mp.establecerPermisosModuloRolEmpleado(IdRol, emp.IdEmpleado);
                                    mp.establecerPermisosEtapaRolEmpleado(IdRol, emp.IdEmpleado);
                                }

                            }
                            else
                            {
                                rolE.IdHorarioLaboral = IdHorarioLaboral;
                                rolE.IdTurnoHorarioLaboral = IdTurnoHorarioLaboral;
                                
                            }

                            
                        } //for each

                        await db.SaveChangesAsync();

                    }
                    else
                    {
                        if (listaEmpleados.Count==0)
                        {
                            ModelState.AddModelError("IdEmpleado", "Seleccione al menos un empleado");
                        }

                        if (string.IsNullOrEmpty(IdRol))
                        {
                            ModelState.AddModelError("IdRol", "Seleccione un rol");
                        }

                        if (string.IsNullOrEmpty(IdSitioLaboral))
                        {
                            ModelState.AddModelError("IdSitioLaboral", "Seleccione un sitio laboral");
                        }

                        if (string.IsNullOrEmpty(IdProyecto))
                        {
                            ModelState.AddModelError("IdProyecto", "Seleccione un proyecto");
                        }

                        if (!(IdHorarioLaboral > 0))
                        {
                            ModelState.AddModelError("IdHorarioLaboral", "Seleccione un Horario");
                        }

                        if (!(IdHorarioLaboral > 0))
                        {
                            ModelState.AddModelError("IdTurnoHorarioLaboral", "Seleccione un turno");
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Ha ocurrido un error");
                }

                return RedirectToAction("EmpleadosProyecto", new { IdProyecto = IdProyecto });
            }
            catch (Exception ex)
            {
                //throw;
                ControlUtil.log.FileLog.Log("Error agregarRolEmpleado():" + ex.ToString());
                return RedirectToAction("EmpleadosProyecto", new { IdProyecto = IdProyecto });
            }


        }

            

        [HttpGet]
        public async Task<JsonResult> getSitios(string IdProyecto) {
            List<SitioLaboral> sitios = new List<SitioLaboral>();
            sitios = await db.SitioLaboral.Where(x => x.IdProyecto == IdProyecto).ToListAsync();
            List<JSONObject> resultados = new List<JSONObject>();

            foreach (SitioLaboral sitio in sitios)
            {
                resultados.Add(new JSONObject(sitio.IdSitioLaboral, sitio.Nombre, 0));
            }
            return Json(resultados, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public async Task<JsonResult> getHorarios(string IdProyecto, string IdSitioLaboral)
        {
            List<HorarioLaboral> listHorarios = new List<HorarioLaboral>();
            List<TurnoHorarioLaboral> listTurnos = new List<TurnoHorarioLaboral>();

            listHorarios = await db.HorarioLaboral.Where(x => x.IdProyecto == IdProyecto && x.IdSitioLaboral == IdSitioLaboral).ToListAsync();
            HorarioLaboral horario = listHorarios.FirstOrDefault();
            if (horario != null)
                listTurnos = await db.TurnoHorarioLaboral.Where(x => x.IdHorarioLaboral == horario.IdHorarioLaboral).ToListAsync();

            List<JSONObject> resultados = new List<JSONObject>();

            foreach (HorarioLaboral h in listHorarios)
            {
                resultados.Add(new JSONObject(h.IdHorarioLaboral.ToString(), h.Nombre, 1));
            }
            foreach (TurnoHorarioLaboral t in listTurnos)
            {
                resultados.Add(new JSONObject(t.IdTurnoHorarioLaboral.ToString(), t.Nombre, 2));
            }

            return Json(resultados, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> getTurnosHorario(int IdHorarioLaboral)
        {
            List<JSONObject> resultados = new List<JSONObject>();
            List<TurnoHorarioLaboral> turnos = await db.TurnoHorarioLaboral.Where(x => x.IdHorarioLaboral == IdHorarioLaboral).ToListAsync(); ;
            foreach (TurnoHorarioLaboral t in turnos)
            {
                resultados.Add(new JSONObject(t.IdTurnoHorarioLaboral.ToString(), t.Nombre, 2));
            }
            return Json(resultados, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> DeleteRolEmpleado(int? IdRolEmpleado)
        {
            if (IdRolEmpleado == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RolEmpleado rolEmpleado = await db.RolEmpleado.FindAsync(IdRolEmpleado);

            if (rolEmpleado == null)
            {
                return HttpNotFound();
            }
            return View(rolEmpleado);
        }

        // POST: Operacion/Lotes/Delete/5
        [HttpPost, ActionName("DeleteRolEmpleado")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmedRolEmpleado(int IdRolEmpleado)
        {
            RolEmpleado rolEmpleado = await db.RolEmpleado.FindAsync(IdRolEmpleado);
            //ModeloPermisos mp = new ModeloPermisos();
            //mp.removerPermisosEtapaEmpleado(rolEmpleado.IdRol, rolEmpleado.IdEmpleado);
            //mp.removerPermisosModuloEmpleado(rolEmpleado.IdRol, rolEmpleado.IdEmpleado);
            string IdProyecto = rolEmpleado.IdProyecto;

            db.RolEmpleado.Remove(rolEmpleado);
            await db.SaveChangesAsync();
            return RedirectToAction("EmpleadosProyecto", new { IdProyecto = IdProyecto });
        }

        #region CRUD empleados

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddEmpleado(Empleado e, string ConfContrasena)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                string estado = Request["Estado"];
                e.Estado = (estado == "true" ) ? Int16.Parse("1") : Int16.Parse("0");

                return Json(me.AddEmpleado(e, ConfContrasena));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmpleado(Empleado e, string id,bool opcionales)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                string estado = Request["e[Estado]"];
                e.Estado = (estado == "true") ? Int16.Parse("1") : Int16.Parse("0");

                return Json(me.UpdateEmpleado(e, id,opcionales));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteEmps(string[] ids)
        {
            try
            {
                ModeloEmpleados m = new ModeloEmpleados();
                return Json(m.DeleteEmps(ids));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetEmpleadoById(string id)
        {
            try
            {
                ModeloEmpleados m = new ModeloEmpleados();
                return Json(m.GetEmpleadoById(id));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string Buscar, string[] Columnas,
            int page, int pagesize, string SortColumn = "", string SortDirection = "") {
            try
            {
                StringDictionary Params = new StringDictionary();
                foreach (string key in Request.Form)
                {
                    if (key.StartsWith("Params["))
                    {
                        Params.Add(key.Replace("Params[", "").Replace("]", ""), Request.Form[key]);
                    };
                }

                ModeloEmpleados me = new ModeloEmpleados();

                PaginaResultados<EmpleadoTableRow> lista = me.GetPaginaResultados(Buscar, Params, page, pagesize, SortColumn, SortDirection);

                lista.Columnas = Columnas.ToList();
                lista.PaginaActual = page;
                return PartialView("_EmployeeViewer", lista);

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }


        #region foto empleado

  

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePicEmpleado(string id, string pic)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                return Json(me.SavePictureEmpleado(id, pic));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }


        }

        #endregion

        #region Cambiar contraseña

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePasswordEmpleado(string id, string newPass, string confPass)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                return Json(me.ChangePassword(id, newPass, confPass));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }

        }

        #endregion

        #region barcode

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetBarCodeEmpleado(string id)
        {
            try
            {
                ModeloEmpleados me = new ModeloEmpleados();
                Empleado e = me.GetEmpleadoById(id);

                barcodecs objbar = new barcodecs();
                createBarcode(e);

                ViewBag.bcurl = "~/barcodes/empleados/" + id + ".png";
                
                return PartialView("_BarCode");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        #endregion

        #region csv empleados
    

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcesaCsvEmpleados(FileStream inputCsv)
        {
            try
            {
                ModeloEmpleados m = new ModeloEmpleados();

                ControlUtil.log.FileLog.Log(""+inputCsv.Length);
                return Content("errores");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }



        #endregion

        #endregion

        [Autorizador(Id = "ADMIN-EMPLEADOS", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReactivarEmpleados(string[] Ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                ModeloEmpleados modeloEmpleado = new ModeloEmpleados();
                httpStatusCodeResult = base.Json(modeloEmpleado.ReactivarEmpleados(Ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }


    }

    public class JSONObject
    {
        public string IdObjeto { get; set; }
        public string Nombre { get; set; }

        /// <summary>
        /// 1 Horario
        /// 2 Turno
        /// </summary>
        public short Tipo { get; set; }

        public JSONObject() { }

        /// <summary>
        ///  Tipo: 1 Horario, 2 Turno
        /// </summary>
        public JSONObject(string id, string nombre, short tipo)
        {
            this.IdObjeto = id;
            this.Nombre = nombre;
            this.Tipo = tipo;
        }


    }
}