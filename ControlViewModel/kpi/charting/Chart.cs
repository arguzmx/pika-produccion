using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using OfficeOpenXml;
using System.Xml;
using System.Drawing;
using OfficeOpenXml.Style;

namespace ControlViewModel.kpi.charting
{
    public class Chart<T>
    {



        public Chart()
        {
            Series = new List<Serie<T>>();
            Ticks = new List<string>();
            Table = new Table();
            Title = "";
        }

        public string Title { get; set; }

        public List<Serie<T>> Series { get; set; }

        public List<string> Ticks { get; set; }


        public Table Table { get; set; }

        public byte[] Export(string Name)
        {
            

            using (var package = new ExcelPackage())
            {
                // Add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Data");
                int row = 1;
                foreach (var header in this.Table.Rows.Where(x => x.IsHeader == true)) {
                    int i = 1;
                    foreach (var item in header.Cells) {
                        worksheet.Cells[row, i].Value = item.Content;
                        i++;
                    }
                    row++;
                }
               

                foreach (var header in this.Table.Rows.Where(x => x.IsHeader == false))
                {
                    int i = 1;
                    foreach (var item in header.Cells)
                    {
                        worksheet.Cells[row, i].Value = item.Content;
                        i++;
                    }
                    row++;
                }


                worksheet.Cells.AutoFitColumns(0);  //Autofit columns for all cells
            
           
                // set some document properties
                package.Workbook.Properties.Title = $"{Name} {Title}";
                package.Workbook.Properties.Author = "";
                package.Workbook.Properties.Comments = $"Fecha {DateTime.Now.ToShortDateString()}";

                byte[] bin = package.GetAsByteArray();

                return bin;
            }

        }

    }

}
