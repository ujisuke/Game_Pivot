using System.Collections;
using System.Collections.Generic;
using Achievements;
using Common.View;
using Save.Controller;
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
        [SerializeField] private UIAnimation image;
        [SerializeField] private Image mask;
        private bool isUp = true;

        public void Initialize()
        {
            foreach(UIAnimation knob in knobList)
                knob.PlayAnimation("Rotate");
            mask.enabled = false;
            SetSlider("Master", master);
            SetSlider("SE", se);
            SetSlider("BGM", bgm);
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
            float linear = SaveSystem.Instance.GetFloat(name);
            slider.value = linear;
            SetVolume(name, slider);
        }

        public void SetMasterVolume() => SetVolume("Master", master);
        public void SetSEVolume() => SetVolume("SE", se);
        public void SetBGMVolume() => SetVolume("BGM", bgm);

        private void SetVolume(string name, Slider slider)
        {
            float linear = slider.value;
            SaveSystem.Instance.SetFloat(name, linear);
            float decibel = linear <= 0f ? -80f : 20f * (Mathf.Log10(linear) + 1);
            audioMixer.SetFloat(name, decibel);
        }

        public void PlayButtonSE()
        {
            SingletonAudio.Instance.PlaySE("Button");
        }

        public void PlayCloseSE()
        {
            SingletonAudio.Instance.PlaySE("Close");
        }

        public void UpdateImage()
        {
            StartCoroutine(ImageCoroutine());
        }

        private IEnumerator ImageCoroutine()
        {
            if(isUp)
                image.PlayAnimation("Down");
            else
                image.PlayAnimation("Up");
            mask.enabled = true;
            yield return new WaitForSeconds(0.6f);
            SteamAchievement.UnlockAchievement("Hand");
            if(isUp)
                image.PlayAnimation("DownIdle");
            else
                image.PlayAnimation("UpIdle");
            isUp = !isUp;
            mask.enabled = false;
        }

    }
}