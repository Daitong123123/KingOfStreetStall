using UnityEngine;
using UnityEngine.UI;
using Core;

namespace Animation
{
    /// <summary>
    /// 精灵动画
    /// 处理单个精灵动画的播放、停止和暂停功能
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimation : MonoBehaviour
    {
        #region 枚举类型
        /// <summary>
        /// 动画播放状态
        /// </summary>
        public enum AnimationState
        {
            Idle,
            Playing,
            Paused,
            Stopped
        }
        #endregion

        #region 字段和属性
        [Header("动画基本设置")]
        [SerializeField] protected string _animationName = "DefaultAnimation";
        public string AnimationName => _animationName;
        
        [SerializeField] protected Sprite[] _spriteFrames = new Sprite[0];
        public Sprite[] SpriteFrames => _spriteFrames;
        
        [SerializeField] protected float _frameRate = 12f;
        public float FrameRate => _frameRate;
        
        [SerializeField] protected bool _loop = true;
        public bool Loop => _loop;
        
        [SerializeField] protected bool _playOnStart = false;
        public bool PlayOnStart => _playOnStart;
        
        [Header("组件引用")]
        [SerializeField] protected SpriteRenderer _spriteRenderer;
        [SerializeField] protected Image _image;
        
        #region 运行时属性
        protected float _frameTimer = 0f;
        protected int _currentFrameIndex = 0;
        public int CurrentFrameIndex => _currentFrameIndex;
        
        protected AnimationState _currentState = AnimationState.Idle;
        public AnimationState CurrentState => _currentState;
        
        protected bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion
        #endregion

        #region 生命周期方法
        protected virtual void Awake()
        {
            // 初始化组件引用
            if (_spriteRenderer == null)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
            }
            
            // 如果没有SpriteRenderer，尝试获取Image组件
            if (_spriteRenderer == null)
            {
                _image = GetComponent<Image>();
            }
            
            // 注册动画到AnimationManager
            AnimationManager.Instance.RegisterAnimation(gameObject, _animationName, this);
        }

        protected virtual void Start()
        {
            Initialize();
            
            // 根据设置自动播放动画
            if (_playOnStart)
            {
                Play();
            }
        }

        protected virtual void Update()
        {
            // 只有在播放状态下才更新动画
            if (_currentState == AnimationState.Playing)
            {
                UpdateAnimation();
            }
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化动画
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }
            
            Debug.Log($"Initializing SpriteAnimation: {_animationName} on {gameObject.name}");
            
            // 确保有精灵帧
            if (_spriteFrames.Length == 0)
            {
                Debug.LogWarning($"SpriteAnimation '{_animationName}' has no sprite frames!");
                _currentState = AnimationState.Stopped;
                _isInitialized = true;
                return;
            }
            
            // 设置初始帧
            SetSpriteFrame(0);
            
            _currentState = AnimationState.Stopped;
            _isInitialized = true;
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 播放动画
        /// </summary>
        public void Play()
        {
            if (!_isInitialized)
            {
                Initialize();
            }
            
            if (_spriteFrames.Length == 0)
            {
                return;
            }
            
            _currentState = AnimationState.Playing;
            _frameTimer = 0f;
            Debug.Log($"Playing SpriteAnimation: {_animationName} on {gameObject.name}");
        }

        /// <summary>
        /// 停止动画
        /// </summary>
        public void Stop()
        {
            _currentState = AnimationState.Stopped;
            _currentFrameIndex = 0;
            _frameTimer = 0f;
            SetSpriteFrame(0);
            Debug.Log($"Stopped SpriteAnimation: {_animationName} on {gameObject.name}");
        }

        /// <summary>
        /// 暂停动画
        /// </summary>
        public void Pause()
        {
            if (_currentState == AnimationState.Playing)
            {
                _currentState = AnimationState.Paused;
                Debug.Log($"Paused SpriteAnimation: {_animationName} on {gameObject.name}");
            }
        }

        /// <summary>
        /// 恢复动画播放
        /// </summary>
        public void Resume()
        {
            if (_currentState == AnimationState.Paused)
            {
                _currentState = AnimationState.Playing;
                Debug.Log($"Resumed SpriteAnimation: {_animationName} on {gameObject.name}");
            }
        }

        /// <summary>
        /// 设置动画帧序列
        /// </summary>
        /// <param name="frames">精灵帧序列</param>
        public void SetSpriteFrames(Sprite[] frames)
        {
            _spriteFrames = frames;
            _currentFrameIndex = 0;
            _frameTimer = 0f;
            
            if (_isInitialized && _spriteFrames.Length > 0)
            {
                SetSpriteFrame(0);
            }
        }

        /// <summary>
        /// 设置动画播放速度
        /// </summary>
        /// <param name="frameRate">帧速率</param>
        public void SetFrameRate(float frameRate)
        {
            _frameRate = Mathf.Max(0.1f, frameRate);
        }

        /// <summary>
        /// 设置动画是否循环
        /// </summary>
        /// <param name="loop">是否循环</param>
        public void SetLoop(bool loop)
        {
            _loop = loop;
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 更新动画帧
        /// </summary>
        protected virtual void UpdateAnimation()
        {
            // 更新帧计时器
            _frameTimer += Time.deltaTime;
            
            // 检查是否需要切换到下一帧
            float frameDuration = 1f / _frameRate;
            if (_frameTimer >= frameDuration)
            {
                // 重置计时器
                _frameTimer -= frameDuration;
                
                // 切换到下一帧
                _currentFrameIndex++;
                
                // 检查是否到达动画末尾
                if (_currentFrameIndex >= _spriteFrames.Length)
                {
                    if (_loop)
                    {
                        // 循环播放，重置到第一帧
                        _currentFrameIndex = 0;
                    }
                    else
                    {
                        // 非循环播放，停止动画
                        _currentFrameIndex = _spriteFrames.Length - 1;
                        _currentState = AnimationState.Stopped;
                        OnAnimationComplete();
                    }
                }
                
                // 更新精灵显示
                SetSpriteFrame(_currentFrameIndex);
            }
        }

        /// <summary>
        /// 设置当前显示的精灵帧
        /// </summary>
        /// <param name="frameIndex">帧索引</param>
        protected virtual void SetSpriteFrame(int frameIndex)
        {
            if (_spriteFrames.Length == 0 || frameIndex < 0 || frameIndex >= _spriteFrames.Length)
            {
                return;
            }
            
            Sprite frame = _spriteFrames[frameIndex];
            if (frame == null)
            {
                return;
            }
            
            // 更新SpriteRenderer或Image组件
            if (_spriteRenderer != null)
            {
                _spriteRenderer.sprite = frame;
            }
            else if (_image != null)
            {
                _image.sprite = frame;
            }
        }

        /// <summary>
        /// 动画播放完成事件
        /// </summary>
        protected virtual void OnAnimationComplete()
        {
            Debug.Log($"SpriteAnimation completed: {_animationName} on {gameObject.name}");
            
            // 触发动画完成事件
            EventManager.Instance.TriggerEvent(new SpriteAnimationCompleteEvent(gameObject, _animationName));
        }
        #endregion
    }
    
    #region 事件定义
    /// <summary>
    /// 精灵动画完成事件
    /// </summary>
    public class SpriteAnimationCompleteEvent : IEvent
    {
        public GameObject GameObject { get; private set; }
        public string AnimationName { get; private set; }
        
        public SpriteAnimationCompleteEvent(GameObject gameObject, string animationName)
        {
            GameObject = gameObject;
            AnimationName = animationName;
        }
    }
    #endregion
}