namespace Airborne.Features.Origins
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Origins", menuName = "Origin Database")]
    public class Origins : ScriptableObject
    {
        public Origin[] origins;
    }
}