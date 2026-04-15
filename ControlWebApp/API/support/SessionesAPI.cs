using ControlUtil.log;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.API.support
{
    public static class SesionesAPI
    {

        private static List<SesionPermanente> sessiones;
        private static Object thisLock = new Object();
        public static SesionPermanente AddSession(SesionPermanente session)
        {
                  SesionPermanente sp = null;
                lock (thisLock)
                {
                    if (sessiones == null)
                    {
                        sessiones = new List<SesionPermanente>();
                    }

                    sp = ExisteSesionCache(session);

                    if (sp == null)
                    {
                        sp = ExisteSesionDb(session);
                        if (sp == null)
                        {
                            //No existe la sesion registrada
                            session.Token = System.Guid.NewGuid().ToString();
                            session.Fecha = DateTime.Now;
                            sessiones.Add(session);

                            AddSesionDb(session);
                            sp = sessiones.Where(x => x.Token == session.Token).First();

                        }
                        else
                        {
                            sessiones.Add(sp);
                        }
                    }
                }

                List<SesionPermanente> eliminar = sessiones.Where(x => x.Keep == false && x.Fecha.AddDays(1).Ticks < DateTime.Now.Ticks).ToList();
                foreach (SesionPermanente s in eliminar)
                {
                    sessiones.Remove(s);
                }
                EliminaSesioesnDb();

                return sp;
       

        }


        private static SesionPermanente ExisteSesionCache(SesionPermanente session)
        {
            SesionPermanente s = sessiones.Where(x => x.Keep == true && x.UserId == session.UserId && x.DispositivoId == session.DispositivoId).Take(1).SingleOrDefault();
            return s;
        }


        private static SesionPermanente ExisteSesionToken(string token)
        {
            SesionPermanente s = sessiones.Where(x => x.Token== token).Take(1).SingleOrDefault();
            return s;
        }


        private static SesionPermanente ExisteSesionDb(SesionPermanente session) {
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            SesionPermanente s = db.SesionesPermanentes.Where(x => x.Keep == true && x.UserId == session.UserId && x.DispositivoId == session.DispositivoId).Take(1).SingleOrDefault();
            db.Dispose();

            return s;
        }

        private static void AddSesionDb(SesionPermanente session)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            db.SesionesPermanentes.Add(session);
            db.SaveChanges();
            db.Dispose();

        }


        private static void EliminaSesioesnDb( )
        {
            DateTime limit = DateTime.Now.AddDays(-1);
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<SesionPermanente> eliminar = db.SesionesPermanentes.Where(x => x.Keep == false && x.Fecha < limit ).ToList();
            db.SesionesPermanentes.RemoveRange(eliminar);
            db.SaveChanges();
            db.Dispose();
        }


        public static SesionPermanente ValidaToken(string devid, string token) {

            try
            {
                SesionPermanente sp=null;
                if (sessiones == null)
                {
                    sessiones = new List<SesionPermanente>();
                }


                sp = sessiones.Where(x => x.Token == token && x.DispositivoId == devid).Take(1).SingleOrDefault();
                if (sp == null)
                {
                    ARGUZCTLEntities db = new ARGUZCTLEntities();
                    sp = db.SesionesPermanentes.Where(x => x.Token == token && x.DispositivoId == devid).Take(1).SingleOrDefault();
                    if (sp != null)
                    {
                        bool addsession = true;
                        if ((!sp.Keep) && (sp.Fecha.AddDays(1).Ticks < DateTime.Now.Ticks))
                        {
                                db.SesionesPermanentes.Remove(sp);
                                db.SaveChanges();
                                sp = null;
                                addsession = false;
                        }

                        if (addsession) {
                            lock (thisLock)
                            {
                                sessiones.Add(sp);
                            }
                        }

                    }
                    db.Dispose();
                }


                return sp;


            }
            catch (Exception ex)
            {
                FileLog.Log($"{ex.ToString()}");
                return null;
            }

            
        }


        public static SesionPermanente GetSessionById(string Token)
        {
            if (sessiones == null)
            {
                sessiones = new List<SesionPermanente>();
            }

            SesionPermanente sp = null;
            if (sessiones == null)
            {
                sessiones = new List<SesionPermanente>();
            }
            sp = sessiones.Where(x => x.Token == Token).SingleOrDefault();
            if (sp == null)
            {
                sp = ExisteSesionToken(Token);
                if (sp != null)
                {
                    lock (thisLock)
                    {
                        sessiones.Add(sp);
                    }
                }
            }
            return sp;

        }

    }
}