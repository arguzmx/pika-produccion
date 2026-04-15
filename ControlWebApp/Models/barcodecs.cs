using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Angle.Helpers;
using ControlDefiniciones.Constantes;

namespace Angle.Models
{
    public class barcodecs
    {
        public string generateBarcode()
        {
            try
            {
                string[] charPool = "1-2-3-4-5-6-7-8-9-0".Split('-');
                StringBuilder rs = new StringBuilder();
                int length = 6;
                Random rnd = new Random();
                while (length-- > 0)
                {
                    int index = (int)(rnd.NextDouble() * charPool.Length);
                    if (charPool[index] != "-")
                    {
                        rs.Append(charPool[index]);
                        charPool[index] = "-";
                    }
                    else
                        length++;
                }
                return rs.ToString();
            }
            catch (Exception ex)
            {
                //ErrorLog.WriteErrorLog("Barcode", ex.ToString(), ex.Message);
            }
            return "";
        }

        //31 December 2012 Prapti

        public Byte[] getBarcodeImage(string barcode, string Title, bool SaveToFile, string filePath)
        {
            try
            {
                BarCode39 _barcode = new BarCode39();
                int barSize = int.Parse(SystemCache.GetConfigValue(ConstantesConfiguracion.BARCODEFONTSIZE));
                string fontFile = HttpContext.Current.Server.MapPath("~/recursos/fonts/free3of9.ttf");
                return (_barcode.Code39(barcode, barSize, true, Title, fontFile, SaveToFile, filePath));
            }
            catch (Exception ex)
            {
                
            }
            return null;
        }
    }
}