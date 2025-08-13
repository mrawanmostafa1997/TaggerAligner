using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HESCOExporter.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace HESCOExporter.Model
{
    public class SLinkRvtLnks : ViewModelBase, IExternalEventHandler
    {
        #region Properties


        #region Instance Properties

        public static string savein;

        public string Savein
        {
            get { return savein; }
            set { savein = value; OnPropertyChanged(); }
        }

        public static Dictionary<NavisworksExportOptions, nwcModel> nmodels;

        public Dictionary<NavisworksExportOptions, nwcModel> Nmodels
        {
            get { return nmodels; }
            set { nmodels = value; }
        }
        private bool _exportTitle;

        public bool ExportTitle
        {
            get { return _exportTitle; }
            set { _exportTitle = value; OnPropertyChanged(); }
        }




        #endregion


        #endregion

        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app.ActiveUIDocument;
                var dc = uidoc.Document;
                DocumentSet docs = new DocumentSet();
                ViewScheduleExportOptions opt = new ViewScheduleExportOptions();
                opt.Title = ExportTitle;
                var files = SAddLinksPathes.HandlerInstance?.SelectedFiles;
                int i = 0;
                foreach (var file in files)
                {
                    if (!System.IO.File.Exists(file))
                    {
                        TaskDialog.Show("Error", "Revit file not found.");
                        return;
                    }
                    try {
                        var doc = OpenDocument(app, file);
                        if (doc == null) continue;
                        var vss = new FilteredElementCollector(doc).OfClass(typeof(ViewSchedule)).ToList() ;
                        foreach (ViewSchedule vs in vss)
                        {
                            if (vs.Name.Contains("Revision Schedule"))
                            {
                                continue;
                            }

                            try
                            {
                                var vsName = doc.Title.Trim().Replace(" ", "")+ "_" + vs.Name.Replace('<', ' ').Replace('>', ' ').Trim().Replace(" ","");
                                vs.Export(savein, vsName+ vs.Name+".txt", opt);
                                i++;
                            }
                            catch (Exception ex)
                            {
                                TaskDialog.Show("Error", ex.Message);
                                continue;
                            }
                                // Create an instance of the link at the origin


                        }
                    } catch
                    {
                        TaskDialog.Show("Error",$"Error when open {file} Revit.");
                        continue;

                    }




                }

                TaskDialog.Show("Success", $"there are {i} schedules are extraced.");

            }
            catch (Exception e)
            {

                TaskDialog.Show("error", e.Message);
            }







        }

        private Document OpenDocument(UIApplication app, string file)
        {
            var oopt = new OpenOptions
            {
                DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets,
                Audit = false
            };

            var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);
            return app.Application.OpenDocumentFile(mp, oopt);
        }



        public static ExternalEvent HandlerEvent = null;
        public static SLinkRvtLnks HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new SLinkRvtLnks();
                HandlerEvent = ExternalEvent.Create(HandlerInstance);
            }
        }
        public override void Execute()
        {
            throw new NotImplementedException();
        }

        public override bool CanProceed(object obj)
        {
            throw new NotImplementedException();
        }
        

    }
}




