using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System.IO;
using Microsoft.Win32;
using System.Windows;
using System.Diagnostics;
using System.Linq;

namespace Rename_SOLIDWORKS_Files
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> suppressedFiles = new List<string>();
            List<ComponentInfo> componentList = new List<ComponentInfo>();

            try
            {
                SldWorks swApp = (SldWorks)System.Runtime.InteropServices.Marshal.GetActiveObject("SldWorks.Application");

                if (swApp == null)
                {
                    Console.WriteLine("Failed to connect to SOLIDWORKS.");
                    return;
                }

                Console.WriteLine("Connected to SOLIDWORKS.");

                ModelDoc2 activeDoc = (ModelDoc2)swApp.ActiveDoc;

                Console.WriteLine($"Processing {activeDoc.GetPathName()}.");

                if (activeDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
                {
                    Console.WriteLine($"{activeDoc.GetPathName()} is not an assembly document.");
                    return;
                }

                AssemblyDoc assembly = (AssemblyDoc)activeDoc;

                RenameComponents(activeDoc, componentList, suppressedFiles);

                GenerateReport(componentList, suppressedFiles);
            }
            catch (Exception)
            {
                Console.WriteLine("Failed to connect to SOLIDWORKS.");
                return;
            }
        }

        static void RenameComponents(ModelDoc2 assemblyModel, List<ComponentInfo> componentList, List<string> suppressedFiles)
        {
            Console.WriteLine($"Collecting {((AssemblyDoc)assemblyModel).GetComponentCount(false)} components, please wait...");

            List<object> componentObjects = new List<object>((object[])((AssemblyDoc)assemblyModel).GetComponents(false));

            if (componentObjects == null || componentObjects.Count == 0)
            {
                Console.WriteLine("No Components were cast into the collection.");
                return;
            }

            Console.WriteLine("Finished collecting components from assembly, garbage collection taking place...");
            GC.Collect();

            int i = 1;
            int count = componentObjects.Count;

            foreach (object compObject in componentObjects)
            {
                Component2 component = (Component2)compObject;

                if (component.IsSuppressed())
                {
                    Console.WriteLine($"{i} Suppressed | {component.Name2}");
                    suppressedFiles.Add(component.Name2);
                }
                else if (component.IsPatternInstance())
                {
                    Console.WriteLine($"{i} Pattern Instance | {component.Name2}");
                }
                else if (component.IsSpeedPak)
                {
                    Console.WriteLine($"{i} IsSpeedPack | {component.Name2}");
                    suppressedFiles.Add(component.Name2);
                }
                else if (!component.IsLoaded())
                {
                    Console.Write($"{i} Not Loaded | {component.Name2}");
                    suppressedFiles.Add(component.Name2);
                }
                else
                {
                    ComponentInfo componentInfo = new ComponentInfo(component);

                    if (!componentInfo.IsValid)
                    {
                        Console.WriteLine($"{i} / {count} | Not a valid rename | {componentInfo.OriginalName}");
                        suppressedFiles.Add(component.Name2);
                    }
                    else if (componentList.Where(c => c.IsMatch(componentInfo)).Count() > 0)
                    {
                        Console.WriteLine($"{i} / {count} | Already Exists in list | {componentInfo.OriginalName}");
                    }
                    else
                    {
                        componentList.Add(componentInfo);
                        Console.WriteLine($"{i} / {count} | Added to list | {componentInfo.OriginalName} => {componentInfo.NewName}");
                    }
                }

                i++;
            }

            Console.WriteLine($"Finished processing components. Clearing memory, and starting rename {componentList.Count} components...");

            componentObjects = null;
            GC.Collect();

            SelectionMgr selectionMgr = (SelectionMgr)assemblyModel.SelectionManager;
            SelectData selectData = (SelectData)selectionMgr.CreateSelectData();

            i = 1;
            count = componentList.Count;

            foreach (ComponentInfo componentInfo in componentList)
            {
                assemblyModel.SelectByID(componentInfo.SelectionId, string.Empty, 0, 0, 0);

                // componentInfo.Component.Select4(false, selectData, false);
                componentInfo.Result = (swRenameDocumentError_e)assemblyModel.Extension.RenameDocument(componentInfo.NewName);

                Console.WriteLine($"{i} / {count} | {componentInfo.Result} | {componentInfo.OriginalName} => {componentInfo.NewName}");

                assemblyModel.ClearSelection2(true);

                i++;
            }

            Console.WriteLine($"Finished renaming {componentList.Count} components. Number of suppressed components: {suppressedFiles.Count}");
        }

        private static void GenerateReport(List<ComponentInfo> componentList, List<string> suppressedFiles)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog() { Title = "Save Report", Filter = "Text File|*txt", FileName = $"Renamed Files.txt", AddExtension = true };

                if ((bool)dialog.ShowDialog())
                {
                    using (TextWriter tw = new StreamWriter(dialog.FileName))
                    {
                        tw.WriteLine($"Documents have been renamed to the following.");

                        if (componentList?.Count > 0)
                        {
                            tw.WriteLine(string.Empty);

                            foreach (ComponentInfo componentInfo in componentList)
                            {
                                tw.WriteLine($"{componentInfo.OriginalName} => {componentInfo.NewName} | Result: {componentInfo.Result}");
                            }
                        }

                        if (suppressedFiles.Count > 0)
                        {
                            tw.WriteLine(string.Empty);
                            tw.WriteLine(string.Empty);
                            tw.WriteLine("***The following components were suppressed and may not have been renamed.***");

                            foreach (string fileName in suppressedFiles)
                            {
                                tw.WriteLine(fileName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Failed to generate report", MessageBoxButton.OK);
                throw;
            }
        }
    }
}
