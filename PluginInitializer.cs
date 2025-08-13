using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HESCOExporter.Model;
using HESCOExporter.ViewModel;
using System.Collections.ObjectModel;

namespace HESCOExporter
{
    [TransactionAttribute(TransactionMode.Manual)]
    public class PluginInitializer : IExternalCommand
    {
        HESCOExporter.ViewModel.ViewModel _rvm = null;
        public static Document doc;
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var uidoc = commandData.Application.ActiveUIDocument;
            doc = uidoc.Document;
            OpenModelPath.CreateEvent();
            DWFAddLinksPathes.CreateEvent();
            DWFLinkRvtLnks.CreateEvent();
            NWCAddLinksPathes.CreateEvent();
            NWCLinkRvtLnks.CreateEvent();
            IFCAddLinksPathes.CreateEvent();
            IFCLinkRvtLnks.CreateEvent();
            BatchExportAddModels.CreateEvent(); 
            BatchExportModels.CreateEvent();
            LLAddLinksPathes.CreateEvent();
            LLLinkRvtLnks.CreateEvent();
            UnloadRvtLnks.CreateEvent();
            ReloadRvtLnks.CreateEvent();
            SLinkRvtLnks.CreateEvent();
            SAddLinksPathes.CreateEvent();
     
            var views = new FilteredElementCollector(doc).WhereElementIsNotElementType().OfCategory(BuiltInCategory.OST_Views).Cast<Autodesk.Revit.DB.View>().Where(v=> (v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.Section || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.ThreeD) && !v.IsTemplate && v.CanBePrinted ).ToList();
            var viewSheets = new FilteredElementCollector(doc).WhereElementIsNotElementType().OfCategory(BuiltInCategory.OST_Sheets).Cast<Autodesk.Revit.DB.ViewSheet>().Where(v => v.ViewType == ViewType.DrawingSheet  && !v.IsTemplate && v.CanBePrinted).ToList();
            DWFLinkRvtLnks.HandlerInstance.ViewModels = new ObservableCollection<viewModel>(); 
            DWFLinkRvtLnks.HandlerInstance.SheetModels = new ObservableCollection<sheetModel>();

            foreach (Autodesk.Revit.DB.View v in views)
            {
                var vm = new viewModel() { isSelected=false,View=v};   
                DWFLinkRvtLnks.HandlerInstance.ViewModels.Add(vm);
            }
            foreach (Autodesk.Revit.DB.ViewSheet v in viewSheets)
            {
                var vs = new sheetModel() { isSelected = false, viewSheet = v };
                DWFLinkRvtLnks.HandlerInstance.SheetModels.Add(vs);
            }
            _rvm = new HESCOExporter.ViewModel.ViewModel();
            _rvm.window.Show();
            return Result.Succeeded;
        }


    }
}
