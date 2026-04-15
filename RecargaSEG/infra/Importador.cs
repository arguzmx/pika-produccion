using LaserficheIO;
using LaserficheIO.core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecargaSEG.infra
{
    public class Importador: Monitoreable
    {

        private List<string> NombresArchivo = "Acta de Nacimiento|Solicitud de Empleo|Curriculum|Cartas de Recomendacion|Cartilla Militar|Certificado Medico|Carta de Antecedentes|Alta del SAT (R.F.C.)|C.U.R.P.|Comprobante de Domicilio|Identificacion Personal|Reporte de Evaluacion|Constacia de Estudios|Certificado de Estudios|Carta de Pasante|Titulo|Cedula Profesional|Copia Contrato Bancario|Constancia de no antecedentes de responsabilidad laboral y administrativa|Vida Laboral Federal|Vida Laboral Estatal".Split('|').ToList();
        private List<string> NombresFolder = "001 Acta de Nacimiento|002 Solicitud de Empleo|003 Curriculum|004 Cartas de Recomendación|005 Cartilla Militar|006 Certificado Medico|007 Carta de Antecedentes|008 Alta del SAT (R.F.C.)|009 C.U.R.P.|010 Comprobante de Domicilio|011 Identificación Personal|012 Reporte de Evaluación|013 Constacia de Estudios|014 Certificado de Estudios|015 Carta de Pasante|016 Titulo|017 Cédula Profesional|018 Copia Contrato Bancario|019 Constancia de no antecedentes de responsabilidad laboral y administrativa|020 Vida Laboral Federal|021 Vida Laboral Estatal".Split('|').ToList () ;
        private TControl TControl;
        private LaserOpsV100 lfclient;
        private LFConnectionData LFConn;
        private List<string> Paths;
        private string BaseLFPath = @"CARMAG\RH";
        private string PlantillaFolderBase = "Recursos Humanos";
        private string PlantillaDocumento = "Tipo de Documento";
        private string VolumenLF = "RHARGUZ2018";
        
        public Importador(TControl TControl, LFConnectionData LFConn, List<string> Paths) {
            this.TControl = TControl;
            lfclient = new LaserOpsV100();
            this.LFConn = LFConn;
            this.Paths = Paths;
            
        }

        public void TestLF() {
            EventoProcesamiento ev;
            ev = lfclient.Login(LFConn);
            if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
            {
                Log($"Login Válido");
                lfclient.Logout();
            }
            else {
                Log($"Login NO Válido");
            }

        }

        private bool ErrorImportacion;
        public void Start() {
            Log($"Procesando >> {this.TControl.Data.Caja} {this.TControl.Data.Indice} {this.TControl.Data.RFC}");
            List<string> Rutas = FindPath();
            string errorDesc = "";
            ErrorImportacion = false;

            if (Rutas.Count == 1)
            {
                Log($"Encontrados en {Rutas[0]}");
                
               
                List<string> Directorios = Directory.GetDirectories(Rutas[0]).ToList();

                EventoProcesamiento ev;
                ev = lfclient.Login(LFConn);
                if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                {
                    //Crea folder del RFC
                    List<LFMetadateField> metadatos = GetMetadatosFolder();
                    string RFCDir = this.BaseLFPath + "\\" + this.TControl.Data.RFC.ToUpper().Substring(0,1 ) + "\\" + this.TControl.Data.RFC;
                    ev = lfclient.CreateFolder(RFCDir, PlantillaFolderBase, metadatos);
                    if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                    {
                        foreach (string d in Directorios)
                        {

                            DirectoryInfo di = new DirectoryInfo(d);
                            int indice;
                            if (int.TryParse(di.Name, out indice))
                            {
                                if (indice <= this.NombresFolder.Count)
                                {
                                    string FolderName = RFCDir + "\\" + this.NombresFolder[indice - 1];
                                    Log($"Creando directorio {FolderName} ");
                                    ev = lfclient.CreateFolder(FolderName, "", null);
                                    if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                                    {
                                        metadatos = GetMetadatosDocumento(this.NombresArchivo[indice - 1]);
                                        List<string> archivos = new List<string>();
                                        int idx = 0;

                                        foreach (string s in Directory.GetFiles(d, "*.jpg").ToList()) {
                                            FileInfo fi = new FileInfo(s);
                                            if (idx == 0)
                                            {
                                                if (fi.Length > 215040)
                                                {
                                                    archivos.Add(s);
                                                }
                                            }
                                            else {
                                                archivos.Add(s);
                                            }
                                            idx++;
                                        }

                                        if (archivos.Count > 0)
                                        {
                                            Log($"Creando archivo 001 en {FolderName} ");

                                            ev = lfclient.CreateDoc("001", FolderName, VolumenLF, this.PlantillaDocumento, archivos, metadatos);
                                            if (ev.Resultado == ResultadoEjecucion.finalizado_ok)
                                            {
                                                
                                            }
                                            else
                                            {
                                                errorDesc = $"Error al crear documento {FolderName}\0001";
                                                Log(errorDesc, TipoInfo.error);
                                                GeneraEstadoImportacion(EstadoImportacion.error_repositorio, errorDesc);
                                                break;
                                            }
                                        }


                                        else {
                                            Log($"No hay archivos disponibles para {FolderName} ");
                                        }
                                       

                                    }
                                    else
                                    {
                                        errorDesc = $"Error al crear folder {FolderName}";
                                        Log(errorDesc, TipoInfo.error);
                                        ErrorImportacion = true;
                                        GeneraEstadoImportacion(EstadoImportacion.error_repositorio, errorDesc);
                                        break;
                                    }
                                }
                                else {
                                    errorDesc = $"No existe nombre de diectorio para indice {indice}";
                                    Log(errorDesc, TipoInfo.error);
                                    ErrorImportacion = true;
                                    GeneraEstadoImportacion(EstadoImportacion.datos_incorector, errorDesc);
                                }

                            }
                            else {
                                errorDesc = $"Error nombrado de folder {di.Name } no es numérico";
                                Log(errorDesc, TipoInfo.error);
                                ErrorImportacion = true;
                                GeneraEstadoImportacion(EstadoImportacion.datos_incorector, errorDesc);
                                break;

                            }
                           
                        }

                    }
                    else {
                        errorDesc = $"Error al crear folder {RFCDir}";
                        Log(errorDesc, TipoInfo.error);
                        ErrorImportacion = true;
                        GeneraEstadoImportacion(EstadoImportacion.error_repositorio, errorDesc);
                    }

                    errorDesc = $"Error de imporatcion {ErrorImportacion}";
                    Log(errorDesc, TipoInfo.exito);

                    if (!ErrorImportacion)
                    {
                        errorDesc = $"Importación finalizada {RFCDir}";
                        Log(errorDesc, TipoInfo.exito);
                        GeneraEstadoImportacion(EstadoImportacion.importado, errorDesc);
                    }


                    ev = lfclient.Logout();
                    if (ev.Resultado != ResultadoEjecucion.finalizado_ok) {
                        errorDesc = $"Error logout {ev.Mensaje}";
                        Log(errorDesc, TipoInfo.exito);


                    }


                }
                else
                {
                    errorDesc = $"Error al acceder al repositorio {ev.Mensaje}";
                    Log(errorDesc);
                    GeneraEstadoImportacion(EstadoImportacion.acceso_repo, errorDesc);
                }


            }
            else {
                if (Rutas.Count == 0)
                {
                    errorDesc = $"Sin rutas para {this.TControl.Data.Caja} {this.TControl.Data.Indice} {this.TControl.Data.RFC}";
                    Log(errorDesc);
                    ErrorImportacion = true;
                    GeneraEstadoImportacion(EstadoImportacion.error_sin_ruta, errorDesc);
                }
                else {

                    errorDesc = $"Múltiples rutas para {this.TControl.Data.Caja} {this.TControl.Data.Indice} {this.TControl.Data.RFC}";
                    foreach (string s in Rutas)
                    {
                        errorDesc += ($"\r\n>> {s}");
                    }
                    Log(errorDesc);
                    ErrorImportacion = true;
                    GeneraEstadoImportacion(EstadoImportacion.error_multiples_rutas, errorDesc);
                }
            }
        }

        private void GeneraEstadoImportacion(EstadoImportacion estado, string desc) {
            
            RaiseEventCambioEstado(new EventCambioEstado()
            {
                Data = this.TControl.Data,
                Estado = estado,
                Fecha = DateTime.Now,
                Descripcion = desc 
            });
        }

        private List<LFMetadateField> GetMetadatosDocumento(string Documento)
        {
            List<LFMetadateField> metadatos = new List<LFMetadateField>();
            metadatos.Add(new LFMetadateField() { Index = 1, PropName = "R.F.C.", PropValue = TControl.Data.RFC.TrimEnd().TrimStart()  });
            metadatos.Add(new LFMetadateField() { Index = 2, PropName = "Tipo de Documento (2)", PropValue = Documento });
            return metadatos;
        }

        private List<LFMetadateField> GetMetadatosFolder() {
            List<LFMetadateField> metadatos = new List<LFMetadateField>();
            metadatos.Add(new LFMetadateField() { Index = 1, PropName = "R.F.C.", PropValue = TControl.Data.RFC.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 2, PropName = "ID Empleado", PropValue = TControl.Data.IdEmpleado.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 3, PropName = "C.U.R.P", PropValue = TControl.Data.Curp.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 4, PropName = "Nom", PropValue = TControl.Data.Nombre.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 5, PropName = "Apellido Paterno", PropValue = TControl.Data.APaterno.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 6, PropName = "Apellido Materno", PropValue = TControl.Data.AMaterno.TrimEnd().TrimStart() });
            metadatos.Add(new LFMetadateField() { Index = 7, PropName = "Unidad", PropValue = TControl.Data.Seccion.TrimEnd().TrimStart() });
            return metadatos;
        }

        private List<string> FindPath() {


            List<string> l = new List<string>();
            ////X:\cajas\191202\Lote 7
            //l.Add(@"C:\borrame\Seg\Lotes\DEMO\Lote 1");
            //return l;

            foreach (string p in Paths) {
                string ruta = Path.Combine(p, this.TControl.Data.Caja, "Lote " + this.TControl.Data.Indice.ToString());
                Log(ruta + "?");
                if (Directory.Exists(ruta)) {
                    l.Add(ruta);
                }
            }
            return l;
        }


        private void Log(string info, TipoInfo tipo = TipoInfo.none)
        {
            RaiseEventInfo(new infra.EventInfo() { Data = null, Fecha = DateTime.Now, Texto = info, Tipo = tipo, ThreadId = $"T{this.TControl.ThreadId}" });
        }

    }
}
