using System;

using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Origine
{
    public interface IAudioManager
    {
        bool Initialized { get; }
        UniTask InitializeAsync(string settingPath);

        void RegisterBGMSource(AudioSource source);
        void RegisterSESource(AudioSource source);

        TGroup GetGroup<TGroup>() where TGroup : AudioGroup;
        AudioGroup GetGroup(string groupType);
        AudioGroup GetGroup(Type groupType);
        void Stop();
        void FadeIn(float duration = 1f, Action callback = null);
        void FadeOut(float duration = 1f, Action callback = null);
        void Pause();
        void Resume();
    }
}
