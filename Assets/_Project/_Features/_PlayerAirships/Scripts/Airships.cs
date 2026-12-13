namespace Airborne
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Airships", menuName = "Airship Database")]
    public class Airships : ScriptableObject
    {
        public Airship[] airships;
    }
}