using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HESCOExporter.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace HESCOExporter.Model
{
    public class NWCLinkRvtLnks : ViewModelBase, IExternalEventHandler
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
        private bool _isNavisView;

        public bool IsNavisView
        {
            get { return _isNavisView; }
            set { _isNavisView = value; OnPropertyChanged(); }
        }
        private bool _exportLinks;

        public bool exportLinks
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



        private bool _ExportCurrentOnly;

        public bool ExportCurrentOnly
        {
            get { return _ExportCurrentOnly; }
            set { _ExportCurrentOnly = value; OnPropertyChanged(); }
        }
        private bool _ExportCurrentView;

        public bool ExportCurrentView
        {
            get { return _ExportCurrentView; }
            set { _ExportCurrentView = value; OnPropertyChanged(); }
        }

        private bool isAudit;

        public bool IsAudit
        {
            get { return isAudit; }
            set { isAudit = value; OnPropertyChanged(); }
        }

        #endregion


        #endregion

        #region Constructor
        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app.ActiveUIDocument;
                var dc = uidoc.Document;
                DocumentSet docs = new DocumentSet();
                if (OptionalFunctionalityUtils.IsNavisworksExporterAvailable())
                {
                    if (NWCLinkRvtLnks.savein == null)
                    {
                        TaskDialog.Show("Error", "Please Select save in Model Directory");
                        return;
                    }



                }
                else
                {
                    TaskDialog.Show("Error", "Please check installing navisworks exporter");
                    return;
                }
                int i = 0;  
                if (ExportCurrentOnly)
                {
                    exportSingleFile(dc);
                    
                    i++;
                }
                else if (!ExportCurrentOnly && NWCAddLinksPathes.HandlerInstance?.SelectedFiles?.Count > 0)
                {
                    // Check if the save path is selected

                    foreach (var file in NWCAddLinksPathes.HandlerInstance.SelectedFiles)
                    {

                        var oopt = new OpenOptions();
                        oopt.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
                        oopt.Audit = true;

                        var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);
                        
                        var doc = app.Application.OpenDocumentFile(mp, oopt);
                        if (!doc.IsDetached)
                        {
                            doc.Close(false);
                            continue;
                        }
                        UnloadOverlayLinks(doc);
                        if (!doc.IsLinked)
                        {
                            using (Transaction trans = new Transaction(doc, "Export NWC"))
                            {
                                trans.Start();
                                var nview3d = getNavisView(doc);

                                //var nview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && !v.IsTemplate).FirstOrDefault(v => v.Name.ToUpper().Contains("NAVIS"));
                                //if (nview3d == null)
                                //{
                                //    var nview3dTemp = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault(v => v.Name.ToUpper().Contains(""));
                                //    if (nview3dTemp == null)
                                //    {
                                //        TaskDialog.Show("Error", "There is no Navisworks view Template to assign.");
                                //        return;
                                //    }

                                //    nview3d = Autodesk.Revit.DB.View3D.CreateIsometric(doc, nview3dTemp.Id);
                                //    nview3d.Name = "Navis3D";



                                //}
                                trans.Commit();
                                NavisworksExportOptions exportOptions = new NavisworksExportOptions();
                                if (IsNavisView)
                                {
                                    exportOptions = ExportNWCSettings(exportLinks, nview3d as View3D);
                                }
                                else if (!IsNavisView)
                                {
                                    exportOptions = ExportNWCSettings(exportLinks);
                                }
                                // Check if the save path is selected
                                if (NWCLinkRvtLnks.savein == null)
                                {
                                    TaskDialog.Show("Error", "Please Select Model file path ");
                                    return;
                                }

                                if (OptionalFunctionalityUtils.IsNavisworksExporterAvailable())
                                {
                                    if (NWCLinkRvtLnks.savein == null)
                                    {
                                        TaskDialog.Show("Error", "Please Select Model file path ");
                                        return;
                                    }

                                    i = exportMutliLocs(doc, trans,exportOptions,i);

                                }
                                else
                                {
                                    TaskDialog.Show("Error", "Please check installing navisworks exporter");
                                    return;
                                }

                                doc.Close(false);

                            }

                        }



                    }

                }
                else
                {
                    TaskDialog.Show("Failed", $"You must Select Single Mode Export Current Only or Add Files for Multi Mode Export");
                    return;
                }
                TaskDialog.Show("Success", $"there are {i} exported successfuly");


            }
            catch (Exception e)
            {

                TaskDialog.Show("error", e.Message);
            }







        }

        #endregion
        private void UnloadOverlayLinks(Document doc)
        {
            // Collect all RevitLinkType elements (linked model types)
            FilteredElementCollector linkTypeCollector = new FilteredElementCollector(doc)
                .OfClass(typeof(RevitLinkType))
                .WhereElementIsElementType(); // Collect the RevitLinkType elements

            // If the ExportLinks condition is true, ensure all links are loaded
            if (exportLinks)
            {
                foreach (RevitLinkType linkType in linkTypeCollector)
                {
                    // Check if the link is currently not loaded
                    if (linkType.IsNotLoadedIntoMultipleOpenDocuments())
                    {
                        // Reload the link (load the link if it is not loaded)
                        linkType.Reload();
                    }
                }
            }
            // If the ExportLinks condition is false, ensure all links are unloaded
            else
            {
                foreach (RevitLinkType linkType in linkTypeCollector)
                {
                    if (!linkType.IsNestedLink)
                    {
                        linkType.Unload(null);
                    }
                    // Check if the link is currently loaded

                    // Unload the link


                }
            }


        }

        #region Methods

        public NavisworksExportOptions ExportNWCSettings(bool exportLinks, View3D Navis3D = null)
        {

            NavisworksExportOptions exportOptions = new NavisworksExportOptions();
            exportOptions.FacetingFactor = 3;
            exportOptions.ConvertLinkedCADFormats = false;
            exportOptions.Parameters = NavisworksParameters.All;
            exportOptions.ConvertElementProperties = true;
            exportOptions.ExportRoomGeometry = false;
            exportOptions.ExportUrls = false;
            exportOptions.ExportLinks = exportLinks;
            exportOptions.DivideFileIntoLevels = false;
            exportOptions.Coordinates = NavisworksCoordinates.Shared;
            exportOptions.ExportRoomAsAttribute = false;

            if (Navis3D == null)
            {

                exportOptions.ExportScope = NavisworksExportScope.Model;

            }
            else
            {
                using (Transaction tr = new Transaction(Navis3D.Document, "Hide Categories"))
                {
                    tr.Start();
                    var cats = Navis3D.Document.Settings.Categories;
    
                    foreach (Category cat in cats)
                    {
                        if (cat.IsVisibleInUI && !cat.IsReadOnly && Navis3D.CanCategoryBeHidden(cat.Id) && cat.CategoryType == CategoryType.Annotation)
                        {

                            if (cat.get_Visible(Navis3D))
                            {
                                cat.set_Visible(Navis3D,false);

                            }


                            
                        }


                    }

                    tr.Commit();
                }
                exportOptions.ExportScope = NavisworksExportScope.View;
                exportOptions.ViewId = Navis3D.Id;

            }
            exportOptions.FindMissingMaterials = false;
            exportOptions.ExportParts = false;
            exportOptions.ConvertLights = false;
            exportOptions.ExportRoomAsAttribute = false;
            return exportOptions;
        }
        public void exportSingleFile(Document dc)
        {

            View3D nview3d = null;
            if (!dc.IsLinked)
            {
                UnloadOverlayLinks(dc);

                using (Transaction trans = new Transaction(dc, "Export NWC"))
                {
                    trans.Start();
                    if (ExportCurrentView)
                    {
                        if (dc.ActiveView is View3D)
                        {
                            nview3d = dc.ActiveView as View3D;

                        }
                    }
                    else
                    {
                        nview3d = getNavisView(dc); 
                    }

                    trans.Commit();

                    NavisworksExportOptions exportOptions = new NavisworksExportOptions();
                    if (IsNavisView || ExportCurrentView)
                    {
                        exportOptions = ExportNWCSettings(exportLinks, nview3d as View3D);
                    }
                    else if (!IsNavisView)
                    {
                        exportOptions = ExportNWCSettings(exportLinks,null);
                    }

                    dc.Export(NWCLinkRvtLnks.savein, dc.Title, exportOptions);




                }
            }
        }
        public View3D getNavisView(Document dc)
        {
            var nview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().FirstOrDefault(v => !v.IsTemplate && v.Name.ToUpper().Contains("NAVIS")) as View3D;
            if (nview3d == null)
            {
                nview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && !v.IsTemplate).FirstOrDefault(v => v.Name == "Navis3D") as View3D;
                if (nview3d == null)
                {
                    var nview3dTemp = new FilteredElementCollector(dc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
                    if (nview3dTemp == null)
                        TaskDialog.Show("Error", "There is no Navisworks view Template to assign.");
                    nview3d = Autodesk.Revit.DB.View3D.CreateIsometric(dc, nview3dTemp.Id);
                    nview3d.Name = "Navis3D";
                    nview3d.DetailLevel = ViewDetailLevel.Fine;
                    nview3d.DisplayStyle = DisplayStyle.Shading;
                }

            }
            return nview3d;
        }
        public int exportMutliLocs(Document doc, Transaction trans ,NavisworksExportOptions exportOptions , int i)
        {
              
            var name = $"{doc.Title}";
            while (name.Contains("_detached"))
            {
                name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
            }


            var plocs = doc.ProjectLocations;
            if (plocs != null && ExportSites)
            {
                foreach (ProjectLocation plc in plocs)
                {
                    trans.Start();
                    doc.ActiveProjectLocation = plc;
                    trans.Commit();

                    doc.Export(NWCLinkRvtLnks.savein, name + $"_{plc.Name}.nwc", exportOptions);
                    i++;
                }
            }
            else
            {
                doc.Export(NWCLinkRvtLnks.savein, name + ".nwc", exportOptions);
                i++;
            }
            return i;   
        }
        #endregion



        #region Helper Methos
        public static ExternalEvent HandlerEvent = null;
        public static NWCLinkRvtLnks HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new NWCLinkRvtLnks();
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


#region Old Logic
//using Autodesk.Revit.DB;
//using Autodesk.Revit.UI;
//using HESCOExporter.ViewModel;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HESCOExporter.Model
//{
//    public class NWCLinkRvtLnks : ViewModelBase, IExternalEventHandler
//    {
//        #region Properties


//        #region Instance Properties

//        public static string savein;

//        public string Savein
//        {
//            get { return savein; }
//            set { savein = value; OnPropertyChanged(); }
//        }

//        public static Dictionary<NavisworksExportOptions, nwcModel> nmodels;

//        public Dictionary<NavisworksExportOptions, nwcModel> Nmodels
//        {
//            get { return nmodels; }
//            set { nmodels = value; }
//        }
//        private bool _isNavisView;

//        public bool IsNavisView
//        {
//            get { return _isNavisView; }
//            set { _isNavisView = value; OnPropertyChanged(); }
//        }
//        private bool _exportLinks;

//        public bool exportLinks
//        {
//            get { return _exportLinks; }
//            set { _exportLinks = value; OnPropertyChanged(); }
//        }

//        private bool _exportSites;

//        public bool ExportSites
//        {
//            get { return _exportSites; }
//            set { _exportSites = value; OnPropertyChanged(); }
//        }


//        private int _divison;

//        public int Division
//        {
//            get { return _divison; }
//            set { _divison = value; OnPropertyChanged(); }
//        }




//        private string _splitter;

//        public string Splitter
//        {
//            get { return _splitter; }
//            set { _splitter = value; OnPropertyChanged(); }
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
//                var uidoc = app.ActiveUIDocument;
//                var dc = uidoc.Document;
//                DocumentSet docs = new DocumentSet();
//                int i = 0;
//                if (ExportCurrentOnly)
//                {

//                    View3D nview3d = null;
//                    if (!dc.IsLinked)
//                    {
//                        using (Transaction trans = new Transaction(dc, "Export NWC"))
//                        {
//                            trans.Start();
//                            if (ExportCurrentView)
//                            {
//                                if (dc.ActiveView is View3D)
//                                {
//                                    nview3d = dc.ActiveView as View3D;

//                                }
//                            }
//                            else
//                            {
//                                nview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && !v.IsTemplate).FirstOrDefault(v => v.Name.ToUpper().Contains("NAVIS")) as View3D;
//                                if (nview3d == null)
//                                {
//                                    nview3d = new FilteredElementCollector(dc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && !v.IsTemplate).FirstOrDefault(v => v.Name == "Navis3D") as View3D;
//                                    if(nview3d == null)
//                                    {
//                                        var nview3dTemp = new FilteredElementCollector(dc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault();
//                                        if (nview3dTemp == null)
//                                            TaskDialog.Show("Error", "There is no Navisworks view Template to assign.");
//                                        nview3d = Autodesk.Revit.DB.View3D.CreateIsometric(dc, nview3dTemp.Id);
//                                        nview3d.Name = "Navis3D";
//                                    }

//                                }
//                            }

//                            trans.Commit();
//                            if (exportLinks)
//                            {
//                                var rvtLinkTypes = new FilteredElementCollector(dc).OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();

//                                foreach (var revitLinkType in rvtLinkTypes)
//                                {
//                                    if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                    {
//                                        revitLinkType.UnloadLocally(null);
//                                    }

//                                }
//                            }
//                            NavisworksExportOptions exportOptions = new NavisworksExportOptions();
//                            if (IsNavisView || ExportCurrentView)
//                            {
//                                exportOptions = ExportNWCSettings(exportLinks, nview3d as View3D);
//                            }
//                            else if (!IsNavisView)
//                            {
//                                exportOptions = ExportNWCSettings(exportLinks);
//                            }

//                            // Check if the save path is selected
//                            if (NWCLinkRvtLnks.savein == null)
//                            {
//                                TaskDialog.Show("Error", "Please Select Model file path ");
//                                return;
//                            }

//                            if (OptionalFunctionalityUtils.IsNavisworksExporterAvailable())
//                            {
//                                if (NWCLinkRvtLnks.savein == null)
//                                {
//                                    TaskDialog.Show("Error", "Please Select Model file path ");
//                                    return;
//                                }
//                                var name = $"{dc.Title}";
//                                while (name.Contains("_detached"))
//                                {
//                                    name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                                }


//                                var plocs = dc.ProjectLocations;
//                                if (plocs != null && ExportSites)
//                                {
//                                    var divisons = name.Split(Splitter.ToCharArray());
//                                    foreach (ProjectLocation plc in plocs)
//                                    {
//                                        for (int ii = 0; ii < divisons.Length; ii++)
//                                        {
//                                            if (ii == 0 && divisons.Length != 1)
//                                                name = divisons[ii] + Splitter;
//                                            else if (ii == Division)
//                                                name += plc.Name + Splitter;
//                                            else if (ii == divisons.Length)
//                                                name += divisons[ii];
//                                            else
//                                                name += divisons[ii] + Splitter;
//                                        }
//                                        trans.Start();
//                                        dc.ActiveProjectLocation = plc;
//                                        name = name + ".nwc";
//                                        trans.Commit();

//                                        dc.Export(NWCLinkRvtLnks.savein, name, exportOptions);
//                                        i++;
//                                    }
//                                }
//                                else
//                                {
//                                    name = name + ".nwc";
//                                    dc.Export(NWCLinkRvtLnks.savein, name, exportOptions);
//                                    i++;
//                                }


//                            }
//                            else
//                            {
//                                TaskDialog.Show("Error", "Please check installing navisworks exporter");
//                                return;
//                            }


//                        }
//                    }
//                }
//                else
//                {
//                    foreach (var file in NWCAddLinksPathes.HandlerInstance.SelectedFiles)
//                    {

//                        var oopt = new OpenOptions();
//                        oopt.DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets;
//                        oopt.Audit = true;

//                        var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);
//                        var doc = app.Application.OpenDocumentFile(mp, oopt);

//                        if (!doc.IsLinked)
//                        {
//                            using (Transaction trans = new Transaction(doc, "Export NWC"))
//                            {
//                                trans.Start();
//                                var nview3d = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Views).WhereElementIsNotElementType().Cast<Autodesk.Revit.DB.View>().Where(v => v.ViewType == ViewType.ThreeD && !v.IsTemplate).FirstOrDefault(v => v.Name.ToUpper().Contains("NAVIS"));
//                                if (nview3d == null)
//                                {

//                                    var nview3dTemp = new FilteredElementCollector(doc).OfClass(typeof(ViewFamilyType)).WhereElementIsElementType().Cast<Autodesk.Revit.DB.ViewFamilyType>().Where(v => v.ViewFamily == ViewFamily.ThreeDimensional).FirstOrDefault(v => v.Name.ToUpper().Contains(""));
//                                    if (nview3dTemp == null)
//                                    {
//                                        TaskDialog.Show("Error", "There is no Navisworks view Template to assign.");
//                                        return;
//                                    }

//                                    nview3d = Autodesk.Revit.DB.View3D.CreateIsometric(doc, nview3dTemp.Id);
//                                    nview3d.Name = "Navis3D";
//                                    var cats = nview3d.Document.Settings.Categories;



//                                }
//                                trans.Commit();
//                                if (exportLinks)
//                                {
//                                    var rvtLinkTypes = new FilteredElementCollector(doc).OfClass(typeof(RevitLinkType)).WhereElementIsNotElementType().Cast<RevitLinkType>().ToList();

//                                    foreach (var revitLinkType in rvtLinkTypes)
//                                    {
//                                        if (revitLinkType.AttachmentType == AttachmentType.Overlay)
//                                        {
//                                            revitLinkType.UnloadLocally(null);
//                                        }

//                                    }
//                                }
//                                NavisworksExportOptions exportOptions = new NavisworksExportOptions();
//                                if (IsNavisView)
//                                {
//                                    exportOptions = ExportNWCSettings(exportLinks, nview3d as View3D);
//                                }
//                                else if (!IsNavisView)
//                                {
//                                    exportOptions = ExportNWCSettings(exportLinks);
//                                }
//                                // Check if the save path is selected
//                                if (NWCLinkRvtLnks.savein == null)
//                                {
//                                    TaskDialog.Show("Error", "Please Select Model file path ");
//                                    return;
//                                }

//                                if (OptionalFunctionalityUtils.IsNavisworksExporterAvailable())
//                                {
//                                    if (NWCLinkRvtLnks.savein == null)
//                                    {
//                                        TaskDialog.Show("Error", "Please Select Model file path ");
//                                        return;
//                                    }
//                                    var name = $"{doc.Title}";
//                                    while (name.Contains("_detached"))
//                                    {
//                                        name = $"{name.Substring(0, name.LastIndexOf("_detached"))}";
//                                    }


//                                    var plocs = doc.ProjectLocations;
//                                    if (plocs != null && ExportSites)
//                                    {
//                                        var divisons = name.Split(Splitter.ToCharArray());
//                                        foreach (ProjectLocation plc in plocs)
//                                        {
//                                            for (int ii = 0; ii < divisons.Length; ii++)
//                                            {
//                                                if (ii == 0)
//                                                    name = divisons[ii] + Splitter;
//                                                else if (ii == Division)
//                                                    name += plc.Name + Splitter;
//                                                else if (ii == divisons.Length)
//                                                    name += divisons[ii];
//                                                else
//                                                    name += divisons[ii] + Splitter;
//                                            }
//                                            trans.Start();
//                                            doc.ActiveProjectLocation = plc;
//                                            trans.Commit();
//                                            name = name + ".nwc";
//                                            doc.Export(NWCLinkRvtLnks.savein, name, exportOptions);
//                                            i++;
//                                        }
//                                    }
//                                    else
//                                    {
//                                        name = name + ".nwc";
//                                        doc.Export(NWCLinkRvtLnks.savein, name, exportOptions);
//                                        i++;
//                                    }


//                                }
//                                else
//                                {
//                                    TaskDialog.Show("Error", "Please check installing navisworks exporter");
//                                    return;
//                                }

//                                doc.Close(false);

//                            }

//                        }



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

//        public NavisworksExportOptions ExportNWCSettings(bool exportLinks, View3D Navis3D = null)
//        {
//            NavisworksExportOptions exportOptions = new NavisworksExportOptions();
//            exportOptions.FacetingFactor = 10;
//            exportOptions.ConvertLinkedCADFormats = false;
//            exportOptions.Parameters = NavisworksParameters.All;
//            exportOptions.ConvertElementProperties = true;
//            exportOptions.ExportRoomGeometry = false;
//            exportOptions.ExportUrls = false;
//            exportOptions.ExportLinks = exportLinks;
//            exportOptions.DivideFileIntoLevels = false;
//            exportOptions.Coordinates = NavisworksCoordinates.Shared;
//            exportOptions.ExportRoomAsAttribute = false;

//            if (Navis3D == null)
//            {

//                exportOptions.ExportScope = NavisworksExportScope.Model;

//            }
//            else
//            {
//                using (Transaction tr = new Transaction(Navis3D.Document, "Hide Categories"))
//                {
//                    tr.Start();
//                    var cats = Navis3D.Document.Settings.Categories;
//                    var excludedLst = new List<string>()
//                                    {
//                                        "Annotation Crop Boundary" ,"Elevation Marks","Crop Boundaries"
//                                        , "Multi-Rebar Annotations", "Callout Heads", "Rebar Cover References"
//                                        , "Section Line","Section Marks","Render Regions","View Reference","Grid Heads","Rebar Set Toggle","Callout Boundary","Spot Elevation Symbols","Cameras"
//                                        ,"Level Heads","Viewports"

//                                    };
//                    foreach (Category cat in cats)
//                    {

//                        if (cat.Name == "Mass" || cat.Name == "Detail Items" || cat.Name == "Lines" || (cat.CategoryType == CategoryType.Annotation && Navis3D.CanCategoryBeHidden(cat.Id)))
//                        {
//                            if (cat.get_Visible(Navis3D))
//                            {
//                                cat.set_Visible(Navis3D, false);

//                            }


//                        }

//                    }

//                    tr.Commit();
//                }
//                exportOptions.ExportScope = NavisworksExportScope.View;
//                exportOptions.ViewId = Navis3D.Id;

//            }
//            exportOptions.FindMissingMaterials = false;
//            exportOptions.ExportParts = false;
//            exportOptions.ConvertLights = false;
//            exportOptions.ExportRoomAsAttribute = false;
//            return exportOptions;
//        }


//        #endregion



//        #region Helper Methos
//        public static ExternalEvent HandlerEvent = null;
//        public static NWCLinkRvtLnks HandlerInstance = null;
//        public string GetName()
//        {
//            return "Rvt Event";
//        }


//        public static void CreateEvent()
//        {
//            if (HandlerInstance == null)
//            {
//                HandlerInstance = new NWCLinkRvtLnks();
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


