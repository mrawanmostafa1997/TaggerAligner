using Autodesk.Revit.DB;
using HESCOExporter.Model;
using HESCOExporter.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Controls;

namespace HESCOExporter.ViewModel
{
    public class ViewModel : ViewModelBase
    {
        #region ModelProperties



        #region  Models

        private OpenModelPath _openModelPathExtEvtModel;
        public OpenModelPath OpenModelPathExtEvtModel
        {
            get { return _openModelPathExtEvtModel; }
            set { _openModelPathExtEvtModel = value; OnPropertyChanged(); }
        }
        private DWFAddLinksPathes _addDWFLinksPathesExtEvtModel;
        public DWFAddLinksPathes AddDWFLinksPathesExtEvtModel
        {
            get { return _addDWFLinksPathesExtEvtModel; }
            set { _addDWFLinksPathesExtEvtModel = value; OnPropertyChanged(); }
        }

        private DWFLinkRvtLnks _linkDWFRvtLnksExtEvtModel;
        public DWFLinkRvtLnks LinkDWFRvtLnksExtEvtModel
        {
            get { return _linkDWFRvtLnksExtEvtModel; }
            set { _linkDWFRvtLnksExtEvtModel = value; OnPropertyChanged(); }
        }

        private IFCAddLinksPathes _addIFCLinksPathesExtEvtModel;
        public IFCAddLinksPathes AddIFCLinksPathesExtEvtModel
        {
            get { return _addIFCLinksPathesExtEvtModel; }
            set { _addIFCLinksPathesExtEvtModel = value; OnPropertyChanged(); }
        }

        private IFCLinkRvtLnks _linkIFCRvtLnksExtEvtModel;
        public IFCLinkRvtLnks LinkIFCRvtLnksExtEvtModel
        {
            get { return _linkIFCRvtLnksExtEvtModel; }
            set { _linkIFCRvtLnksExtEvtModel = value; OnPropertyChanged(); }
        }
        private NWCAddLinksPathes _addNWCLinksPathesExtEvtModel;
        public NWCAddLinksPathes AddNWCLinksPathesExtEvtModel
        {
            get { return _addNWCLinksPathesExtEvtModel; }
            set { _addNWCLinksPathesExtEvtModel = value; OnPropertyChanged(); }
        }

        private NWCLinkRvtLnks _linkNWCRvtLnksExtEvtModel;
        public NWCLinkRvtLnks LinkNWCRvtLnksExtEvtModel
        {
            get { return _linkNWCRvtLnksExtEvtModel; }
            set { _linkNWCRvtLnksExtEvtModel = value; OnPropertyChanged(); }
        }

        private BatchExportAddModels _addBEMModelsExtEvtModel;
        public BatchExportAddModels AddBEMModelsExtEvtModel
        {
            get { return _addBEMModelsExtEvtModel; }
            set { _addBEMModelsExtEvtModel = value; OnPropertyChanged(); }
        }

        private BatchExportModels _linkBEMModelsExtEvtModel;
        public BatchExportModels LinkBEMModelsExtEvtModel
        {
            get { return _linkBEMModelsExtEvtModel; }
            set { _linkBEMModelsExtEvtModel = value; OnPropertyChanged(); }
        }



        private LLAddLinksPathes _addLLModelsExtEvtModel;
        public LLAddLinksPathes AddLLModelsExtEvtModel
        {
            get { return _addLLModelsExtEvtModel; }
            set { _addLLModelsExtEvtModel = value; OnPropertyChanged(); }
        }

        private LLLinkRvtLnks _linkLLModelsExtEvtModel;
        public LLLinkRvtLnks LinkLLModelsExtEvtModel
        {
            get { return _linkLLModelsExtEvtModel; }
            set { _linkLLModelsExtEvtModel = value; OnPropertyChanged(); }
        }

        private ReloadRvtLnks _reloadModelsExtEvtModel;
        public ReloadRvtLnks ReloadModelsExtEvtModel
        {
            get { return _reloadModelsExtEvtModel; }
            set { _reloadModelsExtEvtModel = value; OnPropertyChanged(); }
        }
        private UnloadRvtLnks _unloadModelsExtEvtModel;
        public UnloadRvtLnks UnloadModelsExtEvtModel
        {
            get { return _unloadModelsExtEvtModel; }
            set { _unloadModelsExtEvtModel = value; OnPropertyChanged(); }
        }



        private SAddLinksPathes _addSModelsExtEvtModel;
        public SAddLinksPathes AddSModelsExtEvtModel
        {
            get { return _addSModelsExtEvtModel; }
            set { _addSModelsExtEvtModel = value; OnPropertyChanged(); }
        }

        private SLinkRvtLnks _linkSModelsExtEvtModel;
        public SLinkRvtLnks LinkSModelsExtEvtModel
        {
            get { return _linkSModelsExtEvtModel; }
            set { _linkSModelsExtEvtModel = value; OnPropertyChanged(); }
        }

        private RCAddLinksPathes _addRCLinksPathesExtEvtModel;
        public RCAddLinksPathes AddRCLinksPathesExtEvtModel
        {
            get { return _addRCLinksPathesExtEvtModel; }
            set { _addRCLinksPathesExtEvtModel = value; OnPropertyChanged(); }
        }

        private RCLinkRvtLnks _linkRCRvtLnksExtEvtModel;
        public RCLinkRvtLnks LinkRCRvtLnksExtEvtModel
        {
            get { return _linkRCRvtLnksExtEvtModel; }
            set { _linkRCRvtLnksExtEvtModel = value; OnPropertyChanged(); }
        }

        #endregion

        #region Properties
        public static ObservableCollection<CADLinkType> _cadLinkTypes;

        public ObservableCollection<CADLinkType> CadLinkTypes
        {
            get { return _cadLinkTypes; }
            set { _cadLinkTypes = value; OnPropertyChanged(); }
        }
        public static ObservableCollection<RevitLinkInstance> _rvtLinks;
        public ObservableCollection<RevitLinkInstance> RvtLinks
        {
            get { return _rvtLinks; }
            set { _rvtLinks = value; OnPropertyChanged(); }
        }







        public ZFPView window { get; set; }

        #endregion



        #region Commands Properties


        private CommandBase _buttonCommand;

        public CommandBase ButtonCommand
        {
            get { return _buttonCommand; }
            set { _buttonCommand = value; OnPropertyChanged(); }
        }




        private CommandBase _openModelpathCommand;

        public CommandBase OpenModelpathCommand
        {
            get { return _openModelpathCommand; }
            set { _openModelpathCommand = value; OnPropertyChanged(); }
        }






        private CommandBase _addDWFFilePathCommand;
        public CommandBase AddDWFFilePathCommand
        {
            get { return _addDWFFilePathCommand; }
            set { _addDWFFilePathCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addDWFRvtLnkCommand;

        public CommandBase AddDWFRvtLnkCommand
        {
            get { return _addDWFRvtLnkCommand; }
            set { _addDWFRvtLnkCommand = value; OnPropertyChanged(); }
        }





        private CommandBase _addIFCFilePathCommand;

        public CommandBase AddIFCFilePathCommand
        {
            get { return _addIFCFilePathCommand; }
            set { _addIFCFilePathCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addIFCRvtLnkCommand;
        public CommandBase AddIFCRvtLnkCommand
        {
            get { return _addIFCRvtLnkCommand; }
            set { _addIFCRvtLnkCommand = value; OnPropertyChanged(); }
        }




        private CommandBase _addNWCFilePathCommand;

        public CommandBase AddNWCFilePathCommand
        {
            get { return _addNWCFilePathCommand; }
            set { _addNWCFilePathCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addNWCRvtLnkCommand;
        public CommandBase AddNWCRvtLnkCommand
        {
            get { return _addNWCRvtLnkCommand; }
            set { _addNWCRvtLnkCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addBEMFilePathCommand;

        public CommandBase AddBEMFilePathCommand
        {
            get { return _addBEMFilePathCommand; }
            set { _addBEMFilePathCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addBEMRvtLnkCommand;
        public CommandBase AddBEMRvtLnkCommand
        {
            get { return _addBEMRvtLnkCommand; }
            set { _addBEMRvtLnkCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addLLFilePathCommand;


        public CommandBase AddLLFilePathCommand
        {
            get { return _addLLFilePathCommand; }
            set { _addLLFilePathCommand = value; OnPropertyChanged(); }
        }


        private CommandBase _addLLRvtLnkCommand;
        public CommandBase AddLLRvtLnkCommand
        {
            get { return _addLLRvtLnkCommand; }
            set { _addLLRvtLnkCommand = value; OnPropertyChanged(); }
        }
        private CommandBase _unloadRvtLnkCommand;
        public CommandBase UnloadRvtLnkCommand
        {
            get { return _unloadRvtLnkCommand; }
            set { _unloadRvtLnkCommand = value; OnPropertyChanged(); }
        }
        private CommandBase _reloadRvtLnkCommand;
        public CommandBase ReloadRvtLnkCommand
        {
            get { return _reloadRvtLnkCommand; }
            set { _reloadRvtLnkCommand = value; OnPropertyChanged(); }
        }

        private CommandBase _exportSchedulesCommand;
        public CommandBase ExportSchedulesCommand
        {
            get { return _exportSchedulesCommand; }
            set { _exportSchedulesCommand = value; OnPropertyChanged(); }
        }





        private CommandBase _sRvtLnkCommand;
        public CommandBase sRvtLnkCommand
        {
            get { return _sRvtLnkCommand; }
            set { _sRvtLnkCommand = value; OnPropertyChanged(); }
        }

        private CommandBase _sAddRvtLnkCommand;
        public CommandBase sAddRvtLnkCommand
        {
            get { return _sAddRvtLnkCommand; }
            set { _sAddRvtLnkCommand = value; OnPropertyChanged(); }
        }
        #endregion



        #region Constructors

        public ViewModel()
        {

            _addDWFLinksPathesExtEvtModel = DWFAddLinksPathes.HandlerInstance;
            _linkDWFRvtLnksExtEvtModel = DWFLinkRvtLnks.HandlerInstance;
            _addIFCLinksPathesExtEvtModel = IFCAddLinksPathes.HandlerInstance;
            _linkIFCRvtLnksExtEvtModel = IFCLinkRvtLnks.HandlerInstance;
            _addNWCLinksPathesExtEvtModel = NWCAddLinksPathes.HandlerInstance;
            _linkNWCRvtLnksExtEvtModel = NWCLinkRvtLnks.HandlerInstance;
            _openModelPathExtEvtModel = OpenModelPath.HandlerInstance;
            _addBEMModelsExtEvtModel = BatchExportAddModels.HandlerInstance;
            _linkBEMModelsExtEvtModel = BatchExportModels.HandlerInstance;
            _addLLModelsExtEvtModel = LLAddLinksPathes.HandlerInstance;
            _linkLLModelsExtEvtModel = LLLinkRvtLnks.HandlerInstance;
            _unloadModelsExtEvtModel = UnloadRvtLnks.HandlerInstance;
            _reloadModelsExtEvtModel = ReloadRvtLnks.HandlerInstance;
            _linkSModelsExtEvtModel = SLinkRvtLnks.HandlerInstance;
            _addSModelsExtEvtModel = SAddLinksPathes.HandlerInstance;
            _addRCLinksPathesExtEvtModel = RCAddLinksPathes.HandlerInstance;
            _linkRCRvtLnksExtEvtModel = RCLinkRvtLnks.HandlerInstance;
            OpenModelPath._files = new ObservableCollection<string>();
            CadLinkTypes = new ObservableCollection<CADLinkType>();
            RvtLinks = new ObservableCollection<RevitLinkInstance>();
            var CadLinkTypesLst = new FilteredElementCollector(PluginInitializer.doc).OfClass(typeof(CADLinkType)).WhereElementIsElementType().Cast<CADLinkType>().ToList();
            foreach (var cad in CadLinkTypesLst)
            {
                CadLinkTypes.Add(cad);
            }
            _openModelpathCommand = new CommandBase(openModelPathExeCode);
            _addDWFFilePathCommand = new CommandBase(addDWFModelPathExeCode);
            _addDWFRvtLnkCommand = new CommandBase(addDWFRvtLnksExeCode);
            _addIFCFilePathCommand = new CommandBase(addIFCModelPathExeCode);
            _addIFCRvtLnkCommand = new CommandBase(addIFCRvtLnksExeCode);
            _addNWCFilePathCommand = new CommandBase(addNWCModelPathExeCode);
            _addNWCRvtLnkCommand = new CommandBase(addNWCRvtLnksExeCode);
            _addBEMFilePathCommand = new CommandBase(addBEMModelPathExeCode);
            _addBEMRvtLnkCommand = new CommandBase(addBEMRvtLnksExeCode);
            _addLLFilePathCommand = new CommandBase(addLLModelPathExeCode);
            _addLLRvtLnkCommand = new CommandBase(addLLRvtLnksExeCode);
            _reloadRvtLnkCommand = new CommandBase(reloadRvtLnksExeCode);
            _unloadRvtLnkCommand = new CommandBase(unloadRvtLnksExeCode);
            _sAddRvtLnkCommand = new CommandBase(sAddRvtLnksExeCode);
            _sRvtLnkCommand = new CommandBase(sRvtLnksExeCode);

            window = new ZFPView();
            window.DataContext = this;
            
            

        }
        #endregion



        #region Methods

        public void ButtonExeCode()
        {



        }


        public void openModelPathExeCode()
        {

            OpenModelPath.HandlerEvent.Raise();



        }
        public void addDWFModelPathExeCode()
        {

            DWFAddLinksPathes.HandlerEvent.Raise();



        }
        public void addDWFRvtLnksExeCode()
        {

            DWFLinkRvtLnks.HandlerEvent.Raise();



        }
        public void addIFCModelPathExeCode()
        {

            IFCAddLinksPathes.HandlerEvent.Raise();



        }
        public void addIFCRvtLnksExeCode()
        {

            IFCLinkRvtLnks.HandlerEvent.Raise();



        }
        public void addNWCModelPathExeCode()
        {

            NWCAddLinksPathes.HandlerEvent.Raise();



        }
        public void addNWCRvtLnksExeCode()
        {

            NWCLinkRvtLnks.HandlerEvent.Raise();



        }
        public void addBEMModelPathExeCode()
        {

            BatchExportAddModels.HandlerEvent.Raise();



        }
        public void addBEMRvtLnksExeCode()
        {

            BatchExportModels.HandlerEvent.Raise();



        }

        public void addLLModelPathExeCode()
        {

            LLAddLinksPathes.HandlerEvent.Raise();



        }
        public void addLLRvtLnksExeCode()
        {

            LLLinkRvtLnks.HandlerEvent.Raise();



        }

        public void unloadRvtLnksExeCode()
        {
            UnloadRvtLnks.HandlerEvent.Raise();
        }
        public void reloadRvtLnksExeCode()
        {
            ReloadRvtLnks.HandlerEvent.Raise();
        }
        public void sAddRvtLnksExeCode()
        {
            SAddLinksPathes.HandlerEvent.Raise();
        }
        public void sRvtLnksExeCode()
        {
            SLinkRvtLnks.HandlerEvent.Raise();
        }
        #endregion


        #region Helper Funcs

        public override bool CanProceed(object obj)
        {
            throw new NotImplementedException();
        }

        public override void Execute()
        {
            throw new NotImplementedException();
        }
        #endregion

        #endregion
    }
}
