namespace Airborne
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Backgrounds", menuName = "Background Database")]
    public class Backgrounds : ScriptableObject
    {
        public Background[] backgrounds;
    }
}