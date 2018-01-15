using BaseObjects;
using PrepareDocuments.DocumentManager;
using PrepareDocuments.SolidWorksTools;
using PrepareDocuments.Views;
using SolidWorksConnectionTools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using UpdateDocumentsAddIn;

namespace PrepareDocuments
{
    class MainWindowViewModel : NotifyableObject
    {
        public MainWindowViewModel()
        {
            timer = new System.Timers.Timer() { Interval = 5000 };
            timer.Elapsed += Timer_Elapsed;
            timer.Start();

            MasterNode = new ComponentNode() { IsChecked = false };
            MasterNode.PropertyChanged += ChildMessageRaised;

            dmConnector = new DocumentManagerConnector(Properties.Settings.Default.DocumentManagerLicense, Properties.Settings.Default.SearchPaths);
            dmConnector.PropertyChanged += ChildMessageRaised;
            Properties.Settings.Default.DocumentManagerVersion = dmConnector.Version;
            Reporting.GenerateVersionInfo();

            swConnector = new SolidWorksConnector();
            swConnector.PropertyChanged += ChildMessageRaised;
            if (swConnector.IsLoaded) Properties.Settings.Default.SearchPaths = swConnector.GetSolidWorksSearchPaths();

            Message = string.Format("{0} | {1}", swConnector.Message, dmConnector.Message);

            Loader = new DocumentLoader(dmConnector, swConnector, MasterNode);
            Loader.PropertyChanged += ChildMessageRaised;

            Updater = new SolidWorksUpdater(swConnector, MasterNode);
            Updater.PropertyChanged += ChildMessageRaised;
        }

        #region Fields

        DocumentManagerConnector dmConnector;
        SolidWorksConnector swConnector;

        DocumentLoader Loader;
        SolidWorksUpdater Updater;

        DateTime lastMessageSent;
        System.Timers.Timer timer;

        #endregion

        #region Properties

        public bool AllAppsLoaded
        {
            get { return DocManagerIsLoaded && SolidWorksIsLoaded; }
        }

        public bool DocManagerIsLoaded
        {
            get { return dmConnector.IsLoaded; }
        }

        public ComponentNode MasterNode { get; private set; }

        public override string Message
        {
            get { return base.Message; }
            protected set
            {
                base.Message = value;
                if (!string.IsNullOrEmpty(base.Message))
                {
                    lastMessageSent = DateTime.Now;
                    timer.Start();
                }
            }
        }

        public bool SolidWorksIsLoaded
        {
            get { return swConnector.IsLoaded; }
        }

        #endregion

        #region Commands

        #region ClearItems

        DelegateCommand clearItemsCommand;
        public DelegateCommand ClearItemsCommand
        {
            get { return clearItemsCommand ?? (clearItemsCommand = new DelegateCommand(ClearTree)); }
        }

        #endregion

        #region Connect SolidWorks

        DelegateCommand connectSolidWorksCommand;

        public DelegateCommand ConnectSolidWorksCommand
        {
            get { return connectSolidWorksCommand ?? (connectSolidWorksCommand = new DelegateCommand(() => swConnector.LaunchSolidWorks())); }
        }

        #endregion

        #region LoadDirectory

        DelegateCommand loadDirectoryCommand;

        public DelegateCommand LoadDirectoryCommand
        {
            get { return loadDirectoryCommand ?? (loadDirectoryCommand = new DelegateCommand(Loader.LoadDirectory, () => DocManagerIsLoaded)); }
        }

        #endregion

        #region LoadFiles

        DelegateCommand loadFilesCommand;

        public DelegateCommand LoadFilesCommand
        {
            get { return loadFilesCommand ?? (loadFilesCommand = new DelegateCommand(Loader.SelectDocumentToLoad, () => DocManagerIsLoaded)); }
        }

        #endregion

        #region LoadFromSolidWorks

        DelegateCommand loadFromSolidWorksCommand;

        public DelegateCommand LoadFromSolidWorksCommand
        {
            get { return loadFromSolidWorksCommand ?? (loadFromSolidWorksCommand = new DelegateCommand(Loader.LoadSolidWorksDocuments)); }
        }

        #endregion

        #region PrepareFiles

        DelegateCommand prepareFilesCommand;

        public DelegateCommand PrepareFilesCommand
        {
            get { return prepareFilesCommand ?? (prepareFilesCommand = new DelegateCommand(Updater.UpdateSolidWorksFiles)); }
        }

        #endregion

        #region RemoveWithErrors

        DelegateCommand removeWithErrorsCommand;

        public DelegateCommand RemoveWithErrorsCommand
        {
            get { return removeWithErrorsCommand ?? (removeWithErrorsCommand = new DelegateCommand(() => RemoveWithErrors(MasterNode.Components))); }
        }

        private void RemoveWithErrors(IList<ComponentNode> nodes)
        {
            for (int i = nodes.Count - 1; i > -1; i--)
            {
                if (nodes[i].HasErrors)
                {
                    nodes.RemoveAt(i);
                }
                else
                {
                    RemoveWithErrors(nodes[i].Components);
                }
            }
        }

        #endregion

        #region RemoveMissingComponents

        DelegateCommand removeMissingComponentsCommand;

        public DelegateCommand RemoveMissingComponentsCommand
        {
            get { return removeMissingComponentsCommand ?? (removeMissingComponentsCommand = new DelegateCommand(() => RemoveMissingComponents(MasterNode.Components))); }
        }

        private static void RemoveMissingComponents(IList<ComponentNode> nodes)
        {
            for (int i = nodes.Count - 1; i > -1; i--)
            {
                if (!nodes[i].FileExists)
                {
                    nodes.RemoveAt(i);
                }
                else
                {
                    RemoveMissingComponents(nodes[i].Components);
                }
            }
        }

        #endregion

        #region RemoveSpeedPakComponents

        DelegateCommand removeSpeedPakCommand;

        public DelegateCommand RemoveSpeedPakCommand
        {
            get { return removeSpeedPakCommand ?? (removeSpeedPakCommand = new DelegateCommand(() => RemoveSpeedPak(MasterNode.Components))); }
        }

        private void RemoveSpeedPak(IList<ComponentNode> nodes)
        {
            for (int i = nodes.Count - 1; i > -1; i--)
            {
                if (nodes[i].IsSavedAsSpeedPak)
                {
                    nodes.RemoveAt(i);
                }
                else
                {
                    RemoveSpeedPak(nodes[i].Components);
                }
            }
        }

        #endregion

        #region RemoveToolboxComponents

        DelegateCommand removeToolboxComponentsCommand;

        public DelegateCommand RemoveToolboxComponentsCommand
        {
            get { return removeToolboxComponentsCommand ?? (removeToolboxComponentsCommand = new DelegateCommand(() => RemoveToolboxComponents(MasterNode.Components))); }
        }

        private static void RemoveToolboxComponents(IList<ComponentNode> nodes)
        {
            for (int i = nodes.Count - 1; i > -1; i--)
            {
                if (nodes[i].IsToolBox)
                {
                    nodes.RemoveAt(i);
                }
                else
                {
                    RemoveToolboxComponents(nodes[i].Components);
                }
            }
        }

        #endregion

        #region RemoveVirtualComponents

        DelegateCommand removeVirtualComponentsCommand;

        public DelegateCommand RemoveVirtualComponentsCommand
        {
            get { return removeVirtualComponentsCommand ?? (removeVirtualComponentsCommand = new DelegateCommand(() => RemoveVirtualComponents(MasterNode.Components))); }
        }

        private static void RemoveVirtualComponents(IList<ComponentNode> nodes)
        {
            for (int i = nodes.Count - 1; i > -1; i--)
            {
                if (nodes[i].IsVirtual)
                {
                    nodes.RemoveAt(i);
                }
                else
                {
                    RemoveVirtualComponents(nodes[i].Components);
                }
            }
        }

        #endregion

        #region Reporting

        DelegateCommand saveMissingFilesCommand;

        public DelegateCommand SaveMissingFilesCommand
        {
            get { return saveMissingFilesCommand ?? (saveMissingFilesCommand = new DelegateCommand(() => Message = Reporting.SaveReport("Missing Files", MasterNode.GetMissingFiles(true)))); }
        }

        DelegateCommand saveFilesWithErrorsCommand;

        public DelegateCommand SaveFilesWithErrorsCommand
        {
            get { return saveFilesWithErrorsCommand ?? (saveFilesWithErrorsCommand = new DelegateCommand(() => Message = Reporting.SaveReport("Files with Errors", MasterNode.GetFilesWithErrors(true)))); }
        }

        DelegateCommand saveSpeedPakFilesCommand;

        public DelegateCommand SaveSpeedPakFilesCommand
        {
            get { return saveSpeedPakFilesCommand ?? (saveSpeedPakFilesCommand = new DelegateCommand(() => Message = Reporting.SaveReport("Speedpak Files", MasterNode.GetSpeedPakFiles(true)))); }
        }

        #endregion

        #region ToggleByVersion

        DelegateCommand toggleByVersionCommand;
        public DelegateCommand ToggleByVersionCommand { get { return toggleByVersionCommand ?? (toggleByVersionCommand = new DelegateCommand(() => ToggleIsOutOfDate(MasterNode.Components))); } }

        private static void ToggleIsOutOfDate(IEnumerable<ComponentNode> nodes)
        {
            foreach (ComponentNode node in nodes)
            {
                ToggleIsOutOfDate(node.Components);
                node.IsChecked = node.Version != Properties.Settings.Default.Version;
            }
        }

        #endregion

        #region ToggleHasErrors

        DelegateCommand toggleHasErrorsOnCommand;

        public DelegateCommand ToggleHasErrorsOnCommand
        {
            get { return toggleHasErrorsOnCommand ?? (toggleHasErrorsOnCommand = new DelegateCommand(() => ToggleHasErrors(MasterNode.Components, true))); }
        }

        DelegateCommand toggleHasErrorsOffCommand;

        public DelegateCommand ToggleHasErrorsOffCommand
        {
            get { return toggleHasErrorsOffCommand ?? (toggleHasErrorsOffCommand = new DelegateCommand(() => ToggleHasErrors(MasterNode.Components, false))); }
        }


        private void ToggleHasErrors(IEnumerable<ComponentNode> nodes, bool value)
        {
            foreach (ComponentNode node in nodes)
            {
                if (node.HasErrors) node.IsChecked = value;
                ToggleHasErrors(node.Components, value);
            }
        }

        #endregion

        #region ToggleIsChecked

        DelegateCommand toggleIsCheckedOnCommand;
        public DelegateCommand ToggleIsCheckedOnCommand { get { return toggleIsCheckedOnCommand ?? (toggleIsCheckedOnCommand = new DelegateCommand(() => ToggleIsChecked(MasterNode.Components, true))); } }

        DelegateCommand toggleIsCheckedOffCommand;
        public DelegateCommand ToggleIsCheckedOffCommand { get { return toggleIsCheckedOffCommand ?? (toggleIsCheckedOffCommand = new DelegateCommand(() => ToggleIsChecked(MasterNode.Components, false))); } }

        private static void ToggleIsChecked(IEnumerable<ComponentNode> nodes, bool value)
        {
            foreach (ComponentNode node in nodes)
            {
                ToggleIsChecked(node.Components, value);
                node.IsChecked = value;
            }
        }

        #endregion

        #region ToggleIsExpanded

        DelegateCommand collapseItemsCommand;
        public DelegateCommand CollapseItemsCommand { get { return collapseItemsCommand ?? (collapseItemsCommand = new DelegateCommand(() => ToggleIsExpanded(MasterNode.Components, false))); } }

        DelegateCommand expandItemsCommand;
        public DelegateCommand ExpandItemsCommand { get { return expandItemsCommand ?? (expandItemsCommand = new DelegateCommand(() => ToggleIsExpanded(MasterNode.Components, true))); } }

        private static void ToggleIsExpanded(IEnumerable<ComponentNode> nodes, bool value)
        {
            foreach (ComponentNode node in nodes)
            {
                ToggleIsExpanded(node.Components, value);
                node.IsExpanded = value;
            }
        }

        #endregion

        #region ToggleIsSpeedPak

        DelegateCommand toggleIsSpeedPakOnCommand;

        public DelegateCommand ToggleIsSpeedPakOnCommand
        {
            get { return toggleIsSpeedPakOnCommand ?? (toggleIsSpeedPakOnCommand = new DelegateCommand(() => ToggleIsSpeedPak(MasterNode.Components, true))); }
        }

        DelegateCommand toggleIsSpeedPakOffCommand;

        public DelegateCommand ToggleIsSpeedPakOffCommand
        {
            get { return toggleIsSpeedPakOffCommand ?? (toggleIsSpeedPakOffCommand = new DelegateCommand(() => ToggleIsSpeedPak(MasterNode.Components, true))); }
        }

        private static void ToggleIsSpeedPak(IEnumerable<ComponentNode> nodes, bool value)
        {
            foreach (ComponentNode node in nodes)
            {
                if (node.IsSavedAsSpeedPak) node.IsChecked = value;
                ToggleIsSpeedPak(node.Components, value);
            }
        }

        #endregion

        #region ToggleIsToolbox

        DelegateCommand toggleIsToolboxOnCommand;

        public DelegateCommand ToggleIsToolboxOnCommand
        {
            get { return toggleIsToolboxOnCommand ?? (toggleIsToolboxOnCommand = new DelegateCommand(() => ToggleIsToolbox(MasterNode.Components, true))); }
        }

        DelegateCommand toggleIsToolboxOffCommand;

        public DelegateCommand ToggleIsToolboxOffCommand
        {
            get { return toggleIsToolboxOffCommand ?? (toggleIsToolboxOffCommand = new DelegateCommand(() => ToggleIsToolbox(MasterNode.Components, false))); }
        }

        private void ToggleIsToolbox(IEnumerable<ComponentNode> nodes, bool value)
        {
            foreach (ComponentNode node in nodes)
            {
                if (node.IsToolBox) node.IsChecked = value;
                ToggleIsToolbox(node.Components, value);
            }
        }

        #endregion

        #region ShowOptions

        DelegateCommand showOptionsCommand;

        public DelegateCommand ShowOptionsCommand
        {
            get { return showOptionsCommand ?? (showOptionsCommand = new DelegateCommand(ShowOptions)); }
        }

        private void ShowOptions()
        {
            OptionsView v = new OptionsView();
            v.ShowDialog();
        }

        #endregion

        #endregion

        #region User Interface

        private void CheckForClear()
        {
            if (Keyboard.Modifiers != ModifierKeys.None) MasterNode.Components.Clear();
        }

        private void ClearTree()
        {
            MasterNode.Components.Clear();
            Message = string.Empty;
        }

        #endregion

        #region Notifications

        protected override void ChildMessageRaised(object sender, PropertyChangedEventArgs e)
        {
            if (sender == swConnector && e.PropertyName == nameof(swConnector.IsLoaded))
            {
                NotifyPropertyChanged(nameof(SolidWorksIsLoaded));
                NotifyPropertyChanged(nameof(AllAppsLoaded));
                return;
            }

            if (sender == dmConnector && e.PropertyName == nameof(dmConnector.IsLoaded))
            {
                NotifyPropertyChanged(nameof(DocManagerIsLoaded));
                NotifyPropertyChanged(nameof(AllAppsLoaded));
                return;
            }

            base.ChildMessageRaised(sender, e);

            try
            {
                Application.Current?.Dispatcher?.Invoke(DispatcherPriority.Background, new Action(delegate { }));
            }
            catch (Exception)
            {
                //Do Nothing if the dipatcher fails
            }
        }

        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            TimeSpan timePassed = DateTime.Now - lastMessageSent;
            if (timePassed.Seconds >= 10)
            {
                Message = string.Empty;
                timer.Stop();
            }
        }

        #endregion

    }
}
