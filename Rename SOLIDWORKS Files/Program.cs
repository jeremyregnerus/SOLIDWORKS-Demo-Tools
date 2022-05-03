// <copyright file="Program.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Windows.Forms;
using JSR.BaseClassLibrary;
using SolidWorksTree;

namespace RenameSOLIDWORKSFiles
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "Because.")]
    public class Program
    {
        [STAThread]
#pragma warning disable IDE0060 // Remove unused parameter
        public static void Main(string[] args)
        {
            Console.WriteLine("Starting Application...");

            OpenFileDialog dialog = new OpenFileDialog() { Title = "Choose a file to process.", Multiselect = true, Filter = "SolidWorks Files (*.sldasm, *.sldprt)|*.sldasm;*.sldprt|Assembly Files (*.sldasm)|*.sldasm|Part Files (*.sldprt)|*.sldprt" };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Tree tree = new Tree();
                tree.AddRoots(dialog.FileNames);

                foreach (Node<Item> node in tree.MasterNode.Children)
                {
                    PrintNode(node, 0);
                }

                Console.WriteLine($"Total nodes created: {tree.MasterNode.GetCount(true, false, false)} | Total items: {tree.Items.Count}.");
            }

            Console.ReadLine();
        }

        private static void PrintNode(Node<Item> node, int i)
        {
            Console.WriteLine($"{i} | {GetSpace(i)} {node.Item} | IsCopy: {node.IsCopy}");

            foreach (Node<Item> child in node.Children)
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
