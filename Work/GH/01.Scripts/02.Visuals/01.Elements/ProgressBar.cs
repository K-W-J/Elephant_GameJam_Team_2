using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GH.Visuals.Elements
{
    public class ProgressBar : MonoBehaviour
    {
        [SerializeField] private Slider expSlider;
        [SerializeField] private TextMeshProUGUI expText;

        public void UpdateView(float value, float maxValue)
        {
            if (maxValue <= 0)
            {
                expSlider.value = 0;
                expText.text = "0 / 0";
                return;
            }

            expSlider.value = value / maxValue;
            if (expText)
                expText.text = $"{Mathf.CeilToInt(value)} / {Mathf.CeilToInt(maxValue)}";
        }
    }
}