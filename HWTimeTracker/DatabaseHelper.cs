using System.IO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Names
{
    internal class DatabaseHelper
    {
        public string databaseFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        // WHEN DEBUGING, PLEASE SET DROP DOWN TO "Debug"!!!!!
#if DEBUG
        "Homework Time Tracker - Development",
        // WHEN RELEASING, PLEASE SET DROP DOWN TO "Release"!!!!!
#else
        "Homework Time Tracker",
#endif
        "Database");


        // Constructor
        public DatabaseHelper()
        {
            Directory.CreateDirectory(databaseFolder);
        }


        // Properties
        public string timeDataPath => Path.Combine(databaseFolder, "TimeData.db");
        public string classesPath => Path.Combine(databaseFolder, "Classes.db");
    }
}
