using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Common.View
{
    public class SingletonAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource seSource;
        [SerializeField] private AudioSource coinSESource;
        [SerializeField] private AudioSource blockSESource;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private List<AudioClip> seClipList;
        [SerializeField] private List<AudioClip> bgmClipList;
        public static SingletonAudio Instance { get; private set; }
        private readonly List<string> seList = new(){
            "Button", "Close", "Coin", "Block", "Switch", "Invincible", "Prohibit", "Teleporter", 
            "Idle", "Rotate", "Destroyed", "Retry", "Clear"};
        private readonly List<string> bgmList = new(){
            "Title", "Map", "0", "1", "2", "3", "4", "Ending", "X"};
        private readonly List<(int start, int end)> sampleList = new(){
            (187425, 3754012), (187425, 3754012), (458552, 4864230), (1208340, 12528722), (1894095, 5640390), (749744, 2337124), (88156, 4623620), (187425, 3754012), (950355, 4500934)};
        private float blockTime = 0f;
        private float originalBlockVolume = 0.01f;
        private int currentBGMIndex = 0;

        private void Start()
        {
            Instance = this;
            originalBlockVolume = blockSESource.volume;
        }

        public void PlaySE(string name)
        {
            seSource.PlayOneShot(seClipList[seList.IndexOf(name)]);
        }

        public void PlayBGM(string name)
        {
            AudioClip newClip = bgmClipList[bgmList.IndexOf(name)];
            if(bgmSource.clip == newClip)
                return;
            bgmSource.clip = newClip;
            bgmSource.Play();
            currentBGMIndex = bgmList.IndexOf(name);
        }

        public void PlayCoinSE()
        {
            coinSESource.pitch += 0.1f;
            coinSESource.PlayOneShot(seClipList[seList.IndexOf("Coin")]);
        }

        public void PlayBlockSE()
        {
            blockSESource.volume *= 0.9f;
            blockTime = 1f;
            blockSESource.PlayOneShot(seClipList[seList.IndexOf("Block")]);
        }

        public void Initialze()
        {
            coinSESource.pitch = 1f;
            blockTime = 0f;
            blockSESource.volume = originalBlockVolume;
        }

        private void Update()
        {
            blockTime = math.max(blockTime - Time.deltaTime, 0f);
            if(blockTime < 0.01f)
                blockSESource.volume = originalBlockVolume;

            if (!bgmSource.isPlaying) 
                return;

            if (bgmSource.timeSamples >= sampleList[currentBGMIndex].end)
                bgmSource.timeSamples -= sampleList[currentBGMIndex].end - sampleList[currentBGMIndex].start;
        }
    }
}