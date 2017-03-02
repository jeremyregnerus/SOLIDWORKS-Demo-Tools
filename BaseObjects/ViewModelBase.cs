using BaseObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseObjects
{
    public abstract class ViewModelBase : NotifyableObject, IRequestViewClose
    {

        public event EventHandler RequestViewCloseEvent;
        public event EventHandler NewMessageEvent;

        private DelegateCommand requestCloseCommand;
        public DelegateCommand RequestCloseCommand
        {
            get { return requestCloseCommand ?? (requestCloseCommand = new DelegateCommand(RequestViewClose)); }
        }

        protected void RequestViewClose()
        {
            RaiseEvent(RequestViewCloseEvent);
        }
        
        private string message;
        public string Message
        {
            get { return message; }
            set { if (SetValue(value, ref message)) RaiseNewMessage(); }
        }

        private void RaiseNewMessage()
        {
            RaiseEvent(NewMessageEvent);
        }

        private void RaiseEvent(EventHandler handler)
        {
            handler?.Invoke(this, new EventArgs());
        }
    }
}
