using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseObjects.Interfaces
{
    public interface IApplicationConnector
    {
        bool IsLoaded { get; }

        int Version { get; }

        bool Load();
    }
}
