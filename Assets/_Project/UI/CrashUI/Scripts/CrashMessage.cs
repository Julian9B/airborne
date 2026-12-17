namespace Airborne.UI.Crash
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "NewCrashMessage", menuName = "Crash Message")]
    public class CrashMessage : ScriptableObject
    {
        public string content;
    }
}