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
        private List<string> seList = new(){
            "Button", "Coin", "Block", "Switch", "Invincible", "Prohibit", "Teleporter", 
            "Idle", "Rotate", "Destroyed", "Retry"};
        private List<string> bgmList = new(){
            "Title", "Map", "0", "1", "2", "3", "4", "Ending"};
        
        private void Start()
        {
            Instance = this;
        }

        public void PlaySE(string name)
        {
            return;
            seSource.PlayOneShot(seClipList[seList.IndexOf(name)]);
        }

        public void PlayBGM(string name)
        {
            return;
            AudioClip newClip = bgmClipList[seList.IndexOf(name)];
            if(bgmSource.clip == newClip)
                return;
            bgmSource.clip = newClip;
            bgmSource.Play();
        }
    }
}