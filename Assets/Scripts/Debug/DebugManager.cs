using UnityEngine;
using System.Collections.Generic;
using Singleton.SingletonN;

namespace DebugHelper.DebugListManagerN
{
    public class DebugListManager : Singleton<DebugListManager>
    {
        [SerializeField]
        private List<string> debugList = new();
        private HashSet<string> debugSet;
        private const string channelColor = "<color=cyan>";
        private const string endColor = "</color>";
        private const string componentColor = "<color=magenta>";
        public enum DebugCategory
        {
            Info,
            Warning,
            Error,
            Assert
        }

        protected override void Awake()
        {
            base.Awake();
            MakeSureDefaultExists();
            debugSet = new HashSet<string>(debugList);
        }

        void MakeSureDefaultExists()
        {
#if UNITY_EDITOR
            if (!debugList.Contains("Default"))
            {
                debugList.Add("Default");
            }
#endif
        }

        public void AddChannel(string channelName)
        {
#if UNITY_EDITOR
            if (!debugList.Contains(channelName))
            {
                debugList.Add(channelName);
                debugSet.Add(channelName);
            }
#endif
        }

        bool IsChannelInList(string channelName)
        {
            if (debugSet == null)
                return false;
            return debugSet.Contains(channelName);
        }

        string SetChannelNameToDefaultIfNull(string channelName)
        {
            if (string.IsNullOrEmpty(channelName))
            {
                Debug.LogWarning("Set channelName to default because it was null or empty. Please set a channelName for better debugging.");
                return "Default";
            }
            return channelName;
        }

        public void SendDebugMessage(DebugMessageStruct debugMessage, bool shownNonExistingChannels = false)
        {
#if UNITY_EDITOR

            debugMessage.channelName = SetChannelNameToDefaultIfNull(debugMessage.channelName);

            if (!IsChannelInList(debugMessage.channelName))
            {
                if(shownNonExistingChannels)
                    Debug.LogWarning($"Channel '{debugMessage.channelName}' does not exist in the debug list. Please add it using AddChannel method, or in the Inspector.");
                return;
            }

            string componentName = GetComponentName(debugMessage.sourceComponent);

            string formattedChannelMessage = $"Component: {componentColor}{componentName}{endColor}. {channelColor}[Channel: {debugMessage.channelName}]. {endColor}";

            switch (debugMessage.category)
            {
                case DebugCategory.Info:
                    Debug.Log($"{formattedChannelMessage}. <color=silver>Message: {debugMessage.message}</color>");
                    break;

                case DebugCategory.Warning:
                    Debug.LogWarning($"{formattedChannelMessage}. <color=yellow>Message: {debugMessage.message}</color>");
                    break;

                case DebugCategory.Error:
                    Debug.LogError($"{formattedChannelMessage}. <color=#FF6666>Message: {debugMessage.message}</color>");
                    break;

                case DebugCategory.Assert:
                    Debug.Assert(false, $"{formattedChannelMessage}. <color=red>Message: {debugMessage.message}</color>");
                    break;
            }
#endif
        }

        private void OnValidate()
        {
            if(!debugList.Contains("Default"))
            {
                debugList.Add("Default");
                Debug.Log("Cannot remove Default channel from DebugListManager. It has been re-added.");
            }
        }

        public static string GetComponentName(Component scriptName)
        {
#if UNITY_EDITOR
            string name = "";
            if (scriptName == null)
            {
                name = "NullComponentOrStruct";
                return name;
            }

            name = scriptName.GetType().Name;
            return name;
#endif
            return string.Empty;
        }
    }

    public struct DebugMessageStruct
    {
        public string message;
        public string channelName;
        public DebugListManager.DebugCategory category;
        public Component sourceComponent;
        public DebugMessageStruct(Component sourceComponent, string message, string channelName, DebugListManager.DebugCategory category)
        {
            this.sourceComponent = sourceComponent;
            this.message = message;
            this.channelName = channelName;
            this.category = category;
        }
    }
}
