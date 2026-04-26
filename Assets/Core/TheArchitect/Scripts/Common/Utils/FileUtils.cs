using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

using TheArchitect.Extensions;

namespace TheArchitect.Utils
{
    public static class FileUtils
    {
        private const string TEMP_FILE = "tempFile.tmp";
        private static readonly HashSet<char> AsciiCharactersAllowedInURIWithoutEscaping = FileUtils.GetAsciiCharactersAllowedInURI();

        public static bool HasWritePermissionOnDir(string path)
        {
            bool flag = false;
            string path1 = Path.Combine(path, Guid.NewGuid().ToString() + "tempFile.tmp");
            if (Directory.Exists(path))
            {
                try
                {
                    using (FileStream fileStream = new FileStream(path1, FileMode.CreateNew, FileAccess.Write))
                        fileStream.WriteByte(byte.MaxValue);
                    if (File.Exists(path1))
                    {
                        File.Delete(path1);
                        flag = true;
                    }
                }
                catch (Exception ex)
                {
                    flag = false;
                }
            }
            return flag;
        }

        public static void EmptyDirectory(string path)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            foreach (FileSystemInfo file in directoryInfo.GetFiles())
                file.Delete();
            foreach (DirectoryInfo directory in directoryInfo.GetDirectories())
                directory.Delete(true);
        }

        public static string ValidatedFileName(string name, char replacement = '_')
        {
            string[] strArray = new string[22]
            {
                "CON",
                "PRN",
                "AUX",
                "NUL",
                "COM1",
                "COM2",
                "COM3",
                "COM4",
                "COM5",
                "COM6",
                "COM7",
                "COM8",
                "COM9",
                "LPT1",
                "LPT2",
                "LPT3",
                "LPT4",
                "LPT5",
                "LPT6",
                "LPT7",
                "LPT8",
                "LPT9"
            };
            if (name.IsNullOrEmpty())
                name = replacement.ToString();
            string str1 = name.ReplaceAny(Path.GetInvalidFileNameChars(), replacement);
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                foreach (string str2 in strArray)
                {
                    if (str1.Equals(str2, StringComparison.OrdinalIgnoreCase) || str1.StartsWith(str2 + ".", StringComparison.OrdinalIgnoreCase))
                        return str1.Insert(str2.Length, "_");
                }
            }
            return str1;
        }

        public static void CopyDirectory(
          string sourcePath,
          string destinationPath,
          bool copySubDirectories = true,
          bool overwrite = false)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(sourcePath);
            if (!directoryInfo.Exists)
                throw new DirectoryNotFoundException("Source directory does not exist or could not be found: " + sourcePath);
            if (!Directory.Exists(destinationPath))
                Directory.CreateDirectory(destinationPath);
            foreach (FileInfo file in directoryInfo.GetFiles())
            {
                string destFileName = Path.Combine(destinationPath, file.Name);
                file.CopyTo(destFileName, overwrite);
            }
            if (!copySubDirectories)
                return;
            foreach (DirectoryInfo directory in directoryInfo.GetDirectories())
            {
                string destinationPath1 = Path.Combine(destinationPath, directory.Name);
                CopyDirectory(directory.FullName, destinationPath1, copySubDirectories);
            }
        }

        public static long GetDirectorySizeInBytes(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException("Couldn't find directory " + directoryPath);
            return new DirectoryInfo(directoryPath).EnumerateFiles("*", SearchOption.AllDirectories).Sum(file => file.Length);
        }

        public static string SizeSuffix(long byteCount, int decimalsToRoundTo = 1)
        {
            string[] strArray = new string[9]
            {
                "B",
                "KB",
                "MB",
                "GB",
                "TB",
                "PB",
                "EB",
                "ZB",
                "YB"
            };
            if (byteCount == 0L)
                return "0" + strArray[0];
            long a = Math.Abs(byteCount);
            int int32 = Convert.ToInt32(Math.Floor(Math.Log(a, 1000.0)));
            double num = Math.Round(a / Math.Pow(1000.0, int32), decimalsToRoundTo);
            return (Math.Sign(byteCount) * num).ToString() + " " + strArray[int32];
        }

        public static string FilePathToURI(string filePath)
        {
            StringBuilder stringBuilder = new StringBuilder(filePath);
            for (int index = 0; index < stringBuilder.Length; ++index)
            {
                char ch = stringBuilder[index];
                if (!FileUtils.AsciiCharactersAllowedInURIWithoutEscaping.Contains(ch) && ch <= 'ÿ')
                {
                    if (ch == Path.DirectorySeparatorChar || ch == Path.AltDirectorySeparatorChar)
                    {
                        stringBuilder[index] = '/';
                    }
                    else
                    {
                        string str = ((int)ch).ToString("X2");
                        stringBuilder[index] = '%';
                        stringBuilder.Insert(index + 1, str);
                        index += str.Length - 1;
                    }
                }
            }
            if (stringBuilder.Length >= 2 && stringBuilder[0] == '/' && stringBuilder[1] == '/')
                stringBuilder.Insert(0, "file:");
            else
                stringBuilder.Insert(0, "file:///");
            return stringBuilder.ToString();
        }

        private static HashSet<char> GetAsciiCharactersAllowedInURI()
        {
            HashSet<char> charactersAllowedInUri = new HashSet<char>();
            for (int index = 97; index <= 122; ++index)
                charactersAllowedInUri.Add((char)index);
            for (int index = 65; index <= 90; ++index)
                charactersAllowedInUri.Add((char)index);
            for (int index = 48; index <= 57; ++index)
                charactersAllowedInUri.Add((char)index);
            charactersAllowedInUri.Add('+');
            charactersAllowedInUri.Add('/');
            charactersAllowedInUri.Add(':');
            charactersAllowedInUri.Add('.');
            charactersAllowedInUri.Add('-');
            charactersAllowedInUri.Add('_');
            charactersAllowedInUri.Add('~');
            return charactersAllowedInUri;
        }

        public static void CreateDirectoryIfNotExist(string path)
        {
            if (Directory.Exists(path))
                return;
            Directory.CreateDirectory(path);
        }

        public static void DeleteIfExists(string path, bool recursive = true)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else
            {
                if (!Directory.Exists(path))
                    return;
                Directory.Delete(path, recursive);
            }
        }
    }
}

