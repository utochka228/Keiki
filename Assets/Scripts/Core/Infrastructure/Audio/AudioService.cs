using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Keiki.Core.Infrastructure.Addressable.Interfaces;
using Keiki.Core.Infrastructure.Audio.Interfaces;
using Keiki.Data.Configs.Level;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Keiki.Core.Infrastructure.Audio
{
    public class AudioService : IAudioService
    {
        private readonly IAddressableService _addressableService;
        private AudioSource _audioSource;

        public AudioService(IAddressableService addressableService)
        {
            _addressableService = addressableService;
            
            var audioGo = new GameObject(AudioConstants.AudioServiceName);
            Object.DontDestroyOnLoad(audioGo);
            _audioSource = audioGo.AddComponent<AudioSource>();
        }

        public async UniTask PlayWelcomeSound(LevelCategory category)
        {
            var sfxAddress = category switch
            {
                LevelCategory.Letters => AudioConstants.FollowLetter,
                LevelCategory.Numbers => AudioConstants.FollowNumber,
                LevelCategory.Shapes => AudioConstants.FollowNumber,
                _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
            };
            
            await PlaySound(sfxAddress);
        }

        public async UniTask PlaySound(string soundName)
        {
            var clip = await _addressableService.Load<AudioClip>(soundName);
            if (clip != null)
            {
                _audioSource.PlayOneShot(clip);
                await UniTask.WaitForSeconds(clip.length);
            }
        }

        public async UniTask PlayRandomSound(string label)
        {
            var clips = await _addressableService.LoadAll<AudioClip>(label);
            if (clips != null && clips.Any())
            {
                var randomIndex = Random.Range(0, clips.Count);
                var clip = clips[randomIndex];
                _audioSource.PlayOneShot(clip);
                await UniTask.WaitForSeconds(clip.length);
            }
        }
    }
}
