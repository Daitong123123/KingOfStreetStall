using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// 游戏状态枚举
    /// </summary>
    public enum GameState
    {
        MainMenu,
        GamePlaying,
        Paused,
        Settlement,
        Loading,
        
        // 别名，用于兼容CustomerManager
        InGame = GamePlaying,
        GameOver = Settlement
    }
    
    /// <summary>
    /// 事件接口，所有事件必须实现此接口
    /// </summary>
    public interface IEvent
    {
    }
    
    /// <summary>
    /// 游戏状态变化事件
    /// </summary>
    public class GameStateChangedEvent : IEvent
    {
        public GameState OldState;
        public GameState NewState;
    }

    /// <summary>
    /// 事件管理器
    /// 提供模块间松耦合通信机制
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        #region 单例模式
        private static EventManager _instance;
        public static EventManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject eventManagerObj = new GameObject("EventManager");
                    _instance = eventManagerObj.AddComponent<EventManager>();
                    DontDestroyOnLoad(eventManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 事件监听器字典
        /// Key: 事件类型
        /// Value: 该事件类型的所有监听器列表
        /// </summary>
        private Dictionary<Type, List<Delegate>> _eventListeners = new Dictionary<Type, List<Delegate>>();
        
        /// <summary>
        /// 事件日志黑名单
        /// 可在Inspector面板配置，用于过滤掉频繁触发的事件日志
        /// </summary>
        [Header("事件日志配置")]
        [SerializeField] private List<string> _eventLogBlacklist = new List<string> {
            "GameTimeChangedEvent",
            "IngredientStateChangedEvent",
            "IngredientFreshnessChangedEvent"
        };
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
        #endregion

        #region 事件注册与移除
        /// <summary>
        /// 注册事件监听器
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="listener">事件监听器</param>
        public void RegisterEvent<T>(Action<T> listener) where T : IEvent
        {
            Type eventType = typeof(T);
            
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType] = new List<Delegate>();
            }
            
            if (!_eventListeners[eventType].Contains(listener))
            {
                _eventListeners[eventType].Add(listener);
                Debug.Log($"Registered listener for event: {eventType.Name}");
            }
        }

        /// <summary>
        /// 移除事件监听器
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="listener">事件监听器</param>
        public void UnregisterEvent<T>(Action<T> listener) where T : IEvent
        {
            Type eventType = typeof(T);
            
            if (_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType].Remove(listener);
                Debug.Log($"Unregistered listener for event: {eventType.Name}");
                
                // 如果该事件类型没有监听器了，移除该事件类型
                if (_eventListeners[eventType].Count == 0)
                {
                    _eventListeners.Remove(eventType);
                    Debug.Log($"Removed event type: {eventType.Name} (no listeners left)");
                }
            }
        }
        #endregion

        #region 事件触发
        /// <summary>
        /// 触发事件（同步）
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="eventData">事件数据</param>
        public void TriggerEvent<T>(T eventData) where T : IEvent
        {
            Type eventType = typeof(T);
            
            if (_eventListeners.ContainsKey(eventType))
            {
                // 复制监听器列表，防止在触发过程中修改列表导致异常
                List<Delegate> listenersCopy = new List<Delegate>(_eventListeners[eventType]);
                
                // 检查事件类型是否在黑名单中，不在黑名单中才打印日志
                if (!_eventLogBlacklist.Contains(eventType.Name))
                {
                    Debug.Log($"Triggering event: {eventType.Name}, listeners count: {listenersCopy.Count}");
                }
                
                foreach (Delegate listener in listenersCopy)
                {
                    Action<T> typedListener = listener as Action<T>;
                    if (typedListener != null)
                    {
                        try
                        {
                            typedListener(eventData);
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"Error in event listener for {eventType.Name}: {e.Message}\n{e.StackTrace}");
                        }
                    }
                }
            }
            else
            {
                //Debug.LogWarning($"No listeners for event: {eventType.Name}");
            }
        }

        /// <summary>
        /// 触发事件（异步）
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="eventData">事件数据</param>
        public void TriggerEventAsync<T>(T eventData) where T : IEvent
        {
            // 在下一帧触发事件
            StartCoroutine(TriggerEventAsyncCoroutine(eventData));
        }

        /// <summary>
        /// 异步触发事件的协程
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="eventData">事件数据</param>
        /// <returns></returns>
        private System.Collections.IEnumerator TriggerEventAsyncCoroutine<T>(T eventData) where T : IEvent
        {
            yield return null;
            TriggerEvent(eventData);
        }
        #endregion

        #region 调试方法
        /// <summary>
        /// 获取当前注册的所有事件类型
        /// </summary>
        /// <returns>事件类型数组</returns>
        public Type[] GetRegisteredEventTypes()
        {
            Type[] eventTypes = new Type[_eventListeners.Count];
            _eventListeners.Keys.CopyTo(eventTypes, 0);
            return eventTypes;
        }

        /// <summary>
        /// 获取指定事件类型的监听器数量
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <returns>监听器数量</returns>
        public int GetListenerCount<T>() where T : IEvent
        {
            Type eventType = typeof(T);
            if (_eventListeners.ContainsKey(eventType))
            {
                return _eventListeners[eventType].Count;
            }
            return 0;
        }
        #endregion
    }
}