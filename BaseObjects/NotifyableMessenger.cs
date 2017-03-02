using BaseObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseObjects
{
    public abstract class NotifyableMessenger : NotifyableObject, IMessenger
    {

        string message;

        public string Message
        {
            get { return message; }
            protected set { SetValue(value, ref message); }
        }

        /// <summary>
        /// Changes this objects Message Property to reflect a message sent by a child object
        /// </summary>
        /// <param name="sender">Object sending change notification</param>
        /// <param name="e">Property change event arguments</param>
        protected virtual void ChildMessageRaised(object sender, PropertyChangedEventArgs e)
        {
            if (typeof(IMessenger).IsAssignableFrom(sender.GetType()) && e.PropertyName == nameof(IMessenger.Message))
            {
                Message = ((IMessenger)sender).Message;
            }
        }

        /// <summary>
        /// Add an object for Message change notification
        /// </summary>
        /// <param name="obj">Object to add for message change notification</param>
        protected void AddChildMessageTracking<T>(T obj) where T: INotifyPropertyChanged, IMessenger
        {
            obj.PropertyChanged += ChildMessageRaised;
        }

        /// <summary>
        /// Remove an object from Message change notification
        /// </summary>
        /// <param name="obj"></param>
        protected void RemoveChildMessageTracking<T>(T obj) where T : INotifyPropertyChanged, IMessenger
        {
            obj.PropertyChanged -= ChildMessageRaised;
        }

    }
}
