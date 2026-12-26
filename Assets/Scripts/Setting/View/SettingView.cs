using System.Collections.Generic;
using Common.View;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Setting.View
{
    public class SettingView : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private Slider master;
        [SerializeField] private Slider se;
        [SerializeField] private Slider bgm;
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private List<UIAnimation> knobList = new();

        public void Initialize()
        {
            foreach(UIAnimation knob in knobList)
                knob.PlayAnimation("Rotate");
        }

        public void Open()
        {
            canvas.enabled = true;
            SetSlider("Master", master);
            SetSlider("SE", se);
            SetSlider("BGM", bgm);
        }

        public void Close()
        {
            canvas.enabled = false;
        }

        private void SetSlider(string name, Slider slider)
        {
            float linear = PlayerPrefs.GetFloat(name, 0.3f);
            slider.value = linear;
            SetVolume(name, slider);
        }

        public void SetMasterVolume() => SetVolume("Master", master);
        public void SetSEVolume() => SetVolume("SE", se);
        public void SetBGMVolume() => SetVolume("BGM", bgm);

        private void SetVolume(string name, Slider slider)
        {
            float linear = slider.value;
            PlayerPrefs.SetFloat(name, linear);
            float decibel = linear <= 0f ? -80f : 20f * (Mathf.Log10(linear) + 1);
            audioMixer.SetFloat(name, decibel);
        }

        public void PlaySE()
        {
            SingletonAudio.Instance.PlaySE("Button");
        }

    }
}