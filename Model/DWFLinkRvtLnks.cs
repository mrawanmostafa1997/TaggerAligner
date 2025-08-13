using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using HESCOExporter.ViewModel;
using Autodesk.Revit.DB;
using System.Collections.ObjectModel;

namespace HESCOExporter.Model
{
    public class DWFLinkRvtLnks : ViewModelBase, IExternalEventHandler
    {
        #region Properties

        private static string _savein;
        public static string Savein
        {
            get { return _savein; }
            set { _savein = value; }
        }

        private bool _isNavisView;
        public bool IsNavisView
        {
            get { return _isNavisView; }
            set { _isNavisView = value; OnPropertyChanged(); }
        }

        private bool _exportCurrentViewOnly;
        public bool ExportCurrentViewOnly
        {
            get { return _exportCurrentViewOnly; }
            set { _exportCurrentViewOnly = value; OnPropertyChanged(); }
        }

        private bool _exportDWF;
        public bool ExportDWF
        {
            get { return _exportDWF; }
            set { _exportDWF = value; OnPropertyChanged(); }
        }

        private bool _exportDWFx;
        public bool ExportDWFx
        {
            get { return _exportDWFx; }
            set { _exportDWFx = value; OnPropertyChanged(); }
        }

        private bool _exportLinks;
        public bool ExportLinks
        {
            get { return _exportLinks; }
            set { _exportLinks = value; OnPropertyChanged(); }
        }

        private bool _exportSites;
        public bool ExportSites
        {
            get { return _exportSites; }
            set { _exportSites = value; OnPropertyChanged(); }
        }

        private bool _isReplaceWithSiteNames;
        public bool IsReplaceWithSiteNames
        {
            get { return _isReplaceWithSiteNames; }
            set { _isReplaceWithSiteNames = value; OnPropertyChanged(); }
        }

        private int _division;
        public int Division
        {
            get { return _division; }
            set { _division = value;OnPropertyChanged(); }
        }

        private string _splitter;
        public string Splitter
        {
            get { return _splitter; }
            set { _splitter = value; OnPropertyChanged(); }
        }

        private Autodesk.Revit.DB.View _selectedView;
        public Autodesk.Revit.DB.View SelectedView
        {
            get { return _selectedView; }
            set { _selectedView = value; OnPropertyChanged(); }
        }

        private ObservableCollection<viewModel> _viewModels;
        public ObservableCollection<viewModel> ViewModels
        {
            get { return _viewModels; }
            set { _viewModels = value;OnPropertyChanged(); }
        }
        private ObservableCollection<sheetModel> _sheetModels;
        public ObservableCollection<sheetModel> SheetModels
        {
            get { return _sheetModels; }
            set { _sheetModels = value;OnPropertyChanged(); }
        }
        #endregion

        #region Constructor
        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app?.ActiveUIDocument;
                var doc = uidoc?.Document;
                UnloadOverlayLinks(doc);
                if (doc == null)
                {
                    TaskDialog.Show("Error", "No active document found.");
                    return;
                }

                int successfulExports = 0;
                SelectedView = doc.ActiveView;

                var selectedViews = ViewModels?.Where(v => v.isSelected).ToList();
                var selectedSheets = SheetModels?.Where(s => s.isSelected).ToList();

                if (selectedViews == null || selectedSheets == null || string.IsNullOrEmpty(Savein))
                {
                    TaskDialog.Show("Error", "Missing required data (selected views/sheets or save path).");
                    return;
                }

                ViewSet viewSet = CreateViewSet(selectedViews, selectedSheets);

                if (ExportSites)
                {
                    successfulExports = ExportWithSites(doc, viewSet, ExportDWF, ExportDWFx);
                }
                else
                {
                    successfulExports = ExportWithoutSites(doc, viewSet,ExportDWF,ExportDWFx);
                }


                TaskDialog.Show("Success", $"{successfulExports} files were exported successfully.");
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}");
            }
        }

        private ViewSet CreateViewSet(List<viewModel> views, List<sheetModel> sheets)
        {
            ViewSet viewSet = new ViewSet();
            foreach (var sheet in sheets)
            {
                using (Transaction tr = new Transaction(sheet.viewSheet.Document, "Change Detail Level"))
                {
                    if (sheet.viewSheet.ViewTemplateId == new ElementId(-1))
                    {
                        if (sheet.viewSheet.ViewType != ViewType.ThreeD)
                        {
                            viewSet.Insert(sheet.viewSheet);

                        }
                    }
                }


            }
            foreach (var view in views)
            {
                using (Transaction tr = new Transaction(view.View.Document,"Change Detail Level"))
                {
                    if (view.View.ViewTemplateId == new ElementId(-1))
                    {
                        if (view.View.ViewType != ViewType.ThreeD)
                        {
                            tr.Start();

                            view.View.DetailLevel = ViewDetailLevel.Fine;
                            tr.Commit();

                            viewSet.Insert(view.View);

                        }
                    }
                }


            }
            return viewSet;
        }

        private int ExportWithSites(Document doc, ViewSet viewSet, bool dwf, bool dwfx)
        {
            int exportCount = 0;
            var locations = doc.ProjectLocations;
            if (locations == null)
            {
                TaskDialog.Show("Error", "No project locations found for multi-site export.");
                return exportCount;
            }

            var divisions = doc.Title.Split(Splitter?.ToCharArray());
            using (Transaction trans = new Transaction(doc, "Export DWF/DWFx"))
            {
                foreach (ProjectLocation location in locations)
                {
                    var exportFileName = CreateExportFileName(doc.Title, divisions, location.Name);
                    exportCount += PerformExport(trans, doc, viewSet, exportFileName,dwf,dwfx);
                }
            }

            return exportCount;
        }

        private int ExportWithoutSites(Document doc, ViewSet viewSet,bool dwf , bool dwfx)
        {
            int exportCount = 0;
            using (Transaction trans = new Transaction(doc, "Export DWF/DWFx"))
            {
                string exportFileName = CreateExportFileName(doc.Title, null, null);
                exportCount = PerformExport(trans, doc, viewSet, exportFileName, dwf, dwfx);
            }

            return exportCount;
        }

        private string CreateExportFileName(string docTitle, string[] divisions, string locationName)
        {
            string name = docTitle.Contains("_detached") ? docTitle.Split(new[] { "_detached" }, StringSplitOptions.None)[0] : docTitle;

            if (!string.IsNullOrEmpty(locationName) && divisions != null && divisions.Length > 0)
            {
                name = string.Join(Splitter, divisions) + locationName;
            }

            return name;
        }

        private int PerformExport(Transaction trans, Document doc, ViewSet viewSet, string exportFileName, bool ExportDWF, bool ExportDWFx)
        {
            int successfulExports = 0;
            if (SelectedView.DetailLevel == ViewDetailLevel.Undefined)
            {
                trans.Start();
                SelectedView.DetailLevel = ViewDetailLevel.Medium;
                trans.Commit();

            }
            if (ExportDWFx)
            {
                exportFileName += ".dwfx";
                DWFXExportOptions dwfxOptions = ExportDWFxSettings(doc, SelectedView);

                if (!viewSet.IsEmpty)
                {
                    if (ExportFile(trans, doc, exportFileName, viewSet, dwfxOptions))
                    {
                        successfulExports++;
                    }
                    else
                    {
                        TaskDialog.Show("Error", "some sheets/views can't be exported.");
                    }


                }

            }

            if (ExportDWF)
            {
                if (exportFileName.Contains("dwfx"))
                {
                    exportFileName = exportFileName.Replace(".dwfx", ".dwf");
                }
                else
                {
                    exportFileName = exportFileName + ".dwf";

                }
                DWFExportOptions dwfOptions = ExportDWFSettings(doc, SelectedView);
                if (!viewSet.IsEmpty)
                {
                    if (ExportFile(trans, doc, exportFileName, viewSet, dwfOptions))
                    {
                        successfulExports++;
                    }
                    else
                    {
                        TaskDialog.Show("Error", "some sheets/views can't be exported.");
                    }
                    
                 
                }
            }

            return successfulExports;
        }

        private bool ExportFile(Transaction trans, Document doc, string fileName, ViewSet viewSet, DWFExportOptions options)
        {
            trans.Start();
            var isExported = doc.Export(Savein, fileName, viewSet, options);
            trans.Commit();
            return isExported;
        }
        private bool ExportFile(Transaction trans, Document doc, string fileName, ViewSet viewSet, DWFXExportOptions options)
        {
            trans.Start();
            var isExported = doc.Export(Savein, fileName, viewSet, options);
            trans.Commit();
            return isExported;
        }
        #endregion

        #region Export Options Methods

        public DWFXExportOptions ExportDWFxSettings(Document doc, Autodesk.Revit.DB.View view)
        {
            return new DWFXExportOptions
            {
                ExportTexture = true,
                //ExportOnlyViewId = view?.Id ?? ElementId.InvalidElementId,
                ExportObjectData = true,
                ExportingAreas = true,
                MergedViews = true
            };
        }

        public DWFExportOptions ExportDWFSettings(Document doc, Autodesk.Revit.DB.View view)
        {
            return new DWFExportOptions
            {
               
                ExportTexture = true,
                //ExportOnlyViewId = view?.Id ?? ElementId.InvalidElementId,
                ExportObjectData = true,
                ExportingAreas = true,
                MergedViews = true
            };
        }
        private void UnloadOverlayLinks(Document doc)
        {
            // Collect all RevitLinkType elements (linked model types)
            FilteredElementCollector linkTypeCollector = new FilteredElementCollector(doc)
                .OfClass(typeof(RevitLinkType))
                .WhereElementIsElementType(); // Collect the RevitLinkType elements

            // If the ExportLinks condition is true, ensure all links are loaded
            if (ExportLinks)
            {
                foreach (RevitLinkType linkType in linkTypeCollector)
                {
                    if (linkType.AttachmentType == AttachmentType.Overlay)
                    {
                        if (linkType.IsNotLoadedIntoMultipleOpenDocuments())
                        {
                            // Reload the link (load the link if it is not loaded)
                            linkType.Reload();
                        }
                    }
                    // Check if the link is currently not loaded

                }
            }
            // If the ExportLinks condition is false, ensure all links are unloaded
            else
            {
                foreach (RevitLinkType linkType in linkTypeCollector)
                {
                    // Check if the link is currently loaded
                    if (linkType.AttachmentType == AttachmentType.Overlay)
                    {
                        linkType.Unload(null);
                    }
                    // Unload the link
 

                }
            }


        }

        #endregion

        #region Helper Methods

        public static ExternalEvent HandlerEvent = null;
        public static DWFLinkRvtLnks HandlerInstance = null;

        public string GetName() => "Rvt Event";

        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new DWFLinkRvtLnks();
                HandlerEvent = ExternalEvent.Create(HandlerInstance);
            }
        }

        public override void Execute() => throw new NotImplementedException();
        public override bool CanProceed(object obj) => throw new NotImplementedException();

        #endregion
    }

    public class viewModel : ViewModelBase
    {
        public Autodesk.Revit.DB.View View { get; set; }
        private bool _isSelected;

        public bool isSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public override bool CanProceed(object obj) => throw new NotImplementedException();
        public override void Execute() => throw new NotImplementedException();
    }

    public class sheetModel : ViewModelBase
    {
        public Autodesk.Revit.DB.ViewSheet viewSheet { get; set; }
        private bool _isSelected;

        public bool isSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(); }
        }
        public override bool CanProceed(object obj) => throw new NotImplementedException();
        public override void Execute() => throw new NotImplementedException();
    }
}





#region old Logic 


//using Autodesk.Revit.UI;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Xml.Linq;
//using HESCOExporter.ViewModel;
//using Autodesk.Revit.DB;
//using System.Diagnostics;
//using System.IO;
//using System.Windows.Controls;
//using Autodesk.Revit.DB.DirectContext3D;
//using Autodesk.Revit.DB.IFC;
//using System.Web.UI.WebControls.WebParts;
//using Autodesk.Revit.Creation;
//using Document = Autodesk.Revit.DB.Document;
//using System.Collections.ObjectModel;

//namespace HESCOExporter.Model
//{
//    public class DWFLinkRvtLnks : ViewModelBase, IExternalEventHandler
//    {
//        #region Properties


//        #region Instance Properties

//        public static string savein;

//        public string Savein
//        {
//            get { return savein; }
//            set { savein = value; OnPropertyChanged(); }
//        }


//        private bool _isNavisView;

//        public bool IsNavisView
//        {
//            get { return _isNavisView; }
//            set { _isNavisView = value; OnPropertyChanged(); }
//        }
//        private bool _exportCurrentViewOnly;

//        public bool exportCurrentViewOnly
//        {
//            get { return _exportCurrentViewOnly; }
//            set { _exportCurrentViewOnly = value; OnPropertyChanged(); }
//        }

//        private bool _exportDWF;

//        public bool exportDWF
//        {
//            get { return _exportDWF; }
//            set { _exportDWF = value; OnPropertyChanged(); }
//        }
//        private bool _exportDWFx;

//        public bool exportDWFx
//        {
//            get { return _exportDWFx; }
//            set { _exportDWFx = value; OnPropertyChanged(); }
//        }
//        private bool _exportLinks;

//        public bool exportLinks
//        {
//            get { return _exportLinks; }
//            set { _exportLinks = value; OnPropertyChanged();}
//        }

//        private bool _exportSites;

//        public bool ExportSites
//        {
//            get { return _exportSites; }
//            set { _exportSites = value; OnPropertyChanged(); }
//        }

//        private bool _isReplaceWithSiteNames;

//        public bool IsReplaceWithSiteNames
//        {
//            get { return _isReplaceWithSiteNames; }
//            set { _isReplaceWithSiteNames = value;OnPropertyChanged();}
//        }
//        private int _divison;

//        public int Division
//        {
//            get { return _divison; }
//            set { _divison = value;OnPropertyChanged();}
//        }




//        private string _splitter;

//        public string Splitter
//        {
//            get { return _splitter; }
//            set { _splitter = value; OnPropertyChanged(); }
//        }
//        private Autodesk.Revit.DB.View _selectedView;

//        public Autodesk.Revit.DB.View SelectedView
//        {
//            get { return _selectedView; }
//            set { _selectedView = value; OnPropertyChanged(); }
//        }

//        private ObservableCollection<viewModel> _viewModels;

//        public ObservableCollection<viewModel> viewModels
//        {
//            get { return _viewModels; }
//            set { _viewModels = value; OnPropertyChanged(); }
//        }
//        private ObservableCollection<sheetModel> _sheetModels;

//        public ObservableCollection<sheetModel> sheetModels
//        {
//            get { return _sheetModels; }
//            set { _sheetModels = value; OnPropertyChanged(); }
//        }


//        #endregion


//        #endregion

//        #region Constructor
//        public void Execute(UIApplication app)
//        {


//            try
//            {
//                // Get the active UI document and its associated document
//                var uidoc = app.ActiveUIDocument;
//                var dc = uidoc.Document;

//                // Initialize a counter for successful exports
//                int i = 0;

//                // Check if exporting the current view only

//                // Retrieve the selected view as a View3D
//                SelectedView = dc.ActiveView;

//                // Begin a transaction to export the Navisworks file
//                var views = viewModels.Where(v => v.isSelected).ToList();
//                var sheets = sheetModels.Where(s => s.isSelected).ToList();
//                var vLst = new ViewSet();
//                foreach (var sm in sheets)
//                {
//                    vLst.Insert(sm.viewSheet);
//                }
//                foreach (var v in views)
//                {
//                    vLst.Insert(v.view);
//                }

//                // Check if the save path is selected
//                if (DWFLinkRvtLnks.savein == null)
//                {
//                    TaskDialog.Show("Error", "Please Select Model file path ");
//                    return;
//                }

//                // Construct the export filename based on the document title
//                var name = $"{dc.Title}";
//                while (name.Contains("_detached"))
//                {
//                    name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                }

//                // Check if exporting sites is enabled
//                if (ExportSites)
//                {
//                    // Iterate through project locations for multi-site export
//                    var plocs = dc.ProjectLocations;
//                    if (plocs != null)
//                    {
//                        // Split the filename for site-specific export
//                        var divisons = name.Split(Splitter?.ToCharArray());
//                        using (Transaction trans = new Transaction(dc, "Export DWFDWFx"))
//                        {
//                            foreach (ProjectLocation plc in plocs)
//                            {
//                                for (int ii = 0; ii < divisons.Length; ii++)
//                                {
//                                    if (ii == 0 && divisons.Length != 1)
//                                        name = divisons[ii] + Splitter;
//                                    else if(ii == 0 && Splitter.Length == 0)
//                                        name += plc.Name + Splitter;
//                                    else if (ii == divisons.Length)
//                                        name += divisons[ii];
//                                    else
//                                        name += divisons[ii] + Splitter;
//                                }

//                                // Set active project location
//                                trans.Start();
//                                dc.ActiveProjectLocation = plc;
//                                trans.Commit();


//                                if (exportDWFx)
//                                {
//                                    name = name + ".dwfx";
//                                    DWFXExportOptions dwfxOpt = new DWFXExportOptions();
//                                    dwfxOpt = ExportDWFxSettings(dc,null);



//                                    if (!vLst.IsEmpty)
//                                    {
//                                        trans.Start();
//                                        dc.Export(DWFLinkRvtLnks.savein, name, vLst, dwfxOpt);
//                                        trans.Commit();
//                                        i++;
//                                    }
//                                    else
//                                    {
//                                        TaskDialog.Show("Error", $"there are no sheets in the Model");
//                                    }



//                                }
//                                if (exportDWF)
//                                {
//                                    if (name.Contains(".dwfx"))
//                                    {
//                                        name = name.Replace("dwfx", "dwf");
//                                    }
//                                    else
//                                    {
//                                        name = name + ".dwf";
//                                    }
//                                    DWFExportOptions dwfOpt = new DWFExportOptions();
//                                    dwfOpt = ExportDWFSettings(dc, null);


//                                    if (!vLst.IsEmpty)
//                                    {
//                                        trans.Start();
//                                        dc.Export(DWFLinkRvtLnks.savein, name, vLst, dwfOpt);
//                                        trans.Commit();
//                                        i++;
//                                    }
//                                }

//                            }
//                        }
//                    }
//                }
//                else
//                {

//                    using (Transaction trans = new Transaction(dc, "Export DWF/DWFx"))
//                    {
//                        if (exportDWFx)
//                        {
//                            name = name + ".dwfx";
//                            DWFXExportOptions dwfxOpt = new DWFXExportOptions();
//                            dwfxOpt = ExportDWFxSettings(dc, dc.ActiveView);


//                            if (!vLst.IsEmpty)
//                            {
//                                trans.Start();

//                                dc.Export(DWFLinkRvtLnks.savein, name, vLst, dwfxOpt);
//                                trans.Commit();
//                                i++;
//                            }

//                        }
//                        if (exportDWF)
//                        {
//                            if (name.Contains(".dwfx"))
//                            {
//                                name = name.Replace("dwfx","dwf");
//                            }
//                            else
//                            {
//                                name = name + ".dwf";
//                            }

//                            DWFExportOptions dwfOpt = new DWFExportOptions();
//                            dwfOpt = ExportDWFSettings(dc, dc.ActiveView);

//                            if (!vLst.IsEmpty)
//                            {

//                                trans.Start();

//                                dc.Export(DWFLinkRvtLnks.savein, name, vLst, dwfOpt);
//                                trans.Commit();
//                                i++;
//                            }
//                        }
//                    }

//                }




//                // Show success message with the count of successful exports
//                TaskDialog.Show("Success", $"there are {i} exported successfuly");

//            }
//            catch (Exception e)
//            {
//                // Show error message if an exception occurs
//                TaskDialog.Show("error", e.Message);
//            }



//        }

//        #endregion

//        #region Methods

//        public DWFXExportOptions ExportDWFxSettings(Document dc,Autodesk.Revit.DB.View dwfsView)
//        {
//            DWFXExportOptions dwfxOpt = new DWFXExportOptions();
//            dwfxOpt.ExportTexture = true;
//            if (dwfsView != null)
//            {
//                dwfxOpt.ExportOnlyViewId = dwfsView.Id;

//            }
//            dwfxOpt.ExportObjectData = true;
//            dwfxOpt.ExportingAreas = true;
//            dwfxOpt.MergedViews = true;


//            return dwfxOpt;
//        }
//        public DWFExportOptions ExportDWFSettings(Document dc, Autodesk.Revit.DB.View dwfView)
//        {
//            DWFExportOptions dwfOpt = new DWFExportOptions();
//            dwfOpt.ExportTexture = true;
//            if (dwfView != null)
//            {
//                dwfOpt.ExportOnlyViewId = dwfView.Id;

//            }
//            dwfOpt.ExportObjectData = true;
//            dwfOpt.ExportingAreas = true;
//            dwfOpt.MergedViews = true;

//            return dwfOpt;
//        }
//        #endregion



//        #region Helper Methos
//        public static ExternalEvent HandlerEvent = null;
//        public static DWFLinkRvtLnks HandlerInstance = null;
//        public string GetName()
//        {
//            return "Rvt Event";
//        }


//        public static void CreateEvent()
//        {
//            if (HandlerInstance == null)
//            {
//                HandlerInstance = new DWFLinkRvtLnks();
//                HandlerEvent = ExternalEvent.Create(HandlerInstance);
//            }
//        }
//        public override void Execute()
//        {
//            throw new NotImplementedException();
//        }

//        public override bool CanProceed(object obj)
//        {
//            throw new NotImplementedException();
//        }
//        #endregion

//        #region Override Methods

//        #endregion
//    }

//}
//public class viewModel : ViewModelBase
//{


//    private Autodesk.Revit.DB.View _view;

//    public Autodesk.Revit.DB.View view
//    {
//        get { return _view; }
//        set { _view = value; OnPropertyChanged(); }
//    }

//    private bool _isSelected;

//    public bool isSelected
//    {
//        get { return _isSelected; }
//        set { _isSelected = value; OnPropertyChanged(); }
//    }

//    public override bool CanProceed(object obj)
//    {
//        throw new NotImplementedException();
//    }

//    public override void Execute()
//    {
//        throw new NotImplementedException();
//    }
//}
//public class sheetModel : ViewModelBase
//{
//    private Autodesk.Revit.DB.ViewSheet _viewSheet;

//    public Autodesk.Revit.DB.ViewSheet viewSheet
//    {
//        get { return _viewSheet; }
//        set { _viewSheet = value; OnPropertyChanged(); }
//    }
//    private bool _isSelected;

//    public bool isSelected
//    {
//        get { return _isSelected; }
//        set { _isSelected = value; OnPropertyChanged(); }
//    }

//    public override bool CanProceed(object obj)
//    {
//        throw new NotImplementedException();
//    }

//    public override void Execute()
//    {
//        throw new NotImplementedException();
//    }
//}
#endregion
