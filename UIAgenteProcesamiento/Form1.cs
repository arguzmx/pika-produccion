using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgenteProcesamiento.laserfiche;
using AgenteProcesamiento.foundation;
using System.IO;
using System.Configuration;
using iTextSharp.text.pdf;

namespace UIAgenteProcesamiento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LaserOpsV10 l = new LaserOpsV10();
            l.Login(new LFConnectionData() { Database = ConfigurationManager.AppSettings["LFDatabase"],
                Password = ConfigurationManager.AppSettings["LFPassword"],
                ServerName = ConfigurationManager.AppSettings["LFServerName"],
                User = ConfigurationManager.AppSettings["LFUser"]
            });


            List<LFMetadateField> metadatosFolder = new List<LFMetadateField>();
            metadatosFolder.Add(new LFMetadateField() { Index = 1, PropName = "R.F.C.", PropValue = "DIGO7101313f0" });
            metadatosFolder.Add(new LFMetadateField() { Index = 2, PropName = "ID Empleado", PropValue = "666" });
            metadatosFolder.Add(new LFMetadateField() { Index = 3, PropName = "C.U.R.P.", PropValue = "DIGO7101313f0777" });
            metadatosFolder.Add(new LFMetadateField() { Index = 4, PropName = "Nombre", PropValue = "Oswaldo" });
            metadatosFolder.Add(new LFMetadateField() { Index = 5, PropName = "Apellido Paterno", PropValue = "Diaz" });
            metadatosFolder.Add(new LFMetadateField() { Index = 6, PropName = "Apellido Materno", PropValue = "Guzmán" });
            metadatosFolder.Add(new LFMetadateField() { Index = 7, PropName = "Seccion", PropValue = "Ambas" });


            System.Diagnostics.Debug.Print(l.CreateFolder( ConfigurationManager.AppSettings["LFRutaImportacion"].TrimEnd('\\') + "\\"  +  txtFolder.Text, ConfigurationManager.AppSettings["LFFolderTemplate"], metadatosFolder).ToString() ) ;
            MessageBox.Show("YA");
            //System.Diagnostics.Debug.Print(l.DeleteFolder(@"Arguz\pika\001\00B").Resultado.ToString());

            //List<string> imagenes = new List<string>();
            //imagenes.Add(@"C:\borrame\jpgs\p1.jpg");
            //imagenes.Add(@"C:\borrame\jpgs\p2.jpg");
            //imagenes.Add(@"C:\borrame\jpgs\p3.jpg");
            //imagenes.Add(@"C:\borrame\jpgs\p4.jpg");

            //List<LFMetadateField> metadatos = new List<LFMetadateField>();
            //metadatos.Add(new LFMetadateField() { Index = 1, PropName = "De", PropValue = "Oswaldo" });
            //metadatos.Add(new LFMetadateField() { Index = 2, PropName = "Para", PropValue = "Raul" });
            //metadatos.Add(new LFMetadateField() { Index = 3, PropName = "CC", PropValue = "Miguel" });
            //metadatos.Add(new LFMetadateField() { Index = 4, PropName = "Asunto", PropValue = "demostracion" });
            //metadatos.Add(new LFMetadateField() { Index = 5, PropName = "Fecha", PropValue = "31/01/1971" });
            

            //System.Diagnostics.Debug.Print(l.CreateDoc("Demo", @"Arguz\pika\001\00B", "2016", "e-mail", imagenes, metadatos).ToString());

            l.Logout();


        }

        private void btnagente_Click(object sender, EventArgs e)
        {


            AgenteProcesamiento.agente ag = new AgenteProcesamiento.agente();
            ag.start(Application.StartupPath, "SEG");


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Procesando en " + Application.StartupPath;
        }

        private string PREPARACION_CAJA_P = "190227,190230,190232,190233,190234,190235,190236,190237,190238,190239,190240";
        private string DIGITALIZACION_CAJA = "190223,190228,190229,190231";
        private string DIGITALIZACION_CAJA_P = "190219,190226";
        private string ARMADO_CAJA = "190193,190194,190195,190196,190197,190198,190199,190201,190204,190205,190206,190210,190211,190212,190214,190215,190216,190217,190218,190220,190221,190222,190224,190225";
        private string ARMADO_CAJA_P = "190200,190203,190207,190213";

        private string CARGA_CAJA_LF = "190169,190170,190171,190172,190173,190174,190175,190176,190177,190178,190179,190180,190181,190182,190183,190184,190185,190186,190187,190188,190189,190190,190191,190192,190202,190208,190209";

        private string ACEPTADOS = "190001,190002,190003,190004,190005,190006,190007,190008,190009,190010,190011,190012,190013,190014,190015,190016,190017,190018,190019,190020,190021,190022,190023,190024,190025,190026,190027,190028,190029,190030,190031,190032,190033,190034,190035,190036,190037,190038,190039,190040,190041,190042,190043,190044,190045,190046,190047,190048,190049,190050,190051,190052,190053,190054,190055,190056,190057,190058,190059,190060,190061,190062,190063,190064,190065,190066,190067,190068,190069,190070,190071,190072,190073,190074,190075,190076,190077,190078,190079,190080,190081,190082,190083,190084,190085,190086,190087,190088,190089,190090,190091,190092,190093,190094,190095,190096,190097,190098,190099,190100,190101,190102,190103,190104,190105,190106,190107,190108,190109,190110,190111,190112,190113,190114,190115,190116,190117,190118,190119,190120,190121,190122,190123,190124,190125,190126,190127,190128,190129,190130,190131,190132,190133,190134,190135,190136,190137,190138,190139,190140,190141,190142,190143,190144,190145,190146,190147,190148,190149,190150,190151,190152,190153,190154,190155,190156,190157,190158,190159,190160,190161,190162,190163,190164,190165,190166,190167,190168";

        private void button2_Click(object sender, EventArgs e)
        {
            //Migrador.MigradorV1 m = new Migrador.MigradorV1();
            //List<string> lista;

            //m.truncar();

           
            //lista = PREPARACION_CAJA_P.Split(',').ToList();
            //m.setEstado(lista, "PREPARACION_CAJA", true );

            //lista = DIGITALIZACION_CAJA.Split(',').ToList();
            //m.setEstado(lista, "DIGITALIZACION_CAJA", false);

            //lista = DIGITALIZACION_CAJA_P.Split(',').ToList();
            //m.setEstado(lista, "DIGITALIZACION_CAJA", true);

            //lista = CARGA_CAJA_LF.Split(',').ToList();
            //m.setEstado(lista, "CARGA_LF", true);

            //lista = ARMADO_CAJA.Split(',').ToList();
            //m.setEstado(lista, "ARMADO", false);

            //lista = ARMADO_CAJA_P.Split(',').ToList();
            //m.setEstado(lista, "ARMADO", true);


         

            //lista = ACEPTADOS.Split(',').ToList();
            //m.setEstado(lista, "ACEPTADO", true);

            MessageBox.Show("ya");
        }

        private void button3_Click(object sender, EventArgs e)
        {

            List<string> renglones = txtExpIndiv.Text.Split('\r').ToList();
            foreach (string renglon in renglones) {
                if (renglon.TrimStart().TrimEnd() != "") {
                    string idcaja = renglon.Split('\t')[0].TrimStart().TrimEnd();
                    string indicexpediente = renglon.Split('\t')[1].TrimStart().TrimEnd();
                    string lote = renglon.Split('\t')[2].TrimStart().TrimEnd();
                    string meta = renglon.Split('\t')[3].TrimStart().TrimEnd();
                    string idexp = renglon.Split('\t')[4].TrimStart().TrimEnd();
                    AgenteProcesamiento.agente ag = new AgenteProcesamiento.agente();
                    ag.ProcesarExpediente(int.Parse(idcaja), int.Parse(indicexpediente), lote, int.Parse(meta), int.Parse(idexp));
                }
            
            }
            MessageBox.Show("YA");
        }

        private void lftest_Click(object sender, EventArgs e)
        {
            LaserOpsV10 l = new LaserOpsV10();
            EventoProcesamiento evlf;

            evlf = l.Login(new LFConnectionData()
            {
                Database = ConfigurationManager.AppSettings["LFDatabase"],
                Password = ConfigurationManager.AppSettings["LFPassword"],
                ServerName = ConfigurationManager.AppSettings["LFServerName"],
                User = ConfigurationManager.AppSettings["LFUser"]
            });

            MessageBox.Show( l.DocExists("0021", @"RH-SEG\QA\Lote 023\190529\JAMC770503CM9\001 Acta de Nacimiento\",10).ToString());
        }

        private void button4_Click(object sender, EventArgs e)
        {


            AgenteProcesamiento.agente ag = new AgenteProcesamiento.agente();
            ag.start(Application.StartupPath, "UNAM");
            MessageBox.Show("ya");
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {


            PDFProcesor p = new PDFProcesor(Application.StartupPath.TrimEnd('\\') + "\\LaserficheID.txt", ConfigurationManager.AppSettings["PDFOut"]);
            p.Start();

           
        }

        private void btnOutlines_Click(object sender, EventArgs e)
        {
            List<string> files = Directory.GetFiles(textBox1.Text, "*.pdf").ToList();
            foreach (string path in files) {

                PdfReader reader = new PdfReader(path);
                PdfStamper stamper = new PdfStamper(reader, new FileStream(path.Replace(".pdf", "").Replace(".PDF", "") + "_bm.pdf", FileMode.Create));
                stamper.ViewerPreferences = PdfWriter.PageModeUseOutlines;

                stamper.Close();
                reader.Close();
                
                File.Delete(path);
                File.Move(path.Replace(".pdf", "").Replace(".PDF", "") + "_bm.pdf", path);

                reader.Dispose();
                stamper.Dispose();

            }
             
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AgenteProcesamiento.agente ag = new AgenteProcesamiento.agente();
            ag.start(Application.StartupPath, "RHFGJ");
            MessageBox.Show("Ya");
        }

        private void btnFiscalia_Click(object sender, EventArgs e)
        {
            AgenteProcesamiento.agente ag = new AgenteProcesamiento.agente();
            ag.start(Application.StartupPath, "FISCALIA");
            MessageBox.Show("Ya");
        }
    }
}
