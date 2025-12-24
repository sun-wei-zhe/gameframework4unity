// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 音频模块
// @Date: 2022-11-29
// ==================================================

using System.Collections;
using System.Collections.Generic;
using GameFramework.GameCore;
using GameFramework.Save;
using GameFramework.Utils;
using UnityEngine;

namespace GameFramework.Audio
{
    /// <summary>
    /// 音频模块
    /// </summary>
    public class AudioModule : GameModule
    {
        public enum AudioChannel
        {
            BGM = 0,
            SoundEffect = 1,
            Ambient = 2,
            Story = 3
        }

        #region Public Attributes

        /// <summary>
        /// 是否开启背景音乐
        /// </summary>
        private bool _enableBgMusic { get; set; }

        /// <summary>
        /// 是否开启音效
        /// </summary>
        private bool _enableSound { get; set; }

        #endregion

        #region Private Attributes

        private AudioSource _bgMusic;
        private AudioSource _bgMusic2;
        private AudioSource _currentBgMusicSource;
        private AudioSource _sound; // 保留用于兼容旧的音量设置
        
        private float[] _defaultAudioVolumes;
        private float _musicVolume;
        private float _soundVolume;
        private bool _isMusicPaused;

        private Transform _soundPoolParent;
        private readonly Queue<AudioSource> _soundPool = new Queue<AudioSource>();
        private readonly List<AudioSource> _activeSoundSources = new List<AudioSource>();
        private MonoBehaviour _coroutineRunner;
        private const int POOL_PREP_COUNT = 5;
        private const float CROSS_FADE_TIME = 3.0f; // 淡入淡出时间

        private Coroutine _audioSequenceCoroutine;

        #endregion

        #region Public Methods

        public void Init(AudioModuleSource audioModuleSourceValue)
        {
            _bgMusic = audioModuleSourceValue.BgMusicSource;
            _bgMusic.gameObject.AddComponent<AudioSourceInfo>().Channel = AudioChannel.BGM;
            _bgMusic2 = audioModuleSourceValue.BgMusicSource2;
            _bgMusic2.gameObject.AddComponent<AudioSourceInfo>().Channel = AudioChannel.BGM;
            _currentBgMusicSource = _bgMusic;
            _sound = audioModuleSourceValue.SoundSource;
            _soundPoolParent = audioModuleSourceValue.transform;
            _coroutineRunner = audioModuleSourceValue;
            _enableBgMusic = true;
            _enableSound = true;

            int[] defaultVolumes = Game.Config.GetGlobal<int[]>("DefaultAudioVolume");
            if (defaultVolumes != null && defaultVolumes.Length > 0)
            {
                _defaultAudioVolumes = new float[defaultVolumes.Length];
                for (int i = 0; i < defaultVolumes.Length; i++)
                {
                    _defaultAudioVolumes[i] = defaultVolumes[i] / 100f; // 直接存为0-1的系数
                }
            }

            _musicVolume = Game.Save.GetFloat(SaveKey.MusicVolume, 0.3f);
            _soundVolume = Game.Save.GetFloat(SaveKey.SoundVolume, 0.6f);
            
            ChangeMusicVolume(_musicVolume);
            ChangeSoundVolume(_soundVolume);

            if (Game.Save.HasKey(SaveKey.EnableBgMusic, false))
            {
                _enableBgMusic = Game.Save.GetBool(SaveKey.EnableBgMusic, true, false);
            }

            if (Game.Save.HasKey(SaveKey.EnableSound, false))
            {
                _enableSound = Game.Save.GetBool(SaveKey.EnableSound, true, false);
            }
        }

        /// <summary>
        /// 设置背景音乐开关状态
        /// </summary>
        public void SetBgMusicEnableState(bool enableValue)
        {
            _enableBgMusic = enableValue;
            if (enableValue)
            {
                ResumeBgMusic();
            }
            else
            {
                StopMusic();
            }
        }

        /// <summary>
        /// 设置音效开关状态
        /// </summary>
        public void SetSoundEnableState(bool enableValue)
        {
            _enableSound = enableValue;
        }

        /// <summary>
        /// 当背景音乐已被Stop后允许恢复播放当前保存的音轨。
        /// </summary>
        public void ResumeBgMusic()
        {
            if (!_enableBgMusic)
            {
                return;
            }

            if (_isMusicPaused)
            {
                if (_bgMusic != null)
                {
                    _bgMusic.UnPause();
                }

                if (_bgMusic2 != null)
                {
                    _bgMusic2.UnPause();
                }

                _isMusicPaused = false;
                return;
            }

            AudioSource target = _currentBgMusicSource;
            if (target == null || target.clip == null)
            {
                if (_bgMusic != null && _bgMusic.clip != null)
                {
                    target = _bgMusic;
                }
                else if (_bgMusic2 != null && _bgMusic2.clip != null)
                {
                    target = _bgMusic2;
                }
            }

            if (target != null && target.clip != null)
            {
                ChangeMusicVolume(_musicVolume);
                if (!target.isPlaying)
                {
                    target.Play();
                }
                _currentBgMusicSource = target;
                return;
            }

            PlayDefaultMusic();
        }

        /// <summary>
        /// 播放音乐
        /// </summary>
        /// <param name="musicClip">Resources路径下音乐文件</param>
        /// <param name="loop">是否循环</param>
        public void PlayMusic(AudioClip musicClip, bool loop)
        {
            PlayMusicFunc(musicClip, loop);
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        /// <param name="soundPath">Resources路径下音效文件</param>
        public void PlaySound(string soundPath)
        {
            PlaySoundFunc(soundPath);
        }

        public void PlaySound(AudioClip clip)
        {
            PlaySoundFunc(clip, AudioChannel.SoundEffect);
        }

        /// <summary>
        /// 停止音乐
        /// </summary>
        public void StopMusic()
        {
            _isMusicPaused = false;
            _bgMusic.Stop();
            _bgMusic2.Stop();
            _bgMusic.volume = 0.0f;
            _bgMusic2.volume = 0.0f;
        }

        /// <summary>
        /// 暂停音乐
        /// </summary>
        public bool PauseMusic()
        {
            if (!_enableBgMusic)
            {
                return false;
            }

            bool paused = false;
            if (_bgMusic != null && _bgMusic.isPlaying)
            {
                _bgMusic.Pause();
                paused = true;
            }

            if (_bgMusic2 != null && _bgMusic2.isPlaying)
            {
                _bgMusic2.Pause();
                paused = true;
            }

            _isMusicPaused = paused;
            return paused;
        }

        /// <summary>
        /// 更改背景音乐的声音大小
        /// </summary>
        /// <param name="volume">用户设置的基础音量 (0-1)</param>
        public void ChangeMusicVolume(float volume)
        {
            _musicVolume = volume;
            // 直接更新两个BGM源的音量。如果序列播放正在进行，协程会根据这个新值动态调整，确保响应。
            _bgMusic.volume = GetFinalVolume(AudioChannel.BGM, _musicVolume);
            _bgMusic2.volume = GetFinalVolume(AudioChannel.BGM, _musicVolume);
            Game.Save.SetFloat(SaveKey.MusicVolume, _musicVolume);
        }

        /// <summary>
        /// 更改音效声音
        /// </summary>
        /// <param name="volume">用户设置的基础音量 (0-1)</param>
        public void ChangeSoundVolume(float volume)
        {
            _soundVolume = volume;
            if (_sound != null) _sound.volume = GetFinalVolume(AudioChannel.SoundEffect, _soundVolume); // 兼容旧逻辑, 增加安全检查

            // 遍历所有激活的音效源，并更新它们的音量
            foreach (var source in _activeSoundSources)
            {
                if (source != null && source.gameObject.activeSelf)
                {
                    var info = source.GetComponent<AudioSourceInfo>();
                    if (info != null)
                    {
                        source.volume = GetFinalVolume(info.Channel, _soundVolume);
                    }
                }
            }
            Game.Save.SetFloat(SaveKey.SoundVolume, _soundVolume);
        }

        /// <summary>
        /// 根据ID播放音频
        /// </summary>
        /// <param name="id">AudioTable中的ID</param>
        public void PlayAudio(int id)
        {
            AudioConfig config = Game.Config.Get<AudioConfig>(id);
            if (config == null)
            {
                Log.Debug($"[AudioModule] Can not find AudioConfig with ID: {id}");
                return;
            }

            string resourcePath;
            AudioClip clip;
            switch (config.AudioChannel)
            {
                case 1: // BGM
                    if (!_enableBgMusic) return;
                    resourcePath = $"Audio/BGM/{config.AudioPath}/{config.AudioName}";
                    clip = Game.Asset.Load<AudioClip>(resourcePath);
                    PlayMusic(clip, config.Loop == 1);
                    break;
                case 2: // 音效
                case 3: // 环境音
                case 4: // 故事音频
                    if (!_enableSound) return;
                    string folder = "";
                    AudioChannel channelType = AudioChannel.SoundEffect;
                    switch (config.AudioChannel)
                    {
                        case 2: folder = "SoundEffect"; channelType = AudioChannel.SoundEffect; break;
                        case 3: folder = "Ambient"; channelType = AudioChannel.Ambient; break;
                        case 4: folder = "Story"; channelType = AudioChannel.Story; break;
                    }
                    resourcePath = $"Audio/{folder}/{config.AudioPath}/{config.AudioName}";
                    clip = Game.Asset.Load<AudioClip>(resourcePath);
                    if (clip != null)
                    {
                        PlaySoundFunc(clip, channelType);
                    }
                    else
                    {
                        Log.Debug($"[AudioModule] Load audio failed, path: {resourcePath}");
                    }
                    break;
                default:
                    Log.Debug($"[AudioModule] Unknown AudioType: {config.AudioChannel} for ID: {id}");
                    break;
            }
        }

        /// <summary>
        /// 按顺序播放音频列表
        /// </summary>
        /// <param name="audioIds">AudioTable中的ID列表</param>
        /// <param name="loop">是否循环播放</param>
        public void PlayAudioSequence(List<int> audioIds, bool loop = true, bool random = false)
        {
            if (audioIds == null || audioIds.Count == 0)
            {
                Log.Debug("[AudioModule] audioIds is null or empty.");
                return;
            }

            StopAudioSequence();
            _audioSequenceCoroutine = _coroutineRunner.StartCoroutine(PlaySequenceCoroutine(audioIds, loop, random));
        }

        /// <summary>
        /// 从列表中随机播放一个音频
        /// </summary>
        /// <param name="audioIds">AudioTable中的ID列表</param>
        public void PlayRandomAudioFromList(List<int> audioIds)
        {
            if (audioIds == null || audioIds.Count == 0)
            {
                Log.Debug("[AudioModule] audioIds is null or empty for PlayRandomAudioFromList.");
                return;
            }

            int randomIndex = Random.Range(0, audioIds.Count);
            int randomId = audioIds[randomIndex];
            PlayAudio(randomId);
        }

        /// <summary>
        /// 停止播放音频序列
        /// </summary>
        public void StopAudioSequence()
        {
            if (_audioSequenceCoroutine != null)
            {
                _coroutineRunner.StopCoroutine(_audioSequenceCoroutine);
                _audioSequenceCoroutine = null;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 播放默认的背景音乐，这里留空不做处理，大家可以根据自己的需求播放默认音乐
        /// </summary>
        private void PlayDefaultMusic()
        {
            //TODO 这里可以用来播放自己游戏的默认音乐
            // PlayMusicFunc(DefaultMusicPath, true);
        }

        private void PlayMusicFunc(AudioClip musicClip, bool loop)
        {
            StopAudioSequence(); // 确保终止可能仍在运行的BGM序列协程，避免切换到其他曲目
            if (!_enableBgMusic)
            {
                return;
            }

            StopMusic();
            if (musicClip != null)
            {
                _bgMusic.clip = musicClip;
                _bgMusic.loop = loop;
                ChangeMusicVolume(_musicVolume); // 重新应用音量设置
                _bgMusic.Play();
                _currentBgMusicSource = _bgMusic;
            }
        }

        private void PlaySoundFunc(string soundPath)
        {
            if (!_enableSound)
            {
                return;
            }

            var soundClipAsset = Game.Asset.Load<AudioClip>($"Audio/SoundEffect/{soundPath}");
            if (soundClipAsset != null)
            {
                PlaySoundFunc(soundClipAsset, AudioChannel.SoundEffect);
            }
        }

        private void PlaySoundFunc(AudioClip clip, AudioChannel channel)
        {
            if (!_enableSound || clip == null)
            {
                return;
            }

            AudioSource source = GetSoundSource(channel);
            source.clip = clip;
            source.loop = false;
            source.volume = GetFinalVolume(channel, _soundVolume);
            
            source.Play();
            
            _coroutineRunner.StartCoroutine(ReturnToPoolAfterPlay(source));
        }

        private AudioSource GetSoundSource(AudioChannel channel)
        {
            AudioSource source;
            if (_soundPool.Count > 0)
            {
                source = _soundPool.Dequeue();
            }
            else
            {
                source = CreateSoundSource();
            }
            source.gameObject.SetActive(true);
            source.GetComponent<AudioSourceInfo>().Channel = channel;
            _activeSoundSources.Add(source);
            return source;
        }

        private void ReturnSoundSource(AudioSource source)
        {
            if (source == null) return;
            
            _activeSoundSources.Remove(source);
            source.Stop();
            source.clip = null;
            source.gameObject.SetActive(false);
            _soundPool.Enqueue(source);
        }
        
        private IEnumerator ReturnToPoolAfterPlay(AudioSource source)
        {
            yield return new WaitForSeconds(source.clip.length);
            ReturnSoundSource(source);
        }

        private IEnumerator PlaySequenceCoroutine(List<int> audioIds, bool loop, bool random)
        {
            // First, determine if this is a BGM sequence or a sound sequence.
            // We'll assume the list is homogeneous based on the first element.
            AudioConfig firstConfig = Game.Config.Get<AudioConfig>(audioIds[0]);
            if (firstConfig == null)
            {
                Log.Debug($"[AudioModule] Can not find AudioConfig with ID: {audioIds[0]} in sequence. Aborting.");
                _audioSequenceCoroutine = null;
                yield break;
            }

            bool isBgmSequence = firstConfig.AudioChannel == 1;

            if (isBgmSequence)
            {
                // BGM Sequence Logic
                AudioSource activeSource = _bgMusic;
                AudioSource inactiveSource = _bgMusic2;

                // 停止当前可能正在播放的音乐
                StopMusic();
                
                List<int> sequence = new List<int>(audioIds);

                // do
                // {
                    if (random)
                    {
                        sequence.Shuffle();
                    }
                    
                    for (int i = 0; i < sequence.Count; i++)
                    {
                        int id = sequence[i];
                        AudioConfig config = Game.Config.Get<AudioConfig>(id);
                        if (config == null || config.AudioChannel != 1) // Skip if not found or not BGM
                        {
                            Log.Debug($"[AudioModule] Invalid or non-BGM AudioConfig with ID: {id} in BGM sequence.");
                            continue;
                        }

                        if (!_enableBgMusic) continue;

                        string resourcePath = $"Audio/BGM/{config.AudioPath}/{config.AudioName}";
                        AudioClip clipToPlay = Game.Asset.Load<AudioClip>(resourcePath);

                        if (clipToPlay != null)
                        {
                            inactiveSource.clip = clipToPlay;
                            inactiveSource.loop = false;
                            inactiveSource.volume = 0;
                            inactiveSource.Play();

                            var info = inactiveSource.GetComponent<AudioSourceInfo>();
                            if (info != null) info.Channel = AudioChannel.BGM;

                            _coroutineRunner.StartCoroutine(FadeVolumeMultiplier(inactiveSource, CROSS_FADE_TIME, 0f, 1f));
                            if(activeSource.isPlaying)
                                _coroutineRunner.StartCoroutine(FadeVolumeMultiplier(activeSource, CROSS_FADE_TIME, 1f, 0f));
                            
                            yield return new WaitForSeconds(CROSS_FADE_TIME);
                            
                            var temp = activeSource;
                            activeSource = inactiveSource;
                            inactiveSource = temp;
                            _currentBgMusicSource = activeSource;

                            float waitTime = clipToPlay.length - CROSS_FADE_TIME;
                            if (waitTime > 0)
                            {
                                yield return new WaitForSeconds(waitTime);
                            }
                        }
                        else
                        {
                            Log.Debug($"[AudioModule] Load audio failed in sequence, path: {resourcePath}");
                        }
                    }
                // } while (loop);

                if (activeSource.isPlaying)
                {
                    _coroutineRunner.StartCoroutine(FadeVolumeMultiplier(activeSource, CROSS_FADE_TIME, 1f, 0f));
                }
            }
            else
            {
                // Sound Sequence Logic
                List<int> sequence = new List<int>(audioIds);
                do
                {
                    if (random)
                    {
                        sequence.Shuffle();
                    }

                    for (int i = 0; i < sequence.Count; i++)
                    {
                        int id = sequence[i];
                        AudioConfig config = Game.Config.Get<AudioConfig>(id);
                        if (config == null || config.AudioChannel == 1) // Skip if not found or is BGM
                        {
                            Log.Debug($"[AudioModule] Invalid or BGM AudioConfig with ID: {id} in sound sequence.");
                            continue;
                        }

                        if (!_enableSound) { yield break; }

                        string folder = "";
                        AudioChannel channelType = AudioChannel.SoundEffect;
                        switch (config.AudioChannel)
                        {
                            case 2: folder = "SoundEffect"; channelType = AudioChannel.SoundEffect; break;
                            case 3: folder = "Ambient"; channelType = AudioChannel.Ambient; break;
                            case 4: folder = "Story"; channelType = AudioChannel.Story; break;
                            default:
                                Log.Debug($"[AudioModule] Audio ID {id} in sequence has an unsupported type: {config.AudioChannel}. Skipping.");
                                continue;
                        }
                        string resourcePath = $"Audio/{folder}/{config.AudioPath}/{config.AudioName}";
                        AudioClip clipToPlay = Game.Asset.Load<AudioClip>(resourcePath);

                        if (clipToPlay != null)
                        {
                            PlaySoundFunc(clipToPlay, channelType);
                            yield return new WaitForSeconds(clipToPlay.length);
                        }
                        else
                        {
                            Log.Debug($"[AudioModule] Load audio failed in sequence, path: {resourcePath}");
                        }
                    }
                } while (loop);
            }

            _audioSequenceCoroutine = null;
        }

        private IEnumerator FadeVolumeMultiplier(AudioSource source, float duration, float startMultiplier, float endMultiplier)
        {
            float timer = 0f;
            var info = source.GetComponent<AudioSourceInfo>();
            if (info == null) yield break;

            // 如果音源未激活，则不执行任何操作
            if (!source.gameObject.activeInHierarchy || !source.isPlaying)
                yield break;

            while (timer < duration)
            {
                timer += Time.deltaTime;
                float currentMultiplier = Mathf.Lerp(startMultiplier, endMultiplier, timer / duration);
                // 在协程中实时获取最新的基础音量
                float currentBaseVolume = (info.Channel == AudioChannel.BGM) ? _musicVolume : _soundVolume;
                source.volume = GetFinalVolume(info.Channel, currentBaseVolume) * currentMultiplier;
                yield return null;
            }

            float finalBaseVolume = (info.Channel == AudioChannel.BGM) ? _musicVolume : _soundVolume;
            source.volume = GetFinalVolume(info.Channel, finalBaseVolume) * endMultiplier;

            if (endMultiplier == 0f)
            {
                source.Stop();
                source.clip = null;
            }
        }

        private AudioSource CreateSoundSource()
        {
            var go = new GameObject("Pooled_AudioSource_Sound");
            go.transform.SetParent(_soundPoolParent);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            go.AddComponent<AudioSourceInfo>(); // 添加辅助信息组件
            go.SetActive(false);
            return source;
        }

        private float GetFinalVolume(AudioChannel channel, float baseVolume)
        {
            int index = (int)channel;
            if (_defaultAudioVolumes != null && _defaultAudioVolumes.Length > index)
            {
                return baseVolume * _defaultAudioVolumes[index];
            }
            return baseVolume;
        }

        #endregion
    }
}