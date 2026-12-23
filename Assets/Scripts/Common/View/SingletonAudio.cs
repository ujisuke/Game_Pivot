using System.Collections.Generic;
using UnityEngine;

namespace Common.View
{
    public class SingletonAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource seSource;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private List<AudioClip> seClipList;
        [SerializeField] private List<AudioClip> bgmClipList;
        public static SingletonAudio Instance { get; private set; }
        
        private void Start()
        {
            Instance = this;
        }

        public void PlaySE(string name)
        {
            if(name == "Test")
                seSource.PlayOneShot(seClipList[0]);
        }

        public void PlayBGM(string name)
        {
            if(name == "Test")
                bgmSource.clip = bgmClipList[0];
            
            bgmSource.Play();
        }
    }
}