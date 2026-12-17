namespace Airborne.UI.Loading
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "Tips", menuName = "Tip Database")]
    public class Tips : ScriptableObject
    {
        public Tip[] tips;
    }
}