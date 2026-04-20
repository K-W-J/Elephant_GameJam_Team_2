using Ami.BroAudio;
using UnityEngine;
using Work.JW.Code.Feedbacks;

namespace Work.HN.Code.Feedbacks
{
    public class SoundFeedback : Feedback
    {
        [SerializeField] private SoundID soundId;
        
        public override void CreateFeedback()
        {
            BroAudio.Play(soundId);
        }

        public override void StopFeedback()
        {
            
        }
    }
}