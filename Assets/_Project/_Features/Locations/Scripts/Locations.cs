namespace Airborne.Features.Locations
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Locations", menuName = "Location Database")]
    public class Locations : ScriptableObject
    {
        public Location[] locations;
    }
}