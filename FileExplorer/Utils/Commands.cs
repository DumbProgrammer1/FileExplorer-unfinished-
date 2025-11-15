using System;
using System.Drawing;
using System.IO;
using System.Threading;
using Colorful;
using Console = Colorful.Console;

namespace FileExplorer.Utils
{
    class Commands
    {

        public static readonly HashSet<string> DirRoot = new(StringComparer.OrdinalIgnoreCase)
        {
        "dr", "dirroot", "directoryroot"
        };
        public static readonly HashSet<string> UserDir = new(StringComparer.OrdinalIgnoreCase)
        {
        "user", "users", "userprofile", "profile"
        };
        public static readonly HashSet<string> CustomDir = new(StringComparer.OrdinalIgnoreCase)
        {
            "custom", "customdir", "/c", "/cd", "customdirectory"
        };
        public static readonly HashSet<string> Exit = new(StringComparer.OrdinalIgnoreCase)
        {
            "Exit", "exit", "/E", "/e"
        };
    }
}
