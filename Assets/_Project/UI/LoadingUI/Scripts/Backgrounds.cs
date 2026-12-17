namespace Airborne.UI.Loading
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Backgrounds", menuName = "Background Database")]
    public class Backgrounds : ScriptableObject
    {
        public Background[] backgrounds;
    }
}