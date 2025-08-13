using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HESCOExporter.ViewModel
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        #region fileChangeEvent
        public event EventHandler viewModelChanged;

        protected virtual void OnViewModelChanged(EventArgs e)
        {
            if (viewModelChanged != null)
            {
                viewModelChanged.Invoke(this, e);
            }

        }
        #endregion
        #region INotifyPropertyChanged INTERFACE

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler SelectedClashChanged;
        /// <summary>
        /// Notify that property has changed.
        /// </summary>
        /// <param name="property">The property.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string property = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        protected virtual void OnSelectedClashChanged(object obj) => SelectedClashChanged?.Invoke(obj, new EventArgs());

        #endregion

        /// <summary>
        /// The model ActiveWindow
        /// </summary>
        //protected Window ModelWindow;

        /// <summary>
        /// Gets the ok command.
        /// </summary>
        /// <value>
        /// The ok command.
        /// </value>
        public CommandBase OkCommand => new CommandBase(Execute, CanProceed);

        #region ABSTRACT METHODS

        /// <summary>
        /// Executes this instance.
        /// </summary>
        public abstract void Execute();

        /// <summary>
        /// Determines whether this instance can proceed the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>
        ///   <c>true</c> if this instance can proceed the specified object; otherwise, <c>false</c>.
        /// </returns>
        public abstract bool CanProceed(object obj);

        #endregion



        public double ToRevitUnits(double millimeters)
        {
            return UnitUtils.ConvertToInternalUnits(millimeters,UnitTypeId.Millimeters);

        }
    }
}
