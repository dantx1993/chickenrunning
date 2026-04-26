using UnityEngine;
using UnityEditor;
using TheArchitect.Utils;

namespace TheArchitect.Editor
{
    public static class TheArchitectMenu
    {
        [MenuItem("TheArchitect/Save File/Delete Save")]
        public static void DeleteAllSave() => FileUtils.EmptyDirectory(Application.persistentDataPath);
    }
}

