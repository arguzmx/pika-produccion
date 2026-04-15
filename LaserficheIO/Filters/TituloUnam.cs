using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaserficheIO.Filters
{
    public class TituloUnam
    {
        List<string> Preposiciones;
        List<string> Excepciones;
        List<string> Romanos;
        List<string> SignosPuntuacionCierre;
        List<string> SignosPuntuacionApertura;
        public TituloUnam(List<string> Excepciones) {
            Preposiciones = "a,ante,bajo,cabe,con,contra,de,desde,en,entre,hacia,hasta,para,por,según,sin,so,sobre,tras,durante,mediante,versus,vía".Split(',').ToList();
            Romanos = "I,V,X,L,C,M,D".Split(',').ToList();
            SignosPuntuacionCierre= ":|,|.|;|)|}|?|!|%".Split('|').ToList();
            SignosPuntuacionApertura = "(|{|¿|¡".Split('|').ToList();
            this.Excepciones = Excepciones;
        }

        
        public string filter(string input) {
            string temp = "";
            input = input.Replace(".-", ".").Replace(". -", ".");
            List<string> palabras = input.Split(' ').ToList().Where(x => x.TrimStart().TrimEnd() != "").Select(x => x.TrimStart().TrimEnd()).ToList();



            for (int i = 0; i < palabras.Count; i++) {
                palabras[i] = palabras[i].ToLower();

                if (!EsPreposicion(palabras[i])) {
                    if (palabras[i].Length > 2)
                    {
                        palabras[i] = palabras[i][0].ToString().ToUpper() + palabras[i].Substring(1, palabras[i].Length - 1); 
                    }

                    if (SonSiglas(palabras[i])) {
                        palabras[i] = palabras[i].ToUpper();
                    }


                    if (i ==0 && (EsNumeroRomano(palabras[i]) || EsNumeroDecimal(palabras[i]))) {
                        palabras[i] = palabras[i].ToUpper().TrimEnd('.') + ".";
                    }
                }
            }


            foreach (string palabra in palabras) {
                temp += palabra + " ";
            }
            temp= temp.TrimEnd();

            foreach (string s in SignosPuntuacionCierre) {
                temp = temp.Replace(" " + s, s);
            }

            foreach (string s in SignosPuntuacionApertura)
            {
                temp = temp.Replace(s + " ", s);
            }

            return temp;
        }


        public bool SonSiglas(string input)
        {
            if (input.TrimEnd().TrimStart() == "")
            {
                return false;
            }

            bool resp = false;
            int letras = input.Split('.').ToList().Count-1;
            if (letras * 2 == input.Length) {
                resp = true;
            }
            System.Diagnostics.Debug.Print(input + " " + letras.ToString() + "==" + input.Length.ToString());
            return resp;
        }

        public bool EsPreposicion(string input) {
            bool resp = false;

            if (input.TrimEnd().TrimStart() == "")
            {
                return false;
            }

            if (Preposiciones.IndexOf(input.ToLower()) >= 0)
            {
                resp = true;
            }
            return resp;
        }
        
        public bool EsNumeroRomano(string input)
        {
            if (input.TrimEnd().TrimStart() == "") {
                return false;
            }

            bool resp = false;
            string temp = input.TrimEnd('.');
            int conteo = 0;

            foreach (char c in temp) {
                if (Romanos.IndexOf(c.ToString().ToUpper()) >= 0) {
                    conteo++;
                }
            }

            if (conteo == temp.Length) {
                resp = true;
            }

            
            return resp;
        }


        public bool EsNumeroDecimal(string input)
        {
            bool resp = false;
            string temp = input.TrimEnd('.');
            int numero;

            resp = int.TryParse(temp, out numero);

            return resp;
        }

    }
}
