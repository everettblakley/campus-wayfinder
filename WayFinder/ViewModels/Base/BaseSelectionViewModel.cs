using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Windows.Threading;

namespace WayFinder
{
    /// <summary>
    /// Base building view model for each <see cref="BuildingType"/>
    /// </summary>
    public abstract class BaseSelectionViewModel<TKey, TValue> : BaseViewModel
        where TKey : IComparable
        where TValue : IComparable
    {
        #region Constructor

        /// <summary>
        /// Default Constructor
        /// </summary>
        public BaseSelectionViewModel() { }

        #endregion

        #region Protected Properties

        /// <summary>
        /// Dictionary of selectable options. First string is the ID, second is the label
        /// </summary>
        protected SortedDictionary<TKey, TValue> _options { get; set; }

        protected TKey _selectedKey { get; set; } = default;

        #endregion

        #region Commands

        #endregion

        #region Public Members

        public TKey SelectedKey
        {
            get { return _selectedKey; }
            set
            {
                _selectedKey = value;
                Dispatcher.CurrentDispatcher.Invoke(() => CallAfterOptionSelected());
            }
        }

        public TValue SelectedValue => Options[_selectedKey];

        /// <summary>
        /// Public accessor for the 
        /// </summary>
        public SortedDictionary<TKey, TValue> Options
        {
            get { return _options; }
            set
            {
                _options = value;
                Dispatcher.CurrentDispatcher.Invoke(() => CallAfterOptionsSet());
            }
        }

        #endregion

        #region Protected Methods

        public abstract void CallAfterOptionsSet();
        public abstract void CallAfterOptionSelected();

        #endregion

    }
}
