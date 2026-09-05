using System.Collections.Generic;

namespace DebugN
{
    public static class DebugMode
    {
        public static bool DebugModeActive =
#if UNITY_EDITOR
            true;
#else
        false;
#endif

        public static HashSet<string> DebugClasses = new HashSet<string>()
        {
            "Default"
        };

        public static bool IsDebugClassActive(string className)
        {
#if UNITY_EDITOR
            return DebugClasses.Contains(className);
#endif
        }

        public static void AddDebugClass(string className)
        {
#if UNITY_EDITOR
            DebugClasses.Add(className);
#endif
        }
    }
}
