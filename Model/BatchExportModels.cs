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
using SaveOptions = Autodesk.Revit.DB.SaveOptions;
using HESCOExporter.Utils;

namespace HESCOExporter.Model
{
    public class BatchExportModels : ViewModelBase, IExternalEventHandler
    {
        #region Properties

        #region Instance Properties

        public static string savein;

        public string Savein
        {
            get { return savein; }
            set { savein = value; OnPropertyChanged(); }
        }


        private bool _ExportLinks;
        public bool ExportLinks
        {
            get { return _ExportLinks; }
            set { _ExportLinks = value; OnPropertyChanged(); }
        }

        private bool _audit;

        public bool Audit
        {
            get { return _audit; }
            set { _audit = value; OnPropertyChanged(); }
        }

        private bool _compact;

        public bool Compact
        {
            get { return _compact; }
            set { _compact = value; OnPropertyChanged(); }
        }

        private bool _preserveWorlsets;

        public bool PreserveWorksets
        {
            get { return _preserveWorlsets; }
            set { _preserveWorlsets = value; OnPropertyChanged(); }
        }
        List<string> links;
        #endregion

        #endregion

        #region Constructor

        public void Execute(UIApplication app)
        {
            try
            {
                var uidoc = app.ActiveUIDocument;
                var dc = uidoc.Document;

                if (string.IsNullOrEmpty(savein))
                {
                    HandleError("Please Select Model file path");
                    return;
                }

                DocumentSet docs = new DocumentSet();
                int i = 0;

                ExportMultipleModels(app,PreserveWorksets, ref i);



                TaskDialog.Show("Success", $"There are {i} exported successfully.");
            }
            catch (Exception e)
            {
                HandleError(e.Message);
            }
        }

        #endregion

        #region Methods


        private void ExportMultipleModels(UIApplication app, bool preserveWorksets, ref int exportCount)
        {
            OpenOptions openOptions = new OpenOptions
            {
                Audit = Audit,
                AllowOpeningLocalByWrongUser = true,
                DetachFromCentralOption = preserveWorksets
                    ? DetachFromCentralOption.DetachAndPreserveWorksets
                    : DetachFromCentralOption.DetachAndDiscardWorksets
            };

            foreach (var file in BatchExportAddModels.HandlerInstance.SelectedFiles)
            {
                links = new List<string>();
                var doc = OpenDocument(app, file, openOptions);
                if (doc == null) continue;

                string name = GetExportFileName(doc);
                string directoryPath = Path.Combine(savein, name);
                Directory.CreateDirectory(directoryPath);
                string outputFilePath = Path.Combine(directoryPath, $"{name}.rvt");

                try
                {
                    UnloadOverlayLinks(app, doc, directoryPath, ExportLinks, openOptions, ref exportCount);

                    PurgeUnusedElements(doc);
                    SaveAsOptions saveAsOptions = new SaveAsOptions
                    {
                        Compact = Compact
                    };

                    if (doc.IsWorkshared)
                    {
                        WorksharingSaveAsOptions worksharingSaveAsOptions = new WorksharingSaveAsOptions
                        {
                            SaveAsCentral = preserveWorksets,
                            ClearTransmitted = true,
                            OpenWorksetsDefault = SimpleWorksetConfiguration.AllWorksets
                        };

                        saveAsOptions.SetWorksharingOptions(worksharingSaveAsOptions);
                    }

                    SaveSingleFile(doc, outputFilePath, saveAsOptions, ref exportCount);


                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Error", $"Error occurred while processing file {file}: {ex.Message}");
                }
                finally
                {
                    doc.Close(false);
                    doc.Dispose();
                    saveLinks(app,openOptions,directoryPath,ref exportCount);
                    if (ExportLinks)
                    {
                        ChaneRevtLinkPath(directoryPath, outputFilePath);
                    }
                }
            }
        }

        public  void PurgeUnusedElements(Document doc)
        {

            // Initialize a collection to store purgeable elements.
            ICollection<ElementId> purgeableElements = null;

            // Check if there are purgeable elements in the document.
            if (PurgeTool.GetPurgeableElements(doc, out purgeableElements) && purgeableElements.Count > 0)
            {
                using (Transaction transaction = new Transaction(doc, "Purge Unused"))
                {
                    transaction.Start();

                    // Delete purgeable elements.
                    doc.Delete(purgeableElements);

                    transaction.Commit();
                }
            }

        }

        private void SaveSingleFile(Document doc, string path, SaveAsOptions saveAsOptions, ref int exportCount)
        {
            try
            {
                saveAsOptions.OverwriteExistingFile = true;
                doc.SaveAs(path, saveAsOptions);
                exportCount++;
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException ex)
            {
                TaskDialog.Show("Save Error", $"Failed to save the file {path}. Error: {ex.Message}");
            }
        }


        private void ChaneRevtLinkPath(string directoryPath,string filepath)
        {
            FilePath location = new FilePath(filepath);

            TransmissionData transData
              = TransmissionData.ReadTransmissionData(
                location);

            if (null != transData)
            {
                // Collect all (immediate) external 
                // references in the model

                ICollection<ElementId> externalReferences
                  = transData.GetAllExternalFileReferenceIds();

                // Find every reference that is a link

                foreach (ElementId refId in externalReferences)
                {
                    ExternalFileReference extRef
                      = transData.GetLastSavedReferenceData(
                        refId);
                    string externalFilePath = ModelPathUtils.ConvertModelPathToUserVisiblePath(extRef.GetAbsolutePath());

                    // Extract the name (e.g., file name without path)
                    string fileName = System.IO.Path.GetFileName(externalFilePath);
                    if (extRef.ExternalFileReferenceType
                      == ExternalFileReferenceType.RevitLink)
                    {
                        // Change the path of the linked file,
                        // leaving everything else unchanged:

                        transData.SetDesiredReferenceData(refId,
                          new FilePath(Path.Combine(directoryPath,fileName)),
                          PathType.Relative, true);

                    }
                }

                // Make sure the IsTransmitted property is set

                transData.IsTransmitted = true;

                // Modified transmission data must be saved 
                // back to the model

                TransmissionData.WriteTransmissionData(
                  location, transData);
            }
            else
            {
                TaskDialog.Show("Unload Links",
                  "The document does not have"
                  + " any transmission data");
            }
        }

        private void saveLinks(UIApplication app, OpenOptions openOptions, string baseDirectory,ref int count)
        {
           
            foreach (var link in links)
            {
                var docLink = OpenDocument(app, link, openOptions, baseDirectory);

                if (docLink != null)
                {
                    PurgeUnusedElements(docLink);
                    var linkName = GetExportFileName(docLink);
                    var path = Path.Combine(baseDirectory, $"{linkName}.rvt");
                    try
                    {
                        SaveSingleFile(docLink, path, new SaveAsOptions(), ref count);
                    }
                    finally
                    {
                        docLink.Close(false);
                        docLink.Dispose();
                    }
                }
            }
        }

        private void UnloadOverlayLinks(UIApplication app, Document doc, string directory, bool ExportLinks, OpenOptions openOptions, ref int count)
        {
            // Collect all RevitLinkType elements
            FilteredElementCollector linkTypeCollector = new FilteredElementCollector(doc)
                .OfClass(typeof(RevitLinkType))
                .WhereElementIsElementType();
            string baseDirectory = Path.GetDirectoryName(doc.PathName); // Base directory of the main document
            foreach (RevitLinkType linkType in linkTypeCollector)
            {
                try
                {
                    // Get the external file reference
                    var externalFileRef = linkType.GetExternalFileReference();
                    if (externalFileRef == null)
                    {
                        throw new InvalidOperationException("External file reference is missing.");
                    }
                    string externalPath = ModelPathUtils.ConvertModelPathToUserVisiblePath(externalFileRef.GetPath());
                    string resolvedExternalPath = ResolveFilePath(baseDirectory, externalPath);
                    // Check if the file exists
                    if (!File.Exists(resolvedExternalPath))
                    {
                        throw new FileNotFoundException($"The linked file '{resolvedExternalPath}' does not exist.");
                    }
                    if (!ExportLinks)
                    {
                        linkType.Unload(null);
                        // Open the linked document
                    }
                    else
                    {
                        links.Add(resolvedExternalPath);
                    }

                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Error", $"Error processing link: {ex.Message}");
                }
            }
        }
        private string ResolveFilePath(string baseDirectory, string relativeOrAbsolutePath)
        {
            // Check if the path is already absolute
            if (Path.IsPathRooted(relativeOrAbsolutePath))
            {
                return relativeOrAbsolutePath;
            }

            // Combine base directory with the relative path
            string fullPath = Path.Combine(baseDirectory, relativeOrAbsolutePath);
            return Path.GetFullPath(fullPath); // Resolve any ".." or "." in the path
        }
        private Document OpenDocument(UIApplication app, string file, OpenOptions openOption)
        {
            try
            {
                // تأكد من أن الملف موجود
                if (!File.Exists(file))
                {
                    throw new FileNotFoundException($"The file '{file}' does not exist.");
                }

                // تحويل المسار
                var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(file);

                // ضبط الخيارات بناءً على العمل المشترك
                openOption.DetachFromCentralOption = PreserveWorksets
                    ? DetachFromCentralOption.DetachAndPreserveWorksets
                    : DetachFromCentralOption.DetachAndDiscardWorksets;

                // فتح المستند
                return app.Application.OpenDocumentFile(mp, openOption);
            }
            catch (FileNotFoundException ex)
            {
                TaskDialog.Show("File Not Found", ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to open the document '{file}'. Error: {ex.Message}");
                return null;
            }
        }

        private Document OpenDocument(UIApplication app, string file, OpenOptions openOption, string baseDirectory)
        {
            try
            {
                // Resolve the file path to an absolute one
                string resolvedFilePath = ResolveFilePath(baseDirectory, file);

                // Check if the file exists
                if (!File.Exists(resolvedFilePath))
                {
                    throw new FileNotFoundException($"The file '{resolvedFilePath}' does not exist.");
                }

                // Convert to Revit's ModelPath
                var mp = ModelPathUtils.ConvertUserVisiblePathToModelPath(resolvedFilePath);

                // Set detach options based on user preference
                openOption.DetachFromCentralOption = PreserveWorksets
                    ? DetachFromCentralOption.DetachAndPreserveWorksets
                    : DetachFromCentralOption.DetachAndDiscardWorksets;

                // Open the document
                return app.Application.OpenDocumentFile(mp, openOption);
            }
            catch (FileNotFoundException ex)
            {
                TaskDialog.Show("File Not Found", ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"Failed to open the document '{file}'. Error: {ex.Message}");
                return null;
            }
        }

        #endregion

        private void HandleError(string message)
        {
            TaskDialog.Show("Error", message);
        }


        #region Helper Methos
        public static ExternalEvent HandlerEvent = null;
        public static BatchExportModels HandlerInstance = null;
        public string GetName()
        {
            return "Rvt Event";
        }


        public static void CreateEvent()
        {
            if (HandlerInstance == null)
            {
                HandlerInstance = new BatchExportModels();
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
        private string GetExportFileName(Document doc)
        {
            var name = $"{doc.Title}";
            while (name.Contains("_detached"))
            {
                name = name.Substring(0, name.LastIndexOf("_detached"));
            }
            return name;
        }

        #endregion

        #region Override Methods

        #endregion
    }

}
