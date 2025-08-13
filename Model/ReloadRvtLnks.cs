using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HESCOExporter.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
namespace HESCOExporter.Model
{
    public class ReloadRvtLnks : ViewModelBase, IExternalEventHandler
    {
        #region Properties

        #region Instance Properties



        private bool _isRelative;
        public bool IsRelative
        {
            get { return _isRelative; }
            set { _isRelative = value; OnPropertyChanged(); }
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
                // Collect all RevitLinkType elements (linked model types)
                FilteredElementCollector linkTypeCollector = new FilteredElementCollector(doc)
                    .OfClass(typeof(RevitLinkType))
                    .WhereElementIsElementType(); // Collect the RevitLinkType elements

                // If the ExportLinks condition is true, ensure all links are loaded

                foreach (RevitLinkType linkType in linkTypeCollector)
                {
                    try
                    {
                        // Check if the link is currently not loaded
                        if (linkType.IsNotLoadedIntoMultipleOpenDocuments())
                        {
                            // Reload the link (load the link if it is not loaded)
                            linkType.Reload();
                        }
                    }
                    catch (Exception)
                    {
                        TaskDialog.Show("info", "Link already exists.");
                        continue;
                    }

                }


            }
            catch (Exception e)
            {
                HandleError(e.Message);
            }
        }

        #endregion

        #region Methods






        #endregion

        #region Helper Methods

        public static ExternalEvent HandlerEvent = null;
        public static ReloadRvtLnks HandlerInstance = null;

        public string GetName()
        {
            return "Rvt Event";
        }

        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new ReloadRvtLnks();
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

        #region Error Handling Method

        private void HandleError(string message)
        {
            TaskDialog.Show("Error", message);
        }

        #endregion
    }
}


