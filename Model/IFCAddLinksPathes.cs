using Autodesk.Revit.UI;
using HESCOExporter.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HESCOExporter.Model
{
    public class IFCAddLinksPathes : ViewModelBase, IExternalEventHandler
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
                if (SelectedFile == null)
                {
                    TaskDialog.Show("Error", "Please Select Model file path ");
                    return;
                }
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
        public static IFCAddLinksPathes HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new IFCAddLinksPathes();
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
