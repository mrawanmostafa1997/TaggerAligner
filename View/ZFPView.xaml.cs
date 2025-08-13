using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HESCOExporter.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RadioButton = System.Windows.Controls.RadioButton;
using TextBox = System.Windows.Controls.TextBox;

namespace HESCOExporter.View
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class ZFPView : Window
    {
        public ZFPView()
        {
            InitializeComponent();
            IFCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            NWCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            LLAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            SAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            BatchExportAddModels.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (PluginInitializer.doc?.PathName != "" )
            {
                var currentpath = Directory.GetParent(PluginInitializer.doc.PathName).FullName;
                if (Directory.Exists(currentpath))
                {

                    var StartInfo = new ProcessStartInfo
                    {
                        Arguments = currentpath,
                        FileName = "explorer.exe"
                    };
                    Process.Start(StartInfo);

                }
            }
            else {

                TaskDialog.Show("Error", "Please Save the file first to Catch its location");
            }

        }
        private void ComboBox_DropDownOpened(object sender, EventArgs e)
        {
            OpenModelPath.HandlerEvent.Raise();
        }

        private void DWFsavein_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog open = new FolderBrowserDialog();
            if (open.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                  DWFLinkRvtLnks.Savein =  $@"{open.SelectedPath}";
            }
        }

        //private void close_Click(object sender, RoutedEventArgs e)
        //{
        //    this.Close();
        //}

        private void checkSelected_Click(object sender, RoutedEventArgs e)
        {
            var views = this.viewlst.SelectedItems;
            var sheets = this.sheetlst.SelectedItems;

            foreach (viewModel vm in views)
            {
                if (vm.isSelected)
                {
                    vm.isSelected = false;

                }
                else
                {
                    vm.isSelected = true;

                }
            }
            foreach (sheetModel sm in sheets)
            {
                if (sm.isSelected)
                {
                    sm.isSelected = false;

                }
                else
                {
                    sm.isSelected = true;

                }
            }

        }

        private void NWCfollowfolder_Click(object sender, RoutedEventArgs e)
        {

            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            NWCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var files = Directory.GetFiles(dialog.SelectedPath);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        NWCAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }


                }
            }
        }

        private void NWCfollowpath_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            NWCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = ofd.FileName;
                var txt = File.ReadAllText(path);
                var paths = txt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                {
                    NWCAddLinksPathes.HandlerInstance.SelectedFiles.Add(p);
                }
            }
        }

        private void NWCsavein_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                NWCLinkRvtLnks.savein = $@"{dialog.SelectedPath}";
            }
        }

        private void NWCDelete_Click(object sender, RoutedEventArgs e)
        {
            if (this.Rvtlst.SelectedItem as string != null)
            {
                NWCAddLinksPathes.HandlerInstance.SelectedFiles.Remove(this.Rvtlst.SelectedItem as string);

            }
        }

        private void IFCopenFile_Click(object sender, RoutedEventArgs e)
        {

        }

        private void IFCfollowPath_Click(object sender, RoutedEventArgs e)
        {
            IFCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = ofd.FileName;
                var txt = File.ReadAllText(path);
                var paths = txt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                {
                    IFCAddLinksPathes.HandlerInstance.SelectedFiles.Add(p);
                }
            }
        }

        private void IFCfollowfolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            IFCAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var files = Directory.GetFiles(dialog.SelectedPath);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        IFCAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }


                }
            }
            dialog.Dispose();
        }

        private void IFCSavein_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                IFCLinkRvtLnks.savein = $@"{dialog.SelectedPath}";
            }
            dialog.Dispose();
        }

        private void IFCDelete_Click(object sender, RoutedEventArgs e)
        {
            if (this.ifclst.SelectedItem as string != null)
            {
                IFCAddLinksPathes.HandlerInstance.SelectedFiles.Remove(this.ifclst.SelectedItem as string);

            }
        }

        private void searchBySheet_LostFocus(object sender, RoutedEventArgs e)
        {
           
            var searchSheet = this.searchBySheet.Text;
            if (searchSheet == "")
            {
                return;
            }
            var searchList = DWFLinkRvtLnks.HandlerInstance.SheetModels.Where(v => v.viewSheet.Name.ToLower().Contains(searchSheet.ToLower())).ToList();
            var nonsearchList = DWFLinkRvtLnks.HandlerInstance.SheetModels.Where(v => !v.viewSheet.Name.ToLower().Contains(searchSheet.ToLower())).ToList();
            searchList.AddRange(nonsearchList);
            DWFLinkRvtLnks.HandlerInstance.SheetModels = new System.Collections.ObjectModel.ObservableCollection<sheetModel>();
            foreach (var vm in searchList)
            {
                DWFLinkRvtLnks.HandlerInstance.SheetModels.Add(vm);
            }
           
      
        }

        private void searchByView_LostFocus(object sender, RoutedEventArgs e)
        {
            var searchView = this.searchByView.Text;
            if (searchView == "")
            {
                return;
            }
            var searchList = DWFLinkRvtLnks.HandlerInstance.ViewModels.Where(v=> v.View.Name.ToLower().Contains(searchView.ToLower())).ToList();
            var nonsearchList = DWFLinkRvtLnks.HandlerInstance.ViewModels.Where(v => !v.View.Name.ToLower().Contains(searchView.ToLower())).ToList();
            searchList.AddRange(nonsearchList);
            DWFLinkRvtLnks.HandlerInstance.ViewModels = new System.Collections.ObjectModel.ObservableCollection<viewModel>();
            foreach (var vm in searchList)
            {
                DWFLinkRvtLnks.HandlerInstance.ViewModels.Add(vm);
            }
        }

        private void searchByView_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var searchView = this.searchByView.Text;
                if (searchView == "")
                {
                    return;
                }
                var searchList = DWFLinkRvtLnks.HandlerInstance.ViewModels.Where(v => v.View.Name.ToLower().Contains(searchView.ToLower())).ToList();
                var nonsearchList = DWFLinkRvtLnks.HandlerInstance.ViewModels.Where(v => !v.View.Name.ToLower().Contains(searchView.ToLower())).ToList();
                searchList.AddRange(nonsearchList);
                DWFLinkRvtLnks.HandlerInstance.ViewModels = new System.Collections.ObjectModel.ObservableCollection<viewModel>();
                foreach (var vm in searchList)
                {
                    DWFLinkRvtLnks.HandlerInstance.ViewModels.Add(vm);
                }
            }
        }

        private void searchBySheet_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var searchSheet = this.searchBySheet.Text;
                if (searchSheet == "")
                {
                    return;
                }
                var searchList = DWFLinkRvtLnks.HandlerInstance.SheetModels.Where(v => v.viewSheet.Name.ToLower().Contains(searchSheet.ToLower())).ToList();
                var nonsearchList = DWFLinkRvtLnks.HandlerInstance.SheetModels.Where(v => !v.viewSheet.Name.ToLower().Contains(searchSheet.ToLower())).ToList();
                searchList.AddRange(nonsearchList);
                DWFLinkRvtLnks.HandlerInstance.SheetModels = new System.Collections.ObjectModel.ObservableCollection<sheetModel>();
                foreach (var vm in searchList)
                {
                    DWFLinkRvtLnks.HandlerInstance.SheetModels.Add(vm);
                }
            }
        }

        private void BEMfollowfolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            BatchExportAddModels.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var files = Directory.GetFiles(dialog.SelectedPath);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        BatchExportAddModels.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
            dialog.Dispose();
        }

        private void BEMfollowpath_Click(object sender, RoutedEventArgs e)
        {
            BatchExportAddModels.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = ofd.FileName;
                var txt = File.ReadAllText(path);
                var paths = txt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                {
                    BatchExportAddModels.HandlerInstance.SelectedFiles.Add(p);
                }
            }
        }

        private void BEMsavein_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                BatchExportModels.savein = $@"{dialog.SelectedPath}";
            }
            dialog.Dispose();
        }

        private void BEMDelete_Click(object sender, RoutedEventArgs e)
        {
            if (this.BEMRvtlst.SelectedItem as string != null)
            {
                BatchExportAddModels.HandlerInstance.SelectedFiles.Remove(this.BEMRvtlst.SelectedItem as string);

            }
        }

        private void LLfollowfolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            LLAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var files = Directory.GetFiles(dialog.SelectedPath);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        LLAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
            dialog.Dispose();
        }

        private void LLfollowpath_Click(object sender, RoutedEventArgs e)
        {
            LLAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = ofd.FileName;
                var txt = File.ReadAllText(path);
                var paths = txt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                {
                    LLAddLinksPathes.HandlerInstance.SelectedFiles.Add(p);
                }
            }
        }

        private void LLDelete_Click(object sender, RoutedEventArgs e)
        {
            if (this.LLRvtlst.SelectedItem as string != null)
            {
                LLAddLinksPathes.HandlerInstance.SelectedFiles.Remove(this.LLRvtlst.SelectedItem as string);

            }

        }

        private void shared_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            
            var text = radioButton.Content;
 
            switch (radioButton.Content)
            {
                case "Shared":
                    LLLinkRvtLnks.HandlerInstance.placement = "Shared";
                    break;
                case "Origin":
                    LLLinkRvtLnks.HandlerInstance.placement = "Origin";
                    break;

            }

        }

        private void Sfollowpath_Click(object sender, RoutedEventArgs e)
        {
            SAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = ofd.FileName;
                var txt = File.ReadAllText(path);
                var paths = txt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in paths)
                {
                    SAddLinksPathes.HandlerInstance.SelectedFiles.Add(p);
                }
            }
        }

        private void Sfollowfolder_Click(object sender, RoutedEventArgs e)
        {



            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            SAddLinksPathes.HandlerInstance.SelectedFiles = new System.Collections.ObjectModel.ObservableCollection<string>();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var files = Directory.GetFiles(dialog.SelectedPath);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        SAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
            dialog.Dispose();
        }

        private void SDelete_Click(object sender, RoutedEventArgs e)
        {
            if (this.SRvtlst.SelectedItem as string != null)
            {
                SAddLinksPathes.HandlerInstance.SelectedFiles.Remove(this.SRvtlst.SelectedItem as string);

            }
        }

        private void SSave_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                SLinkRvtLnks.savein = $@"{dialog.SelectedPath}";
            }
            dialog.Dispose();
        }

        private void SearchFolderPath_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tbx = sender as TextBox;
            var path = tbx.Text;
            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        IFCAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
        }

        private void NWCSearchFolderPath_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tbx = sender as TextBox;
            var path = tbx.Text;
            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        NWCAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
        }

        private void TMSearchFolderPath_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tbx = sender as TextBox;
            var path = tbx.Text;
            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        BatchExportAddModels.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
        }

        private void RLSearchFolderPath_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tbx = sender as TextBox;
            var path = tbx.Text;
            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        LLAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }

        }

        private void RSSearchFolderPath_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tbx = sender as TextBox;
            var path = tbx.Text;
            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    if (System.IO.Path.GetExtension(file) == ".rvt")
                    {
                        SAddLinksPathes.HandlerInstance.SelectedFiles.Add(file);
                    }
                }
            }
        }

        private void RCfollowpath_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RCfollowfolder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RCDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RCSave_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
