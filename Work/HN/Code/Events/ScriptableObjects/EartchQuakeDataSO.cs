using UnityEngine;

namespace Work.HN.Code.Events.ScriptableObjects
{
    [CreateAssetMenu(fileName = "EarthQuakeData", menuName = "SO/Event/EarthQuakeData", order = 0)]
    public class EartchQuakeDataSO : EventDataSO
    {
        public float speedDecrement;
    }
}