using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BaseObjects
{
    public abstract class ChangableObject : NotifyableObject, IChangeTracking
    {
        #region Fields

        bool _isChanged;
        protected string IsChangedPropertyName = "IsChanged";

        #endregion

        #region IChangeTracking


        public virtual bool IsChanged
        {
            get { return _isChanged; }
        }

        public virtual void AcceptChanges()
        {
            SetValue(false, ref _isChanged, IsChangedPropertyName);
        }

        #endregion

        #region INotifyPropertyChanged

        protected override bool SetValue<T>(T value, ref T field, [CallerMemberName] string propertyName = null)
        {
            if (base.SetValue(value, ref field, propertyName))
            {
                _isChanged = true;
                NotifyPropertyChanged(IsChangedPropertyName);
                return true;
            }

            return false;
        }

        #endregion
    }
}
