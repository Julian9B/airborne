namespace Airborne.Features.Origins
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "NewOrigin", menuName = "Origin")]
    public class Origin : ScriptableObject
    {
        public string originName;
        public Sprite flag;
        public Sprite bgLogo;
    }
}