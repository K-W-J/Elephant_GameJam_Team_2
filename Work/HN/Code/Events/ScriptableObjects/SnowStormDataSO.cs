using UnityEngine;

namespace Work.HN.Code.Events.ScriptableObjects
{
    [CreateAssetMenu(fileName = "SnowStormData", menuName = "SO/Event/SnowStormData", order = 0)]
    public class SnowStormDataSO : EventDataSO
    {
        public float groundDeletePercent;
    }
}