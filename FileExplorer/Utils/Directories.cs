using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using Colorful;
using FileEplorer;
using Console = Colorful.Console;

namespace FileExplorer.Utils
{
    class Directories
    {
        public static string DirRoot = "C:\\";
        public static string User = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            private static List<string> lastDirs = new List<string>();
            public static string[] UserFiles = Directory.GetDirectories(User);
        public static bool IsHidden(string path)
        {
            var attributes = File.GetAttributes(path);
            return attributes.HasFlag(FileAttributes.Hidden) || attributes.HasFlag(FileAttributes.System);
        }
        public static void CopyDirectory(string sourceDir, string destinationDir)
        {

            Directory.CreateDirectory(destinationDir);
            foreach (var filePath in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(filePath);
                string destFilePath = Path.Combine(destinationDir, fileName);
                File.Copy(filePath, destFilePath, overwrite: true);
            }
            foreach (var directoryPath in Directory.GetDirectories(sourceDir))
            {
                string dirName = Path.GetFileName(directoryPath);
                string destSubDir = Path.Combine(destinationDir, dirName);
                CopyDirectory(directoryPath, destSubDir);
            }
        }
        public static void Folders()
        {
            while (true)
            {
                Show();
                Console.WriteLine("Enter b to go back");
                Logs.Log("Enter Option> ");
                string input = Console.ReadLine();

                if (input == "b" || input == "B")
                {

                    Explorer.ChosenDir = Directory.GetParent(Explorer.ChosenDir)?.FullName ?? Explorer.ChosenDir;
                    continue;
                }
                else if (int.TryParse(input, out int selectedIndex) && selectedIndex > 0 && selectedIndex <= lastDirs.Count)
                {
                    string dir = lastDirs[selectedIndex - 1];
                    //string open = Explorer.ChosenDir = lastDirs[selectedIndex - 1];
                    Logs.Log("[1: Open | 2: Delete | 3: Copy | 4: Create]");
                    Console.Write("\nEnter option > "); input = Console.ReadLine();
                    if (input == "1")
                    {
                        Console.Clear();
                        Explorer.ChosenDir = dir;
                        continue;
                    }
                    else if (input == "2")
                    {
                        Console.Clear();
                        try
                        {
                            Console.Write($"Deleting > {dir}\n");
                            Directory.Delete(dir, true);
                        }
                        catch (Exception ex)
                        {
                            Logs.Error($"{ex}\n");
                        }

                    }
                    else if (input == "3")
                    {
                        Console.Clear();
                        try
                        {
                            string destination = Path.Combine(Explorer.ChosenDir, Path.GetFileName(dir) + "_copy");
                            CopyDirectory(dir, destination);
                            Console.WriteLine($"Copied {dir} to {destination}");
                        }
                        catch (Exception ex)
                        {
                            Logs.Error($"{ex}\n");
                        }
                    }
                    else if (input == "4") 
                    {
                        Logs.Log("Enter Folder Name > "); input = Console.ReadLine();
                        string FolderName = lastDirs[selectedIndex - 1] + @"\" +  input;
                        if (!Directory.Exists(FolderName))
                        {
                            try 
                            {
                                Logs.Log($"Creating Directory: {FolderName}\n"); Directory.CreateDirectory(FolderName);
                            } catch(Exception ex) { Logs.Error($"{ex}\n"); }
                        }
                        Console.Clear();
                    }
                        else
                    {
                        Logs.Error("Invalid input\n");
                    }
                }
            }
        }



         public static void Show()
         {

             ///////////////
             if (!Directory.Exists(Explorer.ChosenDir))
                 {
                     Console.WriteLine("Directory does not exist.");
                     return;
                 }

                 string[] dirs = Directory.GetDirectories(Explorer.ChosenDir);
                 lastDirs.Clear();

                 Console.WriteLine($"\nCurrent Directory: {Explorer.ChosenDir}");
                 Console.WriteLine("Folders:", Color.DarkBlue);

                 int i = 0;
                 foreach (var dir in dirs)
                 {
                     if (IsHidden(dir))
                         continue;

                     i++;
                     lastDirs.Add(dir);
                     Console.WriteLine($"[{i}] " + Path.GetFileName(dir));
                 }
                 if (i == 0)
                 {
                     Console.WriteLine("No folders found.");
                 }
                 string[] files = Directory.GetFiles(Explorer.ChosenDir);
                 Console.WriteLine("\nFiles:", Color.Cyan);
                 foreach (var file in files)
                 {
                     if (IsHidden(file))
                         continue;
                     i++;
                     Console.WriteLine($"[{i}] " + Path.GetFileName(file));
                 }
                 if (i == 0)
                 {
                    Console.WriteLine("No files found");
                 }

         } 
    }

}


