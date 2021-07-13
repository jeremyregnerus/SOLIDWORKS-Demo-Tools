// <copyright file="UpdateDocuments.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Updates SolidWorks documents.
    /// </summary>
    public class UpdateDocuments
    {
        private const string VersionPropertyName = "VersionInfo";
        private static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        private static List<string> errorDocuments;
        private static List<string> externalReferenceDocuments;
        private static List<string> helixDocuments;
        private static List<string> multipleConfigDocuments;
        private static List<string> openDocuments;
        private static List<string> processedDocuments;

        public void UpdateActiveDocuments()
        {
            foreach (ModelDoc2 model in AddIn.SolidWorks.GetDocuments())
            {
                if (model.Visible && (model.GetType() == (int)swDocumentTypes_e.swDocPART || model.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY))
                {
                    UpdateModel(model);
                }
            }
        }

        public void UpdateModel(string filePath)
        {

        }

        public void UpdateModel(ModelDoc2 model)
        {

        }

        private static ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            int errors = 0;
            ModelDoc2 swModel = AddIn.SolidWorks.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return swModel;
        }

        private static void UpdateTreeItem(TreeControlItem treeControlItem, ModelDoc2 model)
        {
            if (treeControlItem is null)
            {
                return;
            }

            switch ((swTreeControlItemType_e)treeControlItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateTreeItem(treeControlItem.GetFirstChild(), model);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)treeControlItem.Object;

                    if (ExcludedFeatureTypes.Contains(swFeature.GetTypeName2()))
                    {
                        UpdateTreeItem(treeControlItem.GetFirstChild(), model);
                    }

                    UpdateFeature(swFeature, model);
                    break;
                default:
                    return;
            }

            treeControlItem.Expanded = false;
            UpdateTreeItem(treeControlItem.GetNext(), model);
        }
    }
}
