using UnityEngine;
using Work.HN.Code.Events.ScriptableObjects;
using Work.HN.Code.Shaders;

namespace Work.HN.Code.Events.Impl
{
    public class DroughtDistortion : EventObject<DroughtDataSO>
    {
        [SerializeField] private DistortionController controller;
        [SerializeField] private float distortionDuration;

        protected override void HandleExecuteEvent(DroughtDataSO data)
        {
            controller.Distortion(data.duration, distortionDuration);
        }
    }
}