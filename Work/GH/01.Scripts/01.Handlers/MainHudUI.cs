using Ami.BroAudio;
using GH.Visuals.Effects;
using UnityEngine;

namespace GH.Handlers
{
    public class MainHudUI : UIState
    {
        [SerializeField] private UITransitionPlayer showTransition;

        public override void Show()
        {
            base.Show();
            if (graphicRaycaster)
                graphicRaycaster.enabled = true;

            showTransition?.PlayInEffects();
        }

        public override void Hide()
        {
            if (graphicRaycaster)
                graphicRaycaster.enabled = false;
        }

        #region Settings

        public void OnExitButtonClicked() => Application.Quit();

        public void OnMasterVolumeChange(float value) => BroAudio.SetVolume(BroAudioType.All, value);
        public void OnMusicVolumeChange(float value) => BroAudio.SetVolume(BroAudioType.Music, value);
        public void OnSFXVolumeChange(float value)
        {
            BroAudio.SetVolume(BroAudioType.SFX, value);
            BroAudio.SetVolume(BroAudioType.UI, value);
        }

        #endregion
    }
}