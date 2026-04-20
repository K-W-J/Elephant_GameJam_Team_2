using UnityEngine;

namespace Work.HN.Code.Events.ScriptableObjects
{
    [CreateAssetMenu(fileName = "RainData", menuName = "SO/Event/RainData", order = 0)]
    public class RainDataSO : EventDataSO
    {
        public float groundBuffMultiplier = 1f;
    }
}