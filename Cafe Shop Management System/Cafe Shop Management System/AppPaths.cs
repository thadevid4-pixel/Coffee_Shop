using System;
using System.Drawing;
using System.IO;

namespace Cafe_Shop_Management_System
{
    /// <summary>
    /// One place for the database connection string and the image folders.
    /// No more hard-coded D: drive paths: the project works from any folder.
    /// </summary>
    internal static class AppPaths
    {
        private static string _dbFile;

        // Looks for Coffee.mdf next to the .exe first, then in the parent folders
        // (so it also works when running from bin\Debug inside the project folder).
        public static string DatabaseFile
        {
            get
            {
                if (_dbFile == null)
                {
                    _dbFile = FindDatabaseFile();
                }
                return _dbFile;
            }
        }

        public static string ConnectionString
        {
            get
            {
                return "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"" + DatabaseFile +
                       "\";Integrated Security=True;Connect Timeout=30";
            }
        }

        public static string UsersDirectory
        {
            get { return Path.Combine(Path.GetDirectoryName(DatabaseFile), "Users_Directory"); }
        }

        public static string ProductDirectory
        {
            get { return Path.Combine(Path.GetDirectoryName(DatabaseFile), "Product_Directory"); }
        }

        // The database stores the FULL path of the picture as it was when the picture was added
        // (for example D:\Safe Folder\...). When the project is moved that path no longer exists.
        // So: try the stored path first, then look for the same file name in the project folder.
        // Returns null when there is no picture.
        public static string ResolveImagePath(string storedPath, string folder)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return null;
            try
            {
                if (File.Exists(storedPath)) return storedPath;
                string alt = Path.Combine(folder, Path.GetFileName(storedPath));
                return File.Exists(alt) ? alt : null;
            }
            catch
            {
                return null;
            }
        }

        // Loads a picture into memory so the file is NOT locked
        // (a locked file can not be replaced when you import a new picture).
        public static Image LoadImageFile(string file)
        {
            try
            {
                if (string.IsNullOrEmpty(file) || !File.Exists(file)) return null;
                using (Image original = Image.FromFile(file))
                {
                    return new Bitmap(original);
                }
            }
            catch
            {
                return null;
            }
        }

        public static Image LoadImage(string storedPath, string folder)
        {
            return LoadImageFile(ResolveImagePath(storedPath, folder));
        }

        public static bool SameFile(string a, string b)
        {
            try
            {
                return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static string FindDatabaseFile()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
            {
                string candidate = Path.Combine(dir, "Coffee.mdf");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
                DirectoryInfo parent = Directory.GetParent(dir);
                dir = (parent == null) ? null : parent.FullName;
            }
            // not found: return the expected place so the error message is clear
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Coffee.mdf");
        }
    }
}
