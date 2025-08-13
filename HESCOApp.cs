using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Macros;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace HESCOExporter
{
    public class HESCOApp: IExternalApplication
    {




        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }


        Result IExternalApplication.OnStartup(UIControlledApplication application)
        {

            application.CreateRibbonTab("HESCOExporter");
            var assmploc = Assembly.GetExecutingAssembly().Location;
            var path = System.IO.Path.GetDirectoryName(assmploc);
            PushButtonData pbd = new PushButtonData("HESCOExporter", "HESCOExporter", assmploc, typeof(PluginInitializer).FullName);
            var coordpanel = application.CreateRibbonPanel("HESCOExporter", "HESCOExporter");
            pbd.Image = new BitmapImage(new Uri(Path.Combine(path, "Exporter.png")));
            pbd.LargeImage = new BitmapImage(new Uri(Path.Combine(path, "Exporter.png")));
            coordpanel.AddItem(pbd);
            coordpanel.AddSeparator();


            return Result.Succeeded;
        }
    }
}
