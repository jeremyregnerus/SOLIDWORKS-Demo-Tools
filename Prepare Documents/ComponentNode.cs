using Prepare_Documents.Base;
using Prepare_Documents.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace Prepare_Documents
{
    public class ComponentNode : NotifyableObject
    {

        #region Constructors

        public ComponentNode()
        {
            Components.CollectionChanged += ComponentsCollectionChanged;
        }

        public ComponentNode(string filePath) : this()
        {
            FilePath = filePath;
        }

        public ComponentNode(string filePath, string configurationName) : this(filePath)
        {
            ConfigurationName = configurationName;
        }

        public ComponentNode(string filePath, string configurationName, int configurationID) : this(filePath, configurationName)
        {
            ConfigurationId = configurationID;
        }

        #endregion

        #region Properties

        public ObservableCollection<ComponentNode> Components { get; } = new ObservableCollection<ComponentNode>();

        int configurationId = -1;

        public int ConfigurationId
        {
            get { return configurationId; }
            set { SetValue(value, ref configurationId); }
        }

        string configurationName;

        public string ConfigurationName
        {
            get { return configurationName; }
            set
            {
                if (SetValue(value, ref configurationName)) NotifyPropertyChanged(nameof(Description));
            }
        }

        public int Count
        {
            get
            {
                int i = Components.Count;

                foreach (ComponentNode node in Components)
                {
                    i += node.Count;
                }

                return i;
            }
        }

        public string Description
        {
            get { return ToString(); }
        }

        string documentName;

        public string DocumentName
        {
            get { return documentName; }
            set
            {
                if (SetValue(value, ref documentName)) NotifyPropertyChanged(nameof(Description));
            }
        }

        public SwDmDocumentType DocumentType
        {
            get { return GetDocumentType(FilePath); }
        }

        string errorMessage;

        public string ErrorMessage
        {
            get { return errorMessage; }
            set { SetValue(value, ref errorMessage); }
        }

        public bool FileExists
        {
            get { return isVirtual ? true : File.Exists(filePath); }
        }

        string filePath;

        public string FilePath
        {
            get { return filePath; }
            set
            {
                if (SetValue(value, ref filePath))
                {
                    DocumentName = Path.GetFileNameWithoutExtension(filePath);

                    NotifyPropertyChanged(nameof(DocumentType));
                    NotifyPropertyChanged(nameof(FileExists));
                    NotifyPropertyChanged(nameof(IsReadOnly));

                    NotifyPropertyChanged(nameof(Icon));

                    if (!FileExists && !IsVirtual) IsChecked = false;

                    NotifyPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        bool hasErrors;

        public bool HasErrors
        {
            get { return hasErrors; }
            set
            {
                if (SetValue(value, ref hasErrors)) NotifyPropertyChanged(nameof(Icon));
            }
        }

        public string Icon
        {
            get
            {
                string retval = "\\Icons\\";

                if (isToolBox)
                {
                    retval += "Toolbox";
                }
                else if (isSavedAsSpeekPak)
                {
                    retval += "SpeedPak";
                }
                else
                {
                    switch (DocumentType)
                    {
                        case SwDmDocumentType.swDmDocumentPart:
                            retval += "Part";
                            break;
                        case SwDmDocumentType.swDmDocumentAssembly:
                            retval += "Assembly";
                            break;
                        case SwDmDocumentType.swDmDocumentDrawing:
                            retval += "Drawing";
                            break;
                        default:
                            retval += "SolidWorks32";
                            break;
                    }
                }

                //if (isSuppressed) retval += "Suppressed";

                if (!FileExists)
                {
                    retval += "Missing";
                }
                else if (hasErrors)
                {
                    retval += "Warning";
                }
                else if (version == Properties.Settings.Default.Version)
                {
                    retval += "Ok";
                }
                else if (IsReadOnly)
                {
                    retval += "Locked";
                }

                return retval += ".png";
            }
        }

        bool isChecked = Properties.Settings.Default.CheckNodesByDefault;

        public bool IsChecked
        {
            get { return isChecked; }
            set
            {
                if (!FileExists) value = false;
                SetValue(value, ref isChecked);
            }
        }

        public bool IsEnabled
        {
            get
            {
                //if (isToolBox) return false;
                return FileExists;
            }
        }

        bool isExpanded = Properties.Settings.Default.ExpandNodesByDefault;

        public bool IsExpanded
        {
            get { return isExpanded; }
            set { SetValue(value, ref isExpanded); }
        }

        bool isSavedAsSpeekPak;

        public bool IsSavedAsSpeedPak
        {
            get { return isSavedAsSpeekPak; }
            set
            {
                if (SetValue(value, ref isSavedAsSpeekPak))
                {
                    NotifyPropertyChanged(nameof(Icon));
                }
            }
        }

        public int ProcessedCount
        {
            get
            {
                int i = 0;

                foreach (ComponentNode node in Components)
                {
                    if (!node.IsChecked) i++;

                    i += node.ProcessedCount;
                }

                return i;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                if (isVirtual) return false;

                if (FileExists)
                {
                    FileInfo fi = new FileInfo(FilePath);
                    return fi.IsReadOnly;
                }

                return false;
            }
        }

        bool isToolBox;

        public bool IsToolBox
        {
            get { return isToolBox; }
            set
            {
                if (SetValue(value, ref isToolBox))
                {
                    if (isToolBox) IsChecked = false;
                    NotifyPropertyChanged(nameof(Icon));
                    NotifyPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        public bool IsValidType
        {
            get { return (DocumentType == SwDmDocumentType.swDmDocumentPart || DocumentType == SwDmDocumentType.swDmDocumentAssembly) && !filePath.Contains("~$"); }
        }

        bool isVirtual;

        public bool IsVirtual
        {
            get { return isVirtual; }
            set
            {
                if (SetValue(value, ref isVirtual))
                {
                    if (isVirtual) IsChecked = Properties.Settings.Default.CheckNodesByDefault;
                    NotifyPropertyChanged(nameof(FileExists));
                    NotifyPropertyChanged(nameof(Icon));
                }
            }
        }

        public int ToProcessCount
        {
            get { return Count - ProcessedCount; }
        }

        string version;

        public string Version
        {
            get { return version; }
            set
            {
                if (SetValue(value, ref version))
                {
                    if (version != Properties.Settings.Default.Version && Properties.Settings.Default.CheckIfNodeOutOfDate) IsChecked = true;
                }
            }
        }

        #endregion

        #region ContainsFilePath

        public bool ContainsPath(ComponentNode node, bool includeChildren)
        {
            return ContainsPath(node.FilePath, includeChildren);
        }

        public bool ContainsPath(string filePath, bool includeChildren)
        {
            return ContainsPath(filePath, includeChildren, Components);
        }

        public static bool ContainsPath(ComponentNode node, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            return ContainsPath(node.FilePath, includeChildren, nodesToSearch);
        }

        public static bool ContainsPath(string filePath, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            if (includeChildren)
            {
                return nodesToSearch.Any(n => Compare(filePath, n.FilePath) || n.ContainsPath(filePath, includeChildren));
            }
            else
            {
                return nodesToSearch.Any(n => Compare(filePath, n.FilePath));
            }
        }

        #endregion

        #region ContainsMatchingNode

        public bool ContainsMatchingNode(ComponentNode node, bool includeChildren)
        {
            return ContainsMatchingNode(node.FilePath, node.ConfigurationName, includeChildren, Components);
        }

        public bool ContainsMatchingNode(string filePath, string configurationName, bool includeChildren)
        {
            return ContainsMatchingNode(filePath, configurationName, includeChildren, Components);
        }

        public static bool ContainsMatchingNode(ComponentNode node, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            return ContainsMatchingNode(node.FilePath, node.ConfigurationName, includeChildren, nodesToSearch);
        }

        public static bool ContainsMatchingNode(string filePath, string configurationName, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            if (includeChildren)
            {
                return nodesToSearch.Any(n => Compare(filePath, n.FilePath) && Compare(configurationName, n.ConfigurationName) || n.ContainsMatchingNode(filePath, configurationName, true));
            }
            else
            {
                return nodesToSearch.Any(n => Compare(filePath, n.FilePath) && Compare(configurationName, n.ConfigurationName));
            }
        }

        #endregion

        #region GetDocumentType

        public static SwDmDocumentType GetDocumentType(string path)
        {
            switch (Path.GetExtension(path).ToLower())
            {
                case ".sldprt":
                    return SwDmDocumentType.swDmDocumentPart;
                case ".sldasm":
                    return SwDmDocumentType.swDmDocumentAssembly;
                case ".slddrw":
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        public static SwDmDocumentType GetDocumentType(swDocumentTypes_e docType)
        {
            switch (docType)
            {
                case swDocumentTypes_e.swDocPART:
                    return SwDmDocumentType.swDmDocumentPart;
                case swDocumentTypes_e.swDocASSEMBLY:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case swDocumentTypes_e.swDocDRAWING:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        #endregion

        #region GetExistingNode

        public ComponentNode GetExistingNode(ComponentNode node, bool includeChildren)
        {
            return GetExistingNode(node, includeChildren, Components);
        }

        public ComponentNode GetExistingNode(string filePath, string configurationName, bool includeChildren)
        {
            return GetExistingNode(filePath, configurationName, includeChildren, Components);
        }

        public static ComponentNode GetExistingNode(ComponentNode node, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            return GetExistingNode(node.FilePath, node.ConfigurationName, includeChildren, nodesToSearch);
        }

        public static ComponentNode GetExistingNode(string filePath, string configurationName, bool includeChildren, IEnumerable<ComponentNode> nodesToSearch)
        {
            foreach (ComponentNode node in nodesToSearch)
            {
                if (Compare(filePath, node.FilePath) && Compare(configurationName, node.ConfigurationName)) return node;

                if (includeChildren)
                {
                    ComponentNode existingNode = node.GetExistingNode(filePath, configurationName, true);
                    if (existingNode != null) return existingNode;
                }
            }

            return null;
        }

        #endregion

        #region Notification

        private void ComponentsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (ComponentNode node in e.NewItems)
                {
                    node.PropertyChanged += ChildPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (ComponentNode node in e.OldItems)
                {
                    node.PropertyChanged -= ChildPropertyChanged;
                }
            }

            NotifyPropertyChanged(nameof(Count));
            NotifyPropertyChanged(nameof(ProcessedCount));
            NotifyPropertyChanged(nameof(ToProcessCount));
        }

        private void ChildPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(Count):
                    NotifyPropertyChanged(nameof(Count));
                    NotifyPropertyChanged(nameof(ToProcessCount));
                    NotifyPropertyChanged(nameof(ProcessedCount));
                    break;
                case nameof(IsChecked):
                case nameof(ToProcessCount):
                    NotifyPropertyChanged(nameof(ProcessedCount));
                    NotifyPropertyChanged(nameof(ToProcessCount));
                    break;
                default:
                    break;
            }
        }

        #endregion

        #region Utilities

        public override string ToString()
        {
            if (Properties.Settings.Default.IgnoreConfigurations) return documentName;

            string retVal = documentName;
            if (!string.IsNullOrEmpty(configurationName)) retVal = string.Format("{0} ({1})", documentName, configurationName);
            if (isVirtual) retVal = string.Format("[{0}]", retVal);

            return retVal;
        }

        public List<string> GetMissingFiles(bool includeChildren)
        {
            List<string> missingFiles = new List<string>();

            foreach (ComponentNode node in Components)
            {
                if (!node.FileExists && !missingFiles.Any(p => Compare(p, node.FilePath))) missingFiles.Add(node.FilePath);

                if (includeChildren)
                {
                    foreach (string path in node.GetMissingFiles(includeChildren))
                    {
                        if (!missingFiles.Any(p => Compare(p, path))) missingFiles.Add(path);
                    }
                }
            }

            return missingFiles;
        }

        public int GetMissingFilesCount(bool includeChildren)
        {
            return GetMissingFiles(includeChildren).Count;
        }

        public List<string> GetFilesWithErrors(bool includeChildren)
        {
            List<string> filesWithErrors = new List<string>();

            foreach (ComponentNode node in Components)
            {
                if (node.HasErrors && !filesWithErrors.Any(p => Compare(p, node.FilePath))) filesWithErrors.Add(node.FilePath);

                if (includeChildren)
                {
                    foreach (string path in node.GetFilesWithErrors(includeChildren))
                    {
                        if (!filesWithErrors.Any(p => Compare(p, path))) filesWithErrors.Add(path);
                    }
                }
            }

            return filesWithErrors;
        }

        public int GetFilesWithErrorsCount(bool includeChildren)
        {
            return GetFilesWithErrors(includeChildren).Count;
        }

        public List<string> GetToolboxFiles(bool includeChildren)
        {
            List<string> toolboxFiles = new List<string>();

            foreach (ComponentNode node in Components)
            {
                if (node.IsToolBox && !toolboxFiles.Any(s => Compare(s, node.FilePath))) toolboxFiles.Add(node.FilePath);

                if (includeChildren)
                {
                    foreach (string path in node.GetToolboxFiles(includeChildren))
                    {
                        if (!toolboxFiles.Any(s => Compare(s, path))) toolboxFiles.Add(path);
                    }
                }
            }

            return toolboxFiles;
        }

        public int GetToolboxCount(bool includeChildren)
        {
            return GetToolboxFiles(includeChildren).Count;
        }

        public List<string> GetSpeedPakFiles(bool includeChildren)
        {
            List<string> speedpakFiles = new List<string>();

            foreach (ComponentNode node in Components)
            {
                if (node.IsSavedAsSpeedPak && !speedpakFiles.Any(s => Compare(s, node.FilePath))) speedpakFiles.Add(node.FilePath);

                if (includeChildren)
                {
                    foreach (string path in node.GetSpeedPakFiles(includeChildren))
                    {
                        if (!speedpakFiles.Any(s => Compare(s, path))) speedpakFiles.Add(path);
                    }
                }
            }

            return speedpakFiles;
        }

        public int GetSpeedPakCount(bool includeChildren)
        {
            return GetSpeedPakFiles(includeChildren).Count;
        }

        public List<ComponentNode> GetVirtualNodes(bool includeChildren)
        {
            List<ComponentNode> nodes = new List<ComponentNode>();

            foreach (ComponentNode node in Components)
            {
                if (node.IsVirtual) nodes.Add(node);
                if (includeChildren) nodes.AddRange(node.GetVirtualNodes(true));
            }

            return nodes;
        }

        public int GetVirtualNodesCount(bool includeChildren)
        {
            return GetVirtualNodes(includeChildren).Count;
        }

        #endregion

    }
}
