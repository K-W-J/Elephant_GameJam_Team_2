using UnityEngine;

namespace Work.HN.Code.Events.ScriptableObjects
{
    [CreateAssetMenu(fileName = "DroughtData", menuName = "SO/Event/DroughtData", order = 0)]
    public class DroughtDataSO : EventDataSO
    {
        public float percent;
    }
}