using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft;
using DebugHelper.DebugListManagerN;

namespace ProjectSystems.SaveSystems
{
    public static class SaveSystem
    {
        public static void Save(string filePath, object objectToSave)
        {
            string customFilePath = CustomFilePath(filePath);

        }

        private static string CustomFilePath(string filePath)
        {
            if (filePath == null)
            {
                DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
                {
                    message = "File path was null! Please add a file path",
                    category = DebugListManager.DebugCategory.Assert,
                    channelName = "Save System",
                    sourceComponent = null
                });
            }
            return Application.persistentDataPath + filePath;
        }
    }
}
