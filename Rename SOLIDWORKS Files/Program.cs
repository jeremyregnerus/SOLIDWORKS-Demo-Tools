// <copyright file="Program.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SolidWorksConnectionTools;
using SolidWorksTree;

namespace RenameSOLIDWORKSFiles
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "Because")]
    public class Program
    {
        [STAThread]
#pragma warning disable IDE0060 // Remove unused parameter
        public static void Main(string[] args)
        {
            Console.WriteLine("Starting Application...");

            OpenFileDialog dialog = new OpenFileDialog() { Title = "Choose a file to process.", Multiselect = false, Filter = "Assembly Files (*.sldasm)|*.sldasm|Part Files (*.sldprt)|*.sldprt" };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Node node = new Node(dialog.FileName, new DocumentManagerConnector().DmApp, null, new List<string>());
                PrintNode(node, 0);
            }

            Console.ReadLine();
        }

        private static void PrintNode(Node node, int i)
        {
            Console.WriteLine($"{GetSpace(i)} {node} | IsCopy: {node.IsCopy}");

            foreach (Node child in node.Children)
            {
                PrintNode(child, i + 1);
            }
        }

        private static string GetSpace(int length)
        {
            string space = string.Empty;

            for (int i = 0; i < length; i++)
            {
                space = '\t' + space;
            }

            return space;
        }
    }
}
