using UnityEngine;
using UnityEngine.Serialization;

namespace Work.HN.Code.Events.ScriptableObjects
{
    [CreateAssetMenu(fileName = "CoolBreezeData", menuName = "SO/Event/CoolBreezeData", order = 0)]
    public class CoolBreezeDataSO : EventDataSO
    {
        public float speedIncrement;
    }
}