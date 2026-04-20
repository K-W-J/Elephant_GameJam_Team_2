using Ami.BroAudio;
using UnityEngine;

namespace GH.Visuals.Effects
{
    public class UISoundEffect : UITransition
    {
        [SerializeField] private SoundID soundID;
        [SerializeField] private bool playOnInEffect = true;
        [SerializeField] private bool playOnOutEffect = true;

        public override void Initialize()
        {
        }

        public override void InEffect(bool immediate = false)
        {
            if (playOnInEffect && !immediate)
            {
                PlaySound();
            }
        }

        public override void OutEffect(bool immediate = false)
        {
            if (playOnOutEffect && !immediate)
            {
                PlaySound();
            }
        }

        private void PlaySound()
        {
            BroAudio.Play(soundID);
        }
    }
}