using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.AddressableAssets;
using Cysharp.Threading.Tasks;

namespace Origine
{
    public class AudioManager : GameModule, IAudioManager
    {
        readonly Dictionary<Type, AudioGroup> groups = new Dictionary<Type, AudioGroup>();
        readonly GameObject root = new GameObject(nameof(AudioManager));

        public bool Initialized { get; private set; }

        public AudioManager()
        {
            GameObject.DontDestroyOnLoad(root);
        }

        public async UniTask InitializeAsync(string settingPath)
        {
            var types = AssemblyCollection.GetTypes(t => t.IsSubclassOf(typeof(AudioGroup)));
            foreach (var type in types)
            {
                var child = new GameObject(type.Name, type);
                child.transform.SetParent(root.transform);
                var handle = await Addressables.LoadAssetAsync<AudioManagerSetting>($"{settingPath}/{type.Name}.asset").Task;
                var group = child.GetComponent<AudioGroup>();
                await group.InitializeAsync(handle);
                groups.Add(type, child.GetComponent<AudioGroup>());
            }
            Initialized = true;
        }

        public void RegisterBGMSource(AudioSource source) => GetGroup<BGMGroup>().RegisterSource(source);

        public void RegisterSESource(AudioSource source) => GetGroup<SEGroup>().RegisterSource(source);

        public void FadeIn(float duration = 1, Action callback = null)
        {
            foreach (var g in groups) g.Value.FadeIn(1, callback);
        }

        public void FadeOut(float duration = 1, Action callback = null)
        {
            foreach (var g in groups) g.Value.FadeOut(duration, callback);
        }

        public AudioGroup GetGroup(string groupType)
        {
            var group = groups.Keys.FirstOrDefault(t => t.Name.Equals(groupType, StringComparison.OrdinalIgnoreCase));
            if (group == null) return default;
            return GetGroup(group);
        }

        public TGroup GetGroup<TGroup>() where TGroup : AudioGroup
        {
            return GetGroup(typeof(TGroup)) as TGroup;
        }

        public AudioGroup GetGroup(Type groupType)
        {
            if (!groups.ContainsKey(groupType)) return default;
            return groups[groupType];
        }

        public void Pause()
        {
            foreach (var g in groups) g.Value.Pause();
        }

        public void Resume()
        {
            foreach (var g in groups) g.Value.Resume();
        }

        public void Stop()
        {
            foreach (var g in groups) g.Value.Stop();
        }

        public void PlayBGM(string audioClip, float volume = 1, bool loop = true)
        {
            GetGroup<BGMGroup>().Play(audioClip, volume, isLoop: loop);
        }

        public void PlaySound(string audioClip, float volume = 1, bool loop = false)
        {
            GetGroup<SEGroup>().Play(audioClip, volume, isLoop: loop);
        }
    }
}
