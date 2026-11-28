using DebugHelper.DebugListManagerN;
using ProjectSystems.SaveSystems;
using System.Collections.Generic;
using UnityEngine;

namespace Achievement.PlayerAchievement
{
    public partial class Achievements : MonoBehaviour, IVersionedSaveData //My own Achievement system cause I don't have the ability (or money) to hook into Steams. Plus, this allows per file (if I want to)
                                                                                                            //As well as my own custom messages/toasts
    {
        private Dictionary<string, AchievementSetUp> playerAchievements = new();
        public Dictionary<string, AchievementSetUp> PlayerAchievements => playerAchievements; //For UI

        public const int CurrentSaveVersion = 1;
        private const string SaveFileName = "achievement.json";
        [Header("Save Meta")]
        public int saveVersion = CurrentSaveVersion;
        public int SaveVersion { get => saveVersion; set => saveVersion = value; }


        public void AddAchievements(string name, string description, bool isUnlocked = false)
        {
            if (playerAchievements.ContainsKey(name))
                return;

            playerAchievements.Add(name, new AchievementSetUp(name, description, isUnlocked));
        }

        public void RemoveAchievement(string name)
        {
            if (playerAchievements.ContainsKey(name))
                playerAchievements.Remove(name);
        }

        public bool IsUnlocked(string name)
        {
            if (!playerAchievements.ContainsKey(name))
                return false;

            return playerAchievements[name].IsUnlocked;
        }

        public void UnlockAchievement(string name)
        {
            if (IsUnlocked(name))
                return;

            playerAchievements[name].IsUnlocked = true;
            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Unlocked Achievement: {name}!",
                category = DebugListManager.DebugCategory.Info,
                channelName = "Default",
                sourceComponent = this,
                gameObject = null
            });
        }
    }

    public partial class AchievementSetUp
    {
        public string Name;
        public string Description;
        public bool IsUnlocked;

        public AchievementSetUp(string name, string description, bool isUnlocked)
        {
            Name = name;
            Description = description;
            IsUnlocked = isUnlocked;
        }
    }
}