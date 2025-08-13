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

namespace HESCOExporter.Model
{
    public class BatchExportAddModels : ViewModelBase, IExternalEventHandler
    {
        #region Properties

        public static ObservableCollection<string> _selectedFiles;
        public ObservableCollection<string> SelectedFiles
        {
            get { return _selectedFiles; }
            set { _selectedFiles = value; OnPropertyChanged(); }
        }

        #region Instance Properties

        private string _selectedFile;

        public string SelectedFile
        {
            get { return _selectedFile; }
            set { _selectedFile = value; OnPropertyChanged(); }
        }





        #endregion


        #endregion

        #region Constructor
        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app.ActiveUIDocument;
                var doc = uidoc.Document;

                SelectedFiles.Add(SelectedFile);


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
        public static BatchExportAddModels HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new BatchExportAddModels();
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
