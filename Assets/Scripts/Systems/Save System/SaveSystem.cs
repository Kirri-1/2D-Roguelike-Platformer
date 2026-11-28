using System;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using DebugHelper.DebugListManagerN;

namespace ProjectSystems.SaveSystems
{
    public interface IVersionedSaveData
    {
        int SaveVersion { get; set; }
    }

    public static class SaveSystem
    {
        public static bool Save<T>(string fileName, T data)
        {
            //Debug.Log("Validating file name in Save System");
            ValidateFileName(fileName);
            //Debug.Log("File name validated");

            try
            {
                //Debug.Log("Getting path name");
                string path = GetFilePath(fileName);
               // Debug.Log("Got path name");
               // Debug.Log("Attempting Serializing Object");
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                //Debug.Log("Serializing Object success");
                //Debug.Log("Attempting to write to file");
                File.WriteAllText(path, json);
               // Debug.Log("File write success");
                //Debug.Log("Save successful, returning true");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"Failed to save '{fileName}': {ex.Message}");
                return false;
            }
        }

        public static bool TryLoad<T>(string fileName, out T data)
        {
            ValidateFileName(fileName);

            data = default;
            string path = GetFilePath(fileName);

            if (!File.Exists(path))
                return false;

            try
            {
                string json = File.ReadAllText(path);
                data = JsonConvert.DeserializeObject<T>(json);
                return data != null;
            }
            catch (Exception ex)
            {
                LogError($"Failed to load '{fileName}': {ex.Message}");
                return false;
            }
        }

        public static void PopulateFrom<T>(string fileName, T target)
        {
            ValidateFileName(fileName);

            string path = GetFilePath(fileName);

            if (!File.Exists(path))
                return;

            try
            {
                string json = File.ReadAllText(path);
                JsonConvert.PopulateObject(json, target);
            }
            catch (Exception ex)
            {
                LogError($"Failed to populate '{fileName}': {ex.Message}");
            }
        }

        /// <summary>
        /// Populates target from disk, then checks SaveVersion against currentVersion.
        /// If the file didn't exist, applies defaults and saves fresh at currentVersion.
        /// If the loaded version is older, invokes migrate before re-saving at currentVersion.
        /// Returns true if a fresh default (new save) was created, false if an existing save was loaded.
        /// </summary>
        public static bool LoadOrInitVersioned<T>(
            string fileName,
            T target,
            int currentVersion,
            Action applyDefaults,
            Action<int> migrate = null) where T : IVersionedSaveData
        {
            ValidateFileName(fileName);

            string path = GetFilePath(fileName);
            bool hasData = File.Exists(path);

            if (hasData)
            {
                try
                {
                    string json = File.ReadAllText(path);
                    JsonConvert.PopulateObject(json, target);
                }
                catch (Exception ex)
                {
                    LogError($"Failed to populate '{fileName}': {ex.Message}");
                    hasData = false;
                }
            }

            if (!hasData)
            {
                applyDefaults?.Invoke();
                target.SaveVersion = currentVersion;
                Save(fileName, target);
                return true;
            }

            if (target.SaveVersion < currentVersion)
            {
                migrate?.Invoke(target.SaveVersion);
                target.SaveVersion = currentVersion;
                Save(fileName, target);
                LogInfo($"'{fileName}' migrated to save version {currentVersion}.");
            }

            return false;
        }

        public static bool Exists(string fileName)
        {
            ValidateFileName(fileName);
            return File.Exists(GetFilePath(fileName));
        }

        public static bool Delete(string fileName)
        {
            ValidateFileName(fileName);

            string path = GetFilePath(fileName);
            if (!File.Exists(path))
                return false;
            File.Delete(path);
            return true;
        }

        private static void ValidateFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                LogAssert("File name was null or whitespace! Please provide a file name.");
                throw new ArgumentException("File name cannot be null or whitespace.", nameof(fileName));
            }
        }

        private static string GetFilePath(string fileName) => Path.Combine(Application.persistentDataPath, fileName);

        private static void LogError(string message) => DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
        {
            message = message,
            category = DebugListManager.DebugCategory.Error,
            channelName = "Save System",
            sourceComponent = null
        });

        private static void LogInfo(string message) => DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
        {
            message = message,
            category = DebugListManager.DebugCategory.Info,
            channelName = "Save System",
            sourceComponent = null
        });

        private static void LogAssert(string message) => DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
        {
            message = message,
            category = DebugListManager.DebugCategory.Assert,
            channelName = "Save System",
            sourceComponent = null
        });
    }
}