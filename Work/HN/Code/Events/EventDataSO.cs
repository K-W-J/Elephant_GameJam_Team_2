using System;
using Ami.BroAudio;
using UnityEngine;

namespace Work.HN.Code.Events
{
    [CreateAssetMenu(fileName = "EventData", menuName = "SO/Event/Data", order = 0)]
    public class EventDataSO : ScriptableObject
    {
        public string eventName;
        [TextArea] public string description;
        public float duration;
        public SoundID soundId;
    }
}