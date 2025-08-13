using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using HESCOExporter.ViewModel;
using Autodesk.Revit.DB;
using System.Diagnostics;
using System.IO;
using System.Collections.ObjectModel;
using System.Windows.Shapes;
using System.Runtime.InteropServices;

namespace HESCOExporter.Model
{
    public class OpenModelPath : ViewModelBase, IExternalEventHandler
    {
        #region Properties


        #region Instance Properties


        public static ObservableCollection<string> _files;

        public ObservableCollection<string> Files
        {
            get { return _files;}
            set { _files = value; OnPropertyChanged();}
        }


        #endregion


        #endregion

        #region Constructor
        public void Execute(UIApplication app)
        {
            try
            {
                Files = new ObservableCollection<string>(); 
                
                var t = Type.GetTypeFromProgID("Shell.Application");
                dynamic o = Activator.CreateInstance(t);
                try
                {
                    var ws = o.Windows();
                    for (int i = 0; i < ws.Count; i++)
                    {
                        var ie = ws.Item(i);
                        if (ie == null)
                        {
                            continue;
                        }
                        var path = System.IO.Path.GetFileName((string)ie.FullName);
                        if (path.ToLower() == "explorer.exe")
                        {
                            var explorepath = ie.document.focuseditem.path;
                            var p = Directory.GetParent(explorepath);
                            var files = Directory.GetFiles($@"{p}\","*.rvt");
                            foreach (var file in files)
                            {
                                Files.Add(file);
                            }
                            break;
                        }
                    }
                }
                finally
                {
                    Marshal.FinalReleaseComObject(o);
                }

                //var prcs = Process.GetProcesses();
                //foreach (var prc in prcs)
                //{
                //    if (prc.ProcessName == "explorer" && prc.MainWindowTitle.Length > 0)
                //    {
                //        ShellWindows
                //        var p = prc.MainWindowTitle;
                //        var path = prc.MainModule.FileName;

                //        var files = Directory.GetFiles(Directory.GetCurrentDirectory()).ToList();
                //        //var pp = prc.MainModule;
                //        var n = prc.GetType().FullName;
                //        foreach (var file in files)
                //        {
                //            OpenModelPath._files.Add(file);
                //        }
                //    }
                //}


            }
            catch (Exception e)
            {

                TaskDialog.Show("error", e.Message);
            }







        }


        #endregion

        #region Methods



        #endregion



        #region Helper Methos
        public static ExternalEvent HandlerEvent = null;
        public static OpenModelPath HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new OpenModelPath();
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
        #endregion

        #region Override Methods

        #endregion
    }

}
