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
    public class LLLinkRvtLnks : ViewModelBase, IExternalEventHandler
    {
        #region Properties

        #region Instance Properties

        private Document dc;

        public Document Dc
        {
            get { return dc; }
            set { dc = value; OnPropertyChanged(); }
        }


        private bool _isRelative;
        public bool IsRelative
        {
            get { return _isRelative; }
            set { _isRelative = value; OnPropertyChanged(); }
        }


        private string _placement;
        public string placement
        {
            get { return _placement; }
            set { _placement = value; OnPropertyChanged(); }
        }
        #endregion

        #endregion

        #region Constructor

        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app.ActiveUIDocument;
                dc = uidoc.Document;
                var links = LLAddLinksPathes.HandlerInstance?.SelectedFiles;
                RevitLinkOptions rlOpt = new RevitLinkOptions(IsRelative);
                int noOfLoadedRevitFiles = 0;
                Autodesk.Revit.DB.ImportPlacement placeOption = ImportPlacement.Shared; 
                switch (placement)
                {
                    case "Shared":
                        placeOption = ImportPlacement.Shared;
                        break;
                    case "Origin":
                        placeOption = ImportPlacement.Origin;
                        break;

                }

                foreach (var link in links)
                {
                    if (!System.IO.File.Exists(link))
                    {
                        TaskDialog.Show("Error", "Revit file not found.");
                        return;
                    }
                    using (Transaction tx = new Transaction(dc, "Link Revit Models"))
                    {
                        try
                        {
                            tx.Start();
                                            
                            var existingPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(link);
                            // Create the RevitLinkType
                            var loadResult = RevitLinkType.Create(dc, existingPath, rlOpt);
                            if (loadResult.LoadResult == LinkLoadResultType.LinkLoaded)
                            {
                                RevitLinkInstance linkInstance = RevitLinkInstance.Create(dc, loadResult.ElementId, placeOption);
                                noOfLoadedRevitFiles++;
                            }
                            else
                            {
                                TaskDialog.Show("link error", $"this issue with {link} is {loadResult.LoadResult}");
                                continue;
                            }
                            // Create an instance of the link at the origin

                            tx.Commit();
                        }
                        catch (Exception ex)
                        {
                            tx.RollBack();
                            TaskDialog.Show("Error", ex.Message);
                        }
                    }

                }
                TaskDialog.Show("Success", $"{noOfLoadedRevitFiles} Revit links added successfully.");


            }
            catch (Exception e)
            {
                HandleError(e.Message);
            }
        }

        #endregion

        #region Methods


        public void ReloadLinks()
        {
            if (Dc == null)
            {
                TaskDialog.Show("Error", "Document Not used.");

                return;
            }
            // Collect all RevitLinkType elements (linked model types)
            FilteredElementCollector linkTypeCollector = new FilteredElementCollector(Dc)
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
                    TaskDialog.Show("info","Link already exists.");
                    continue;
                }

            }
            



        }



        #endregion

        #region Helper Methods

        public static ExternalEvent HandlerEvent = null;
        public static LLLinkRvtLnks HandlerInstance = null;

        public string GetName()
        {
            return "Rvt Event";
        }

        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new LLLinkRvtLnks();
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



//namespace HESCOExporter.Model
//{
//    public class IFCLinkRvtLnks : ViewModelBase, IExternalEventHandler
//    {
//        #region Properties


//        #region Instance Properties

//        public static string savein;

//        public string Savein
//        {
//            get { return savein; }
//            set { savein = value; OnPropertyChanged(); }
//        }

//        public static Dictionary<IFCExportOptions, nwcModel> nmodels;

//        public Dictionary<IFCExportOptions, nwcModel> Nmodels
//        {
//            get { return nmodels; }
//            set { nmodels = value; }
//        }
//        private bool _isIFCView;

//        public bool IsIFCView
//        {
//            get { return _isIFCView; }
//            set { _isIFCView = value; OnPropertyChanged(); }
//        }
//        private bool _ExportSites;

//        public bool ExportSites
//        {
//            get { return _ExportSites; }
//            set { _ExportSites = value; OnPropertyChanged(); }
//        }
//        private bool _ExportLinks;

//        public bool ExportLinks
//        {
//            get { return _ExportLinks; }
//            set { _ExportLinks = value; OnPropertyChanged(); }
//        }
//        private string _selectedIFCOpt;

//        public string SelectedIFCOpt
//        {
//            get { return _selectedIFCOpt; }
//            set { _selectedIFCOpt = value; OnPropertyChanged(); }
//        }


//        private bool _ExportCurrentOnly;

//        public bool ExportCurrentOnly
//        {
//            get { return _ExportCurrentOnly; }
//            set { _ExportCurrentOnly = value; OnPropertyChanged(); }
//        }
//        private bool _ExportCurrentView;

//        public bool ExportCurrentView
//        {
//            get { return _ExportCurrentView; }
//            set { _ExportCurrentView = value; OnPropertyChanged(); }
//        }
//        #endregion


//        #endregion

//        #region Constructor
//        public void Execute(UIApplication app)
//        {
//            try
//            {
//                nmodels = new Dictionary<IFCExportOptions, nwcModel>();
//                var uidoc = app.ActiveUIDocument;
//                var dc = uidoc.Document;
//                if (IFCLinkRvtLnks.savein == null)
//                {
//                    TaskDialog.Show("Error", "Please Select Model file path ");
//                    return;
//                }
//                DocumentSet docs = new DocumentSet();
//                int i = 0;
//                if (ExportCurrentOnly)
//                {
//                    using (Transaction trans = new Transaction(dc, "Export IFC"))
//                    {
//                        trans.Start();
//                        View3D ifcview3d = null;
//                        if (IsIFCView)
//                        {
//                            ExportCurrentView = false;
//                            ifcview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name.ToUpper().Contains("IFC")) as View3D;
//                            if (ifcview3d == null)
//                            {
//                                TaskDialog.Show("Error IFC view Founding", $"there is no 3dview with IFC in file {dc.Title}.");
//                                return;
//                            }
//                        }
//                        else if (ExportCurrentView)
//                        {
//                            IsIFCView = false;
//                            if (dc.ActiveView is View3D)
//                            {
//                                ifcview3d = dc.ActiveView as View3D;

//                            }
//                            else
//                            {
//                                TaskDialog.Show("View Error", "Please Use Current view as 3D View");
//                                return;
//                            }
//                        }
//                        else
//                        {
//                            if (ifcview3d == null)
//                            {

//                                var ifcview3dTemp = new FilteredElementCollector(dc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
//                                ifcview3d = Autodesk.Revit.DB.View3D.CreateIsometric(dc, ifcview3dTemp.Id);
//                                ifcview3d.Discipline = ViewDiscipline.Coordination;
//                                ifcview3d.Name = "IFCExport";
//                            }
//                        }
//                        trans.Commit();

//                        using (Transaction tr = new Transaction(dc, "Unload Overlay Links"))
//                        {
//                            tr.Start();
//                            if (!ExportLinks)
//                            {
//                                var rvtLinkTypes = new FilteredElementCollector(dc)
//                                    .OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();
//                                foreach (var revitLinkType in rvtLinkTypes)
//                                {
//                                    if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                    {
//                                        revitLinkType.UnloadLocally(null);
//                                    }
//                                }
//                            }
//                            tr.Commit();
//                        }

//                        var exportOptions = ExportIFCSettings(dc, ifcview3d as View3D);

//                        trans.Start();

//                        exportOptions.FilterViewId = ifcview3d.Id;
//                        trans.Commit();

//                        var name = $"{dc.Title}";
//                        while (name.Contains("_detached"))
//                        {
//                            name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                        }

//                        var plocs = dc.ProjectLocations;
//                        if (plocs.Size > 1 && ExportSites)
//                        {

//                            int pi = 0;
//                            foreach (ProjectLocation plc in plocs)
//                            {
//                                exportOptions.AddOption("SelectedSite", plc.Name);
//                                exportOptions.AddOption("SitePlacement", pi.ToString());
//                                trans.Start();
//                                dc.ActiveProjectLocation = plc;
//                                trans.Commit();
//                                trans.Start();
//                                dc.Export(IFCLinkRvtLnks.savein, name + $"_{plc.Name}.ifc", exportOptions);
//                                trans.Commit();
//                                i++;
//                            }
//                            pi++;
//                        }
//                        else
//                        {
//                            trans.Start();
//                            dc.Export(IFCLinkRvtLnks.savein, name + ".ifc", exportOptions);
//                            trans.Commit();
//                            i++;
//                        }

//                    }
//                }
//                else
//                {
//                    foreach (var file in IFCAddLinksPathes.HandlerInstance.SelectedFiles)
//                    {

//                        var oopt = new OpenOptions();
//                        oopt.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
//                        oopt.Audit = false;

//                        var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);
//                        var doc = app.Application.OpenDocumentFile(mp, oopt);
//                        using (Transaction trans = new Transaction(doc, "Export IFC"))
//                        {
//                            trans.Start();
//                            View3D ifcview3d = null;
//                            if (IsIFCView)
//                            {
//                                ifcview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name.ToUpper().Contains("IFC")) as View3D;
//                                if (ifcview3d == null)
//                                {
//                                    TaskDialog.Show("Error IFC view Founding", $"there is no 3dview with IFC in file {doc.Title} and there is no exported file we will continue for other files.");
//                                    continue;
//                                }
//                            }
//                            else
//                            {
//                                if (ifcview3d == null)
//                                {
//                                    ifcview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name == "IFCTempExport") as View3D;
//                                    if (ifcview3d == null)
//                                    {
//                                        var ifcview3dTemp = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
//                                        ifcview3d = Autodesk.Revit.DB.View3D.CreateIsometric(doc, ifcview3dTemp.Id);
//                                        ifcview3d.Discipline = ViewDiscipline.Coordination;
//                                        ifcview3d.Name = "IFCTempExport";
//                                    }

//                                }
//                            }
//                            trans.Commit();

//                            using (Transaction tr = new Transaction(doc, "Unload Overlay Links"))
//                            {
//                                tr.Start();
//                                if (!ExportLinks)
//                                {
//                                    var rvtLinkTypes = new FilteredElementCollector(doc)
//                                        .OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();
//                                    foreach (var revitLinkType in rvtLinkTypes)
//                                    {
//                                        if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                        {
//                                            revitLinkType.UnloadLocally(null);
//                                        }
//                                    }
//                                }
//                                tr.Commit();
//                            }

//                            var exportOptions = ExportIFCSettings(doc, ifcview3d as View3D);

//                            trans.Start();

//                            exportOptions.FilterViewId = ifcview3d.Id;
//                            trans.Commit();

//                            var name = $"{doc.Title}";
//                            while (name.Contains("_detached"))
//                            {
//                                name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                            }

//                            var plocs = doc.ProjectLocations;
//                            if (plocs.Size > 1 && ExportSites)
//                            {

//                                int pi = 0;
//                                foreach (ProjectLocation plc in plocs)
//                                {
//                                    exportOptions.AddOption("SelectedSite", plc.Name);
//                                    exportOptions.AddOption("SitePlacement", pi.ToString());
//                                    trans.Start();
//                                    doc.ActiveProjectLocation = plc;
//                                    trans.Commit();
//                                    trans.Start();
//                                    doc.Export(IFCLinkRvtLnks.savein, name + $"_{plc.Name}.ifc", exportOptions);
//                                    trans.Commit();
//                                    i++;
//                                }
//                                pi++;
//                            }
//                            else
//                            {
//                                name = name + ".ifc";
//                                trans.Start();
//                                doc.Export(IFCLinkRvtLnks.savein, name + ".ifc", exportOptions);
//                                trans.Commit();
//                                i++;
//                            }


//                        }



//                        doc.Close(false);
//                        doc.Dispose();

//                    }

//                }
//                TaskDialog.Show("Success", $"there are {i} exported successfuly");


//            }
//            catch (Exception e)
//            {

//                TaskDialog.Show("error", e.Message);
//            }







//        }

//        #endregion

//        #region Methods

//        public IFCExportOptions ExportIFCSettings(Document dc, View3D ifcview3d)
//        {
//            IFCExportOptions ifcOpt = new IFCExportOptions();


//            ifcOpt.FilterViewId = ifcview3d.Id;


//            ifcOpt.AddOption("IFCVersion", "21");
//            ifcOpt.AddOption("ExchangeRequirement", "3");
//            ifcOpt.AddOption("IFCFileType", "0");
//            ifcOpt.AddOption("ActivePhaseId", ifcview3d.CreatedPhaseId.ToString());
//            ifcOpt.AddOption("SpaceBoundaries", "0");
//            ifcOpt.AddOption("SplitWallsAndColumns", false.ToString());
//            ifcOpt.AddOption("IncludeSteelElements", true.ToString());
//            ifcOpt.AddOption("Export2DElements", false.ToString());
//            ifcOpt.AddOption("ExportLinkedFiles", "2");
//            ifcOpt.AddOption("VisibleElementsOfCurrentView", false.ToString());
//            ifcOpt.AddOption("ExportRoomsInView", false.ToString());
//            ifcOpt.AddOption("ExportInternalRevitPropertySets", true.ToString());
//            ifcOpt.AddOption("ExportIFCCommonPropertySets", true.ToString());
//            ifcOpt.AddOption("ExportBaseQuantities", true.ToString());
//            ifcOpt.AddOption("ExportMaterialPsets", false.ToString());
//            ifcOpt.AddOption("ExportSchedulesAsPsets", false.ToString());
//            ifcOpt.AddOption("ExportSpecificSchedules", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedPsets", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedPsetsFileName", "C:\\ProgramData\\Autodesk\\ApplicationPlugins\\IFC 2024.bundle\\Contents\\2024\\DefaultUserDefinedParameterSets.txt");
//            ifcOpt.AddOption("ExportUserDefinedParameterMapping", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedParameterMappingFileName", "");
//            ifcOpt.AddOption("TessellationLevelOfDetail", "0.5");
//            ifcOpt.AddOption("ExportPartsAsBuildingElements", false.ToString());
//            ifcOpt.AddOption("ExportSolidModelRep", false.ToString());
//            ifcOpt.AddOption("UseActiveViewGeometry", true.ToString());
//            ifcOpt.AddOption("UseFamilyAndTypeNameForReference", false.ToString());
//            ifcOpt.AddOption("Use2DRoomBoundaryForVolume", false.ToString());
//            ifcOpt.AddOption("IncludeSiteElevation", true.ToString());
//            ifcOpt.AddOption("StoreIFCGUID", false.ToString());
//            ifcOpt.AddOption("ExportBoundingBox", false.ToString());
//            ifcOpt.AddOption("UseOnlyTriangulation", false.ToString());
//            ifcOpt.AddOption("UseTypeNameOnlyForIfcType", false.ToString());
//            ifcOpt.AddOption("UseVisibleRevitNameAsEntityName", false.ToString());
//            return ifcOpt;
//        }


//        #endregion



//        #region Helper Methos
//        public static ExternalEvent HandlerEvent = null;
//        public static IFCLinkRvtLnks HandlerInstance = null;
//        public string GetName()
//        {
//            return "Rvt Event";
//        }


//        public static void CreateEvent()
//        {
//            if (HandlerInstance == null)
//            {
//                HandlerInstance = new IFCLinkRvtLnks();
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



#region old logic


//using Autodesk.Revit.DB;
//using Autodesk.Revit.UI;
//using HESCOExporter.ViewModel;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Controls;

//namespace HESCOExporter.Model
//{
//    public class IFCLinkRvtLnks : ViewModelBase, IExternalEventHandler
//    {
//        #region Properties


//        #region Instance Properties

//        public static string savein;

//        public string Savein
//        {
//            get { return savein; }
//            set { savein = value; OnPropertyChanged(); }
//        }

//        public static Dictionary<IFCExportOptions, nwcModel> nmodels;

//        public Dictionary<IFCExportOptions, nwcModel> Nmodels
//        {
//            get { return nmodels; }
//            set { nmodels = value; }
//        }
//        private bool _isIFCView;

//        public bool IsIFCView
//        {
//            get { return _isIFCView; }
//            set { _isIFCView = value; OnPropertyChanged(); }
//        }
//        private bool _ExportSites;

//        public bool ExportSites
//        {
//            get { return _ExportSites; }
//            set { _ExportSites = value; OnPropertyChanged(); }
//        }
//        private bool _ExportLinks;

//        public bool ExportLinks
//        {
//            get { return _ExportLinks; }
//            set { _ExportLinks = value; OnPropertyChanged(); }
//        }
//        private string _selectedIFCOpt;

//        public string SelectedIFCOpt
//        {
//            get { return _selectedIFCOpt; }
//            set { _selectedIFCOpt = value; OnPropertyChanged(); }
//        }
//        private string _splitter;

//        public string Splitter
//        {
//            get { return _splitter; }
//            set { _splitter = value; OnPropertyChanged(); }
//        }
//        private int _divison;

//        public int Division
//        {
//            get { return _divison; }
//            set { _divison = value; OnPropertyChanged(); }
//        }
//        private bool _ExportCurrentOnly;

//        public bool ExportCurrentOnly
//        {
//            get { return _ExportCurrentOnly; }
//            set { _ExportCurrentOnly = value; OnPropertyChanged(); }
//        }
//        private bool _ExportCurrentView;

//        public bool ExportCurrentView
//        {
//            get { return _ExportCurrentView; }
//            set { _ExportCurrentView = value; OnPropertyChanged(); }
//        }
//        #endregion


//        #endregion

//        #region Constructor
//        public void Execute(UIApplication app)
//        {
//            try
//            {
//                nmodels = new Dictionary<IFCExportOptions, nwcModel>();
//                var uidoc = app.ActiveUIDocument;
//                var dc = uidoc.Document;
//                if (IFCLinkRvtLnks.savein == null)
//                {
//                    TaskDialog.Show("Error", "Please Select Model file path ");
//                    return;
//                }
//                DocumentSet docs = new DocumentSet();
//                int i = 0;
//                if (ExportCurrentOnly)
//                {
//                    using (Transaction trans = new Transaction(dc, "Export IFC"))
//                    {
//                        trans.Start();
//                        View3D ifcview3d = null;
//                        if (IsIFCView)
//                        {
//                            ExportCurrentView = false;
//                            ifcview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name.ToUpper().Contains("IFC")) as View3D;
//                            if (ifcview3d == null)
//                            {
//                                TaskDialog.Show("Error IFC view Founding", $"there is no 3dview with IFC in file {dc.Title}.");
//                                return;
//                            }
//                        }
//                        else if (ExportCurrentView)
//                        {
//                            IsIFCView = false;
//                            if (dc.ActiveView is View3D)
//                            {
//                                ifcview3d = dc.ActiveView as View3D;

//                            }
//                            else
//                            {
//                                TaskDialog.Show("View Error", "Please Use Current view as 3D View");
//                                return;
//                            }
//                        }
//                        else
//                        {
//                            if (ifcview3d == null)
//                            {

//                                var ifcview3dTemp = new FilteredElementCollector(dc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
//                                ifcview3d = Autodesk.Revit.DB.View3D.CreateIsometric(dc, ifcview3dTemp.Id);
//                                ifcview3d.Discipline = ViewDiscipline.Coordination;
//                                ifcview3d.Name = "IFCExport";
//                            }
//                        }
//                        trans.Commit();

//                        using (Transaction tr = new Transaction(dc, "Unload Overlay Links"))
//                        {
//                            tr.Start();
//                            if (!ExportLinks)
//                            {
//                                var rvtLinkTypes = new FilteredElementCollector(dc)
//                                    .OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();
//                                foreach (var revitLinkType in rvtLinkTypes)
//                                {
//                                    if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                    {
//                                        revitLinkType.UnloadLocally(null);
//                                    }
//                                }
//                            }
//                            tr.Commit();
//                        }

//                        var exportOptions = ExportIFCSettings(dc, ifcview3d as View3D);

//                        trans.Start();

//                        exportOptions.FilterViewId = ifcview3d.Id;
//                        trans.Commit();

//                        var name = $"{dc.Title}";
//                        while (name.Contains("_detached"))
//                        {
//                            name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                        }

//                        var plocs = dc.ProjectLocations;
//                        if (plocs.Size > 1 && ExportSites)
//                        {

//                            int pi = 0;
//                            foreach (ProjectLocation plc in plocs)
//                            {
//                                exportOptions.AddOption("SelectedSite", plc.Name);
//                                exportOptions.AddOption("SitePlacement", pi.ToString());
//                                var divisons = name.Split(Splitter.ToCharArray());

//                                for (int ii = 0; ii < divisons.Length; ii++)
//                                {
//                                    if (ii == 0 && divisons.Count() != 1)
//                                        name = divisons[ii] + Splitter;
//                                    else if (ii == Division)
//                                        name += plc.Name + Splitter;
//                                    else if (ii == divisons.Length)
//                                        name += divisons[ii];
//                                    else
//                                        name += divisons[ii] + Splitter;
//                                }
//                                trans.Start();
//                                dc.ActiveProjectLocation = plc;
//                                trans.Commit();
//                                name = name + ".ifc";
//                                trans.Start();
//                                dc.Export(IFCLinkRvtLnks.savein, name, exportOptions);
//                                trans.Commit();
//                                i++;
//                            }
//                            pi++;
//                        }
//                        else
//                        {
//                            name = name + ".ifc";
//                            trans.Start();
//                            dc.Export(IFCLinkRvtLnks.savein, name, exportOptions);
//                            trans.Commit();
//                            i++;
//                        }

//                    }
//                }
//                else
//                {
//                    foreach (var file in IFCAddLinksPathes.HandlerInstance.SelectedFiles)
//                    {

//                        var oopt = new OpenOptions();
//                        oopt.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
//                        oopt.Audit = false;

//                        var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);
//                        var doc = app.Application.OpenDocumentFile(mp, oopt);
//                        using (Transaction trans = new Transaction(doc, "Export IFC"))
//                        {
//                            trans.Start();
//                            View3D ifcview3d = null;
//                            if (IsIFCView)
//                            {
//                                ifcview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name.ToUpper().Contains("IFC")) as View3D;
//                                if (ifcview3d == null)
//                                {
//                                    TaskDialog.Show("Error IFC view Founding", $"there is no 3dview with IFC in file {doc.Title} and there is no exported file we will continue for other files.");
//                                    continue;
//                                }
//                            }
//                            else
//                            {
//                                if (ifcview3d == null)
//                                {
//                                    ifcview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && v.IsTemplate == false).FirstOrDefault(v => v.Name == "IFCTempExport") as View3D;
//                                    if (ifcview3d == null)
//                                    {
//                                        var ifcview3dTemp = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
//                                        ifcview3d = Autodesk.Revit.DB.View3D.CreateIsometric(doc, ifcview3dTemp.Id);
//                                        ifcview3d.Discipline = ViewDiscipline.Coordination;
//                                        ifcview3d.Name = "IFCTempExport";
//                                    }

//                                }
//                            }
//                            trans.Commit();

//                            using (Transaction tr = new Transaction(doc, "Unload Overlay Links"))
//                            {
//                                tr.Start();
//                                if (!ExportLinks)
//                                {
//                                    var rvtLinkTypes = new FilteredElementCollector(doc)
//                                        .OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();
//                                    foreach (var revitLinkType in rvtLinkTypes)
//                                    {
//                                        if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                        {
//                                            revitLinkType.UnloadLocally(null);
//                                        }
//                                    }
//                                }
//                                tr.Commit();
//                            }

//                            var exportOptions = ExportIFCSettings(doc, ifcview3d as View3D);

//                            trans.Start();

//                            exportOptions.FilterViewId = ifcview3d.Id;
//                            trans.Commit();

//                            var name = $"{doc.Title}";
//                            while (name.Contains("_detached"))
//                            {
//                                name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                            }

//                            var plocs = doc.ProjectLocations;
//                            if (plocs.Size > 1 && ExportSites)
//                            {

//                                int pi = 0;
//                                foreach (ProjectLocation plc in plocs)
//                                {
//                                    exportOptions.AddOption("SelectedSite", plc.Name);
//                                    exportOptions.AddOption("SitePlacement", pi.ToString());
//                                    var divisons = name.Split(Splitter.ToCharArray());

//                                    for (int ii = 0; ii < divisons.Length; ii++)
//                                    {
//                                        if (ii == 0 && divisons.Length != 1)
//                                            name = divisons[ii] + Splitter;
//                                        else if (ii == Division)
//                                            name += plc.Name + Splitter;
//                                        else if (ii == divisons.Length)
//                                            name += divisons[ii];
//                                        else
//                                            name += divisons[ii] + Splitter;
//                                    }
//                                    trans.Start();
//                                    doc.ActiveProjectLocation = plc;
//                                    trans.Commit();
//                                    name = name + ".ifc";
//                                    trans.Start();
//                                    doc.Export(IFCLinkRvtLnks.savein, name, exportOptions);
//                                    trans.Commit();
//                                    i++;
//                                }
//                                pi++;
//                            }
//                            else
//                            {
//                                name = name + ".ifc";
//                                trans.Start();
//                                doc.Export(IFCLinkRvtLnks.savein, name, exportOptions);
//                                trans.Commit();
//                                i++;
//                            }


//                        }



//                        doc.Close(false);
//                        doc.Dispose();

//                    }

//                }
//                TaskDialog.Show("Success", $"there are {i} exported successfuly");


//            }
//            catch (Exception e)
//            {

//                TaskDialog.Show("error", e.Message);
//            }







//        }

//        #endregion

//        #region Methods

//        public IFCExportOptions ExportIFCSettings(Document dc, View3D ifcview3d)
//        {
//            IFCExportOptions ifcOpt = new IFCExportOptions();


//            ifcOpt.FilterViewId = ifcview3d.Id;


//            ifcOpt.AddOption("IFCVersion", "21");
//            ifcOpt.AddOption("ExchangeRequirement", "3");
//            ifcOpt.AddOption("IFCFileType", "0");
//            ifcOpt.AddOption("ActivePhaseId", ifcview3d.CreatedPhaseId.ToString());
//            ifcOpt.AddOption("SpaceBoundaries", "0");
//            ifcOpt.AddOption("SplitWallsAndColumns", false.ToString());
//            ifcOpt.AddOption("IncludeSteelElements", true.ToString());
//            ifcOpt.AddOption("Export2DElements", false.ToString());
//            ifcOpt.AddOption("ExportLinkedFiles", "2");
//            ifcOpt.AddOption("VisibleElementsOfCurrentView", false.ToString());
//            ifcOpt.AddOption("ExportRoomsInView", false.ToString());
//            ifcOpt.AddOption("ExportInternalRevitPropertySets", true.ToString());
//            ifcOpt.AddOption("ExportIFCCommonPropertySets", true.ToString());
//            ifcOpt.AddOption("ExportBaseQuantities", true.ToString());
//            ifcOpt.AddOption("ExportMaterialPsets", false.ToString());
//            ifcOpt.AddOption("ExportSchedulesAsPsets", false.ToString());
//            ifcOpt.AddOption("ExportSpecificSchedules", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedPsets", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedPsetsFileName", "C:\\ProgramData\\Autodesk\\ApplicationPlugins\\IFC 2024.bundle\\Contents\\2024\\DefaultUserDefinedParameterSets.txt");
//            ifcOpt.AddOption("ExportUserDefinedParameterMapping", false.ToString());
//            ifcOpt.AddOption("ExportUserDefinedParameterMappingFileName", "");
//            ifcOpt.AddOption("TessellationLevelOfDetail", "0.5");
//            ifcOpt.AddOption("ExportPartsAsBuildingElements", false.ToString());
//            ifcOpt.AddOption("ExportSolidModelRep", false.ToString());
//            ifcOpt.AddOption("UseActiveViewGeometry", true.ToString());
//            ifcOpt.AddOption("UseFamilyAndTypeNameForReference", false.ToString());
//            ifcOpt.AddOption("Use2DRoomBoundaryForVolume", false.ToString());
//            ifcOpt.AddOption("IncludeSiteElevation", true.ToString());
//            ifcOpt.AddOption("StoreIFCGUID", false.ToString());
//            ifcOpt.AddOption("ExportBoundingBox", false.ToString());
//            ifcOpt.AddOption("UseOnlyTriangulation", false.ToString());
//            ifcOpt.AddOption("UseTypeNameOnlyForIfcType", false.ToString());
//            ifcOpt.AddOption("UseVisibleRevitNameAsEntityName", false.ToString());
//            return ifcOpt;
//        }


//        #endregion



//        #region Helper Methos
//        public static ExternalEvent HandlerEvent = null;
//        public static IFCLinkRvtLnks HandlerInstance = null;
//        public string GetName()
//        {
//            return "Rvt Event";
//        }


//        public static void CreateEvent()
//        {
//            if (HandlerInstance == null)
//            {
//                HandlerInstance = new IFCLinkRvtLnks();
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
#endregion
