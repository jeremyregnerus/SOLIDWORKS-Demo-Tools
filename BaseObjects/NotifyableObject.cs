using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BaseObjects
{
    public abstract class NotifyableObject : INotifyPropertyChanged
    {

        /// <summary>
        /// Property Change notification used to notify observers of Property value changes
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises change notification for a Property
        /// </summary>
        /// <param name="propertyName">Name of Property to raise change notification for. Will use the calling member's name of no value is supplied</param>
        protected virtual void NotifyPropertyChanged([CallerMemberName()] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Raises change notification for every Property within the object
        /// </summary>
        protected void NotifyAllPropertiesChanged()
        {
            foreach (var p in GetType().GetRuntimeProperties())
            {
                NotifyPropertyChanged(p.Name);
            }
        }

        /// <summary>
        /// Set the Value of a Property and Raise Change Notification for the Property
        /// </summary>
        /// <typeparam name="T">Property value type</typeparam>
        /// <param name="value">Value to set the property to</param>
        /// <param name="backingField">reference to the Backing Field that holds the Property's value</param>
        /// <param name="propertyName">Name of the Property being changed. Leaving this blank will by default use the name of the Property calling this method</param>
        /// <returns>True if the Property's value was changed, false if the value was not changed because the value was the same</returns>
        protected virtual bool SetValue<T>(T value, ref T backingField, [CallerMemberName] string propertyName = null)
        {
            if ((value == null && backingField != null) || (backingField == null && value != null) || !value.Equals(backingField))
            {
                backingField = value;
                NotifyPropertyChanged(propertyName);
                return true;
            }

            return false;
        }

        protected static bool Compare(string value1, string value2)
        {
            return string.Compare(value1, value2, true) == 0;
        }

    }
}
