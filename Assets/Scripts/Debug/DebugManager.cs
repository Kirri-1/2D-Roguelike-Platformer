using UnityEngine;
using System.Collections.Generic;
using Singleton.SingletonN;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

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

        [SerializeField]
        TextMeshProUGUI textMeshPro;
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
            StartCoroutine(FPSDebug());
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
                if (shownNonExistingChannels)
                    Debug.LogWarning($"Channel '{debugMessage.channelName}' does not exist in the debug list. Please add it using AddChannel method, or in the Inspector.");
                return;
            }

            string componentName = GetComponentName(debugMessage.sourceComponent);

            string formattedChannelMessage = $"Component: {componentColor}{componentName}{endColor}. {channelColor}[Channel: {debugMessage.channelName}]. {endColor}";

            bool gameObjectNull = IsGameObjectNull(debugMessage);

            switch (debugMessage.category)
            {
                case DebugCategory.Info:
                    if (gameObjectNull)
                        Debug.Log($"{formattedChannelMessage}. <color=silver>Message: {debugMessage.message}</color>");
                    else
                        Debug.Log($"{formattedChannelMessage}. <color=silver>Message: {debugMessage.message}</color>", debugMessage.gameObject);
                    break;

                case DebugCategory.Warning:
                    if (gameObjectNull)
                        Debug.LogWarning($"{formattedChannelMessage}. <color=yellow>Message: {debugMessage.message}</color>");
                    else
                        Debug.LogWarning($"{formattedChannelMessage}. <color=yellow>Message: {debugMessage.message}</color>", debugMessage.gameObject);
                    break;

                case DebugCategory.Error:
                    if (gameObjectNull)
                        Debug.LogError($"{formattedChannelMessage}. <color=#FF6666>Message: {debugMessage.message}</color>");
                    else
                        Debug.LogError($"{formattedChannelMessage}. <color=#FF6666>Message: {debugMessage.message}</color>", debugMessage.gameObject);
                    break;

                case DebugCategory.Assert:
                    if (gameObjectNull)
                        Debug.Assert(false, $"{formattedChannelMessage}. <color=red>Message: {debugMessage.message}</color>");
                    else
                        Debug.Assert(false, $"{formattedChannelMessage}. <color=red>Message: {debugMessage.message}</color>", debugMessage.gameObject);
                    break;
            }
#endif
        }

#if UNITY_EDITOR
        private bool IsGameObjectNull(DebugMessageStruct debugMessage)
        {
            return debugMessage.gameObject == null;
        }
#endif

        private void OnValidate()
        {
            if (!debugList.Contains("Default"))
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
            //return string.Empty;
        }

        private float deltaTime = 0.0f;
        IEnumerator FPSDebug() //I wanted to see the fps, but the spawn in console was too much, so I made this. it now updates every second, enough time to let me see the fps before it quickly switches
        {
            while (true)
            {
                if (textMeshPro == null)
                    yield break;

                yield return new WaitForSeconds(1f);
                deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

                float fps = 1.0f / deltaTime;
                textMeshPro.text = $"FPS:{Mathf.Ceil(fps)}";
            }
        }
    }

    public struct DebugMessageStruct
    {
        public string message;
        public string channelName;
        public DebugListManager.DebugCategory category;
        public Component sourceComponent;
        public GameObject gameObject;
        public DebugMessageStruct(Component sourceComponent, string message, string channelName, DebugListManager.DebugCategory category, GameObject gameObject)
        {
            this.sourceComponent = sourceComponent;
            this.message = message;
            this.channelName = channelName;
            this.category = category;
            this.gameObject = gameObject;
        }
    }
}
