using System.Collections.Generic;
using UnityEngine;

namespace Audio
{
    /// <summary>
    /// 音频池
    /// 管理音频源的池化，避免频繁创建和销毁音频源
    /// </summary>
    public class AudioPool
    {
        #region 字段和属性
        [Header("音频池设置")]
        protected int _initialPoolSize = 10;
        public int InitialPoolSize => _initialPoolSize;
        
        protected int _maxPoolSize = 20;
        public int MaxPoolSize => _maxPoolSize;
        
        #region 运行时属性
        protected GameObject _poolContainer;
        protected Queue<AudioSource> _audioSourcePool = new Queue<AudioSource>();
        protected List<AudioSource> _activeAudioSources = new List<AudioSource>();
        #endregion
        #endregion

        #region 构造方法
        /// <summary>
        /// 初始化音频池
        /// </summary>
        public AudioPool()
        {
            Initialize();
        }
        
        /// <summary>
        /// 使用自定义设置初始化音频池
        /// </summary>
        /// <param name="initialPoolSize">初始池大小</param>
        /// <param name="maxPoolSize">最大池大小</param>
        public AudioPool(int initialPoolSize, int maxPoolSize)
        {
            _initialPoolSize = initialPoolSize;
            _maxPoolSize = maxPoolSize;
            Initialize();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化音频池
        /// </summary>
        public void Initialize()
        {
            // 创建池容器
            _poolContainer = new GameObject("AudioPoolContainer");
            Object.DontDestroyOnLoad(_poolContainer);
            
            // 预创建初始数量的音频源
            for (int i = 0; i < _initialPoolSize; i++)
            {
                CreateAudioSource();
            }
        }
        #endregion

        #region 音频源管理方法
        /// <summary>
        /// 创建新的音频源
        /// </summary>
        /// <returns>新创建的音频源</returns>
        protected AudioSource CreateAudioSource()
        {
            GameObject audioObj = new GameObject($"AudioSource_{_audioSourcePool.Count + _activeAudioSources.Count}");
            audioObj.transform.parent = _poolContainer.transform;
            AudioSource audioSource = audioObj.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            
            // 将新创建的音频源加入池中
            _audioSourcePool.Enqueue(audioSource);
            
            return audioSource;
        }
        
        /// <summary>
        /// 从音频池获取音频源
        /// </summary>
        /// <returns>可用的音频源</returns>
        public AudioSource GetAudioSource()
        {
            AudioSource audioSource = null;
            
            // 如果池中有可用的音频源，直接取出使用
            if (_audioSourcePool.Count > 0)
            {
                audioSource = _audioSourcePool.Dequeue();
            }
            else
            {
                // 如果池已满，不创建新的音频源
                if (_activeAudioSources.Count < _maxPoolSize)
                {
                    // 创建新的音频源
                    audioSource = CreateAudioSource();
                    audioSource = _audioSourcePool.Dequeue();
                }
                else
                {
                    Debug.LogWarning("Audio pool is full. Cannot create more audio sources.");
                    return null;
                }
            }
            
            // 将音频源标记为活跃
            _activeAudioSources.Add(audioSource);
            return audioSource;
        }
        
        /// <summary>
        /// 将音频源归还到音频池
        /// </summary>
        /// <param name="audioSource">要归还的音频源</param>
        public void ReturnAudioSource(AudioSource audioSource)
        {
            if (audioSource == null)
            {
                return;
            }
            
            // 从活跃列表中移除
            if (_activeAudioSources.Contains(audioSource))
            {
                _activeAudioSources.Remove(audioSource);
            }
            
            // 重置音频源状态
            audioSource.Stop();
            audioSource.clip = null;
            audioSource.loop = false;
            
            // 将音频源归还到池中
            _audioSourcePool.Enqueue(audioSource);
        }
        
        /// <summary>
        /// 停止所有活跃的音频源
        /// </summary>
        public void StopAllAudioSources()
        {
            // 停止所有活跃的音频源
            foreach (AudioSource audioSource in _activeAudioSources)
            {
                if (audioSource != null)
                {
                    audioSource.Stop();
                    ReturnAudioSource(audioSource);
                }
            }
            
            // 清空活跃列表
            _activeAudioSources.Clear();
        }
        #endregion
    }
}