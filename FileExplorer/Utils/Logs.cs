using System;
using System.Drawing;
using System.IO;
using System.Threading;
using Colorful;
using Console = Colorful.Console;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileExplorer.Utils
{
    class Logs
    {

        public static void Log(string message, Color color)
        {
            Console.Write("[FileExplorer]> ", Color.DarkGray);
            Console.Write(message, color);
        }
        public static void Log(string message)
        {
            Console.Write("[FileExplorer]> ", Color.DarkGray);
            Console.Write(message, Color.LightGray);
        }

        public static void Info(string message)
        {
            Console.Write("[FileExplorer]>[Info]> ", Color.LightCoral);
            Console.Write(message, Color.LightGray);
        }
        public static void Error(string message)
        {
            Console.Write("[Error]> " + message, Color.Red);
        }
        
    }
}
