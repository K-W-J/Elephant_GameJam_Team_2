using System.Collections.Generic;
using UnityEngine;

namespace Work.HN.Code.Events
{
    [CreateAssetMenu(fileName = "EventList", menuName = "SO/Event/List", order = 1)]
    public class EventDataListSO : ScriptableObject
    {
        public List<EventDataSO> eventDataList;
    }
}