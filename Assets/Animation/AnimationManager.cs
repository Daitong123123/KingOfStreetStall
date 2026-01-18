using System.Collections.Generic;
using UnityEngine;
using Core;

namespace Animation
{
    /// <summary>
    /// 动画管理器
    /// 负责管理游戏对象的动画效果
    /// </summary>
    public class AnimationManager : MonoBehaviour
    {
        #region 单例模式
        private static AnimationManager _instance;
        public static AnimationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject animationManagerObj = new GameObject("AnimationManager");
                    _instance = animationManagerObj.AddComponent<AnimationManager>();
                    DontDestroyOnLoad(animationManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        // 存储所有动画组件
        private Dictionary<GameObject, Dictionary<string, SpriteAnimation>> _animations = new Dictionary<GameObject, Dictionary<string, SpriteAnimation>>();
        #endregion

        #region 生命周期方法
        private void Awake()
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

        private void Start()
        {
            // 初始化动画管理器
            Initialize();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化动画管理器
        /// </summary>
        public void Initialize()
        {
            Debug.Log("Initializing AnimationManager...");
        }
        #endregion

        #region 动画管理方法
        /// <summary>
        /// 注册动画组件
        /// </summary>
        /// <param name="gameObject">游戏对象</param>
        /// <param name="animationName">动画名称</param>
        /// <param name="animation">动画组件</param>
        public void RegisterAnimation(GameObject gameObject, string animationName, SpriteAnimation animation)
        {
            if (!_animations.ContainsKey(gameObject))
            {
                _animations.Add(gameObject, new Dictionary<string, SpriteAnimation>());
            }
            
            if (!_animations[gameObject].ContainsKey(animationName))
            {
                _animations[gameObject].Add(animationName, animation);
            }
        }

        /// <summary>
        /// 播放动画
        /// </summary>
        /// <param name="gameObject">游戏对象</param>
        /// <param name="animationName">动画名称</param>
        public void PlayAnimation(GameObject gameObject, string animationName)
        {
            if (_animations.ContainsKey(gameObject) && _animations[gameObject].ContainsKey(animationName))
            {
                SpriteAnimation animation = _animations[gameObject][animationName];
                animation.Play();
                Debug.Log($"Playing animation: {animationName} on {gameObject.name}");
            }
            else
            {
                Debug.LogWarning($"Animation not found: {animationName} on {gameObject.name}");
            }
        }

        /// <summary>
        /// 停止动画
        /// </summary>
        /// <param name="gameObject">游戏对象</param>
        /// <param name="animationName">动画名称</param>
        public void StopAnimation(GameObject gameObject, string animationName)
        {
            if (_animations.ContainsKey(gameObject) && _animations[gameObject].ContainsKey(animationName))
            {
                SpriteAnimation animation = _animations[gameObject][animationName];
                animation.Stop();
                Debug.Log($"Stopping animation: {animationName} on {gameObject.name}");
            }
            else
            {
                Debug.LogWarning($"Animation not found: {animationName} on {gameObject.name}");
            }
        }

        /// <summary>
        /// 暂停动画
        /// </summary>
        /// <param name="gameObject">游戏对象</param>
        /// <param name="animationName">动画名称</param>
        public void PauseAnimation(GameObject gameObject, string animationName)
        {
            if (_animations.ContainsKey(gameObject) && _animations[gameObject].ContainsKey(animationName))
            {
                SpriteAnimation animation = _animations[gameObject][animationName];
                animation.Pause();
                Debug.Log($"Pausing animation: {animationName} on {gameObject.name}");
            }
            else
            {
                Debug.LogWarning($"Animation not found: {animationName} on {gameObject.name}");
            }
        }

        /// <summary>
        /// 从管理器中移除游戏对象的所有动画
        /// </summary>
        /// <param name="gameObject">游戏对象</param>
        public void RemoveGameObjectAnimations(GameObject gameObject)
        {
            if (_animations.ContainsKey(gameObject))
            {
                _animations.Remove(gameObject);
                Debug.Log($"Removed all animations for {gameObject.name}");
            }
        }
        #endregion
    }
}