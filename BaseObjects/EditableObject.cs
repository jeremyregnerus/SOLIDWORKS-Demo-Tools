using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BaseObjects
{
    public abstract class EditableObject : ChangableObject, IEditableObject
    {

        #region Fields and Properties

        Dictionary<string, object> _changes = new Dictionary<string, object>();

        #endregion

        #region IEditableObject

        public void BeginEdit()
        {
            AcceptChanges();
        }

        public void CancelEdit()
        {
            do
            {
                var p = _changes.ElementAt(0);
                GetType().GetRuntimeProperty(p.Key).SetValue(this, p.Value);
            } while (_changes.Count > 0);
        }

        public virtual void EndEdit()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IChangeTracking

        public override bool IsChanged
        {
            get
            {
                return (_changes.Count > 0);
            }
        }

        public override void AcceptChanges()
        {
            _changes.Clear();
            NotifyPropertyChanged(IsChangedPropertyName);
        }

        #endregion

        #region INotifyPropertyChanged

        protected override bool SetValue<T>(T value, ref T field, [CallerMemberName] string propertyName = null)
        {
            if (value == null || !value.Equals(field))
            {
                bool changed = IsChanged;

                if (!_changes.ContainsKey(propertyName))
                {
                    _changes.Add(propertyName, value);
                }
                else if (_changes[propertyName].Equals(field))
                {
                    _changes.Remove(propertyName);
                }

                field = value;
                NotifyPropertyChanged(propertyName);

                if (changed != IsChanged)
                {
                    NotifyPropertyChanged(IsChangedPropertyName);
                }

                return true;
            }

            return false;
        }

        #endregion

    }
}
