using DBModelSQL.DataModel;
using DBModelSQL.DataModel.AgenteRemoto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.webservices
{
    public class SessionAgente {

        public string Token { get; set; }

        public string IdUsuario { get; set; }

        public DateTime  Fecha { get; set; }

    }


    public static class SesionesAgente
    {
        private static List<AgenteRemoto> agentes;

        private static List<SessionAgente> sessiones;

        private static object thisLock;

        static SesionesAgente()
        {
            SesionesAgente.thisLock = new object();
        }

        public static void AddSession(string IdUsuario, string Tokem)
        {
            lock (SesionesAgente.thisLock)
            {
                if (SesionesAgente.sessiones == null)
                {
                    SesionesAgente.sessiones = new List<SessionAgente>();
                }
                SesionesAgente.sessiones.Add(new SessionAgente()
                {
                    Fecha = DateTime.Now,
                    IdUsuario = IdUsuario,
                    Token = Tokem
                });
            }
            List<SessionAgente> list = (
                from x in SesionesAgente.sessiones
                where x.Fecha.AddDays(1).Ticks < DateTime.Now.Ticks
                select x).ToList<SessionAgente>();
            foreach (SessionAgente sessionAgente in list)
            {
                SesionesAgente.sessiones.Remove(sessionAgente);
            }
        }

        public static SessionAgente GetSessionagenteRemoto(string id)
        {
            SessionAgente sessionAgente;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (SesionesAgente.agentes == null)
            {
                SesionesAgente.agentes = aRGUZCTLEntity.AgentesRemoto.ToList<AgenteRemoto>();
            }
            if ((
                from x in SesionesAgente.agentes
                where x.FingerPrint == id
                select x).SingleOrDefault<AgenteRemoto>() == null)
            {
                SesionesAgente.agentes = aRGUZCTLEntity.AgentesRemoto.ToList<AgenteRemoto>();
            }
            if ((
                from x in SesionesAgente.agentes
                where x.FingerPrint == id
                select x).SingleOrDefault<AgenteRemoto>() != null)
            {
                sessionAgente = new SessionAgente()
                {
                    Fecha = DateTime.Now,
                    IdUsuario = "-",
                    Token = id
                };
            }
            else
            {
                sessionAgente = null;
            }
            return sessionAgente;
        }

        public static SessionAgente GetSessionById(string Token)
        {
            if (SesionesAgente.sessiones == null)
            {
                SesionesAgente.sessiones = new List<SessionAgente>();
            }
            SessionAgente sessionAgente = (
                from x in SesionesAgente.sessiones
                where x.Token == Token
                select x).SingleOrDefault<SessionAgente>();
            return sessionAgente;
        }
    }
}