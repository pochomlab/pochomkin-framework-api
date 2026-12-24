namespace PochomLab.PochomkinFrameworkApi.Utils
{
    public static class DLog
    {
        public static void Print(string message)
        {
#if UNITY_5_3_OR_NEWER
            UnityEngine.Debug.Log(message);
#else
            System.Diagnostics.Debug.Print(message);
#endif
        }

        public static void Error(string message)
        {
#if UNITY_5_3_OR_NEWER
            UnityEngine.Debug.LogError(message);
#else
            System.Diagnostics.Debug.Print(message);
#endif
        }

        public static void Exception<T>(T ex) where T : System.Exception
        {
#if UNITY_5_3_OR_NEWER
            UnityEngine.Debug.LogException(ex);
#else
            System.Diagnostics.Debug.Print(ex.ToString());
#endif
        }
    }
}
