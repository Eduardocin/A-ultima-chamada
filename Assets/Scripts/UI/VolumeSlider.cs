using UltimaChamada.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI08-VOLUME: a slider bound to one player volume. The arrows move it in 10% steps; any change applies at once.
    public sealed class VolumeSlider : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private AudioPreferences.Channel channel;

        public Slider Slider => slider;
        public AudioPreferences.Channel Channel => channel;

        public void Configure(Slider slider, AudioPreferences.Channel channel)
        {
            this.slider = slider;
            this.channel = channel;
        }

        private void OnEnable()
        {
            if (slider == null) return;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            Sync();
            slider.onValueChanged.AddListener(OnChanged);
            AudioPreferences.Changed += Sync;
        }

        private void OnDisable()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(OnChanged);
            AudioPreferences.Changed -= Sync;
        }

        private void Sync() => slider.SetValueWithoutNotify(AudioPreferences.Get(channel));

        private void OnChanged(float value) => AudioPreferences.Set(channel, Mathf.Round(value * 10f) / 10f);
    }
}
