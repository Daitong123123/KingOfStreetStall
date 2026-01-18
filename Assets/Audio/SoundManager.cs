using System.Collections.Generic;
using UnityEngine;
using Core;

namespace Audio
{
    /// <summary>
    /// 音效管理器
    /// 处理游戏的音效和背景音乐
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        #region 单例模式
        private static SoundManager _instance;
        public static SoundManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject soundManagerObj = new GameObject("SoundManager");
                    _instance = soundManagerObj.AddComponent<SoundManager>();
                    DontDestroyOnLoad(soundManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        [Header("音效设置")]
        [SerializeField] protected float _soundEffectVolume = 1.0f;
        public float SoundEffectVolume
        {
            get => _soundEffectVolume;
            set => _soundEffectVolume = Mathf.Clamp01(value);
        }
        
        [SerializeField] protected float _musicVolume = 0.5f;
        public float MusicVolume
        {
            get => _musicVolume;
            set => _musicVolume = Mathf.Clamp01(value);
        }
        
        [Header("组件引用")]
        [SerializeField] protected AudioSource _musicSource;
        
        #region 运行时属性
        protected AudioPool _audioPool;
        protected Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();
        protected bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion
        #endregion

        #region 生命周期方法
        protected virtual void Awake()
        {
            // 确保单例唯一性
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        protected virtual void Start()
        {
            Initialize();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化音效管理器
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }
            
            Debug.Log("Initializing SoundManager...");
            
            // 创建音频池
            _audioPool = new AudioPool();
            
            // 创建音乐源
            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.loop = true;
                _musicSource.volume = _musicVolume;
            }
            
            _isInitialized = true;
        }
        #endregion

        #region 音效播放方法
        /// <summary>
        /// 播放音效
        /// </summary>
        /// <param name="soundName">音效名称</param>
        public void PlaySoundEffect(string soundName)
        {
            if (!_isInitialized)
            {
                Initialize();
            }
            
            // 获取或加载音频剪辑
            AudioClip clip = GetAudioClip(soundName);
            if (clip == null)
            {
                Debug.LogWarning($"Sound effect not found: {soundName}");
                return;
            }
            
            // 从音频池获取音频源
            AudioSource audioSource = _audioPool.GetAudioSource();
            if (audioSource != null)
            {
                // 设置音频源属性
                audioSource.clip = clip;
                audioSource.volume = _soundEffectVolume;
                audioSource.loop = false;
                
                // 播放音效
                audioSource.Play();
                
                // 播放完毕后归还到音频池
                StartCoroutine(ReturnAudioSourceAfterPlay(audioSource, clip.length));
            }
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        /// <param name="musicName">音乐名称</param>
        public void PlayMusic(string musicName)
        {
            if (!_isInitialized)
            {
                Initialize();
            }
            
            // 获取或加载音频剪辑
            AudioClip clip = GetAudioClip(musicName);
            if (clip == null)
            {
                Debug.LogWarning($"Music not found: {musicName}");
                return;
            }
            
            // 设置音乐源属性
            _musicSource.clip = clip;
            _musicSource.volume = _musicVolume;
            _musicSource.loop = true;
            
            // 播放音乐
            _musicSource.Play();
        }

        /// <summary>
        /// 停止所有声音
        /// </summary>
        public void StopAllSounds()
        {
            // 停止背景音乐
            if (_musicSource != null && _musicSource.isPlaying)
            {
                _musicSource.Stop();
            }
            
            // 停止所有音效
            _audioPool.StopAllAudioSources();
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 获取或加载音频剪辑
        /// </summary>
        /// <param name="audioName">音频名称</param>
        /// <returns>音频剪辑</returns>
        protected AudioClip GetAudioClip(string audioName)
        {
            // 检查是否已经加载过
            if (_audioClips.ContainsKey(audioName))
            {
                return _audioClips[audioName];
            }
            
            // 使用ResourceManager加载音频剪辑
            AudioClip clip = ResourceManager.Instance.LoadResource<AudioClip>(audioName);
            if (clip != null)
            {
                // 缓存音频剪辑
                _audioClips[audioName] = clip;
            }
            
            return clip;
        }

        /// <summary>
        /// 播放完毕后归还音频源到音频池
        /// </summary>
        /// <param name="audioSource">音频源</param>
        /// <param name="delay">延迟时间</param>
        /// <returns>协程</returns>
        private System.Collections.IEnumerator ReturnAudioSourceAfterPlay(AudioSource audioSource, float delay)
        {
            yield return new WaitForSeconds(delay);
            _audioPool.ReturnAudioSource(audioSource);
        }
        #endregion
    }
}