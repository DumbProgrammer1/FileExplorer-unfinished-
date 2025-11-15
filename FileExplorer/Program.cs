using System;
using System.Drawing;
using System.IO;
using System.Threading;
using Colorful;
using FileExplorer.Utils;
using static System.Net.WebRequestMethods;
using Console = Colorful.Console;

namespace FileEplorer
{

    class Explorer
    {

        public static string Dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
        public static string Input { get; set; }
        public static string ChosenDir { get; set; }
        public static void Main(string[] args)
        {

            Console.Title = "File Explorer...";
             Logs.Log(Dir + "\n\n\n", Color.Gray);
            Logs.Log("Welcome To FileExplorer!\n");
            Logs.Info($"Dir Root = {Directories.DirRoot}\n");
                Logs.Info(Directories.User + "\n");
                Logs.Info("CustomDir = Input\n");
            Logs.Log("CMD : \nStart >  [ DirRoot || User || Custom ] \nCommands>[ Open || Delete || Copy || Create ]\n");
                Logs.Log("Enter Option> ");
                    Input = Console.ReadLine();
            if (Commands.DirRoot.Contains(Input))
            {
                ChosenDir = Directories.DirRoot;
                Directories.Folders(); //Directories.Files();
            } 
            else if (Commands.UserDir.Contains(Input))
            {
                ChosenDir = Directories.User;
                Directories.Folders(); 
            }
            else if (Commands.CustomDir.Contains(Input))
            {
                Logs.Info("Full directory needed!.. \n");
                Logs.Log("enter directory: "); Input = Console.ReadLine();
                    ChosenDir = Input;
                Directories.Folders(); //
            }
            else { Logs.Error("Enter Valid Command!.."); }
            

            Console.ReadKey();

        }

    }

}