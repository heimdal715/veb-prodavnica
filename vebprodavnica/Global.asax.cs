using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using static System.Net.Mime.MediaTypeNames;

namespace vebprodavnica
{
    public class Global : HttpApplication
    {
        /*   void Application_Start(object sender, EventArgs e)
           {
               // Code that runs on application startup
               RouteConfig.RegisterRoutes(RouteTable.Routes);
               BundleConfig.RegisterBundles(BundleTable.Bundles);
           }
       }
   }*/
        protected void Application_Start(object sender, EventArgs e)
        {
            List<Artikl> vebprodavnica = new List<Artikl>();
            string putanja = Server.MapPath("~/appdata/vebprodavnica.txt");
            StreamReader sr = new StreamReader(putanja);
            while (!sr.EndOfStream)
            {
                string linija = sr.ReadLine();
                Artikl artikl = new Artikl(
                linija.Substring(0, 6).TrimEnd(), //Sifra
               linija.Substring(6, 25).TrimEnd(), //naziv artikla
               linija.Substring(31, 20).TrimEnd(), //proizvodjac
               linija.Substring(51, 5).TrimEnd(), //RAM memorija
               linija.Substring(56, 15).TrimEnd(), //procesor
               linija.Substring(71, 10).TrimEnd(), //kamera
                linija.Substring(81, 10).TrimEnd(), //ekran
                linija.Substring(91, 30).TrimEnd(), //slika
               linija.Substring(121, 10).TrimEnd() //cena
               );
                vebprodavnica.Add(artikl);
            }
            Application.Add("VebProdavnica", vebprodavnica);
        }
    }
}
