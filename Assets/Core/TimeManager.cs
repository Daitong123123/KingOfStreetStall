using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// 游戏时间变化事件
    /// </summary>
    public class GameTimeChangedEvent : IEvent
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Day { get; set; }
        public int Week { get; set; }
        public int Month { get; set; }
    }

    /// <summary>
    /// 营业开始事件
    /// </summary>
    public class BusinessStartEvent : IEvent
    {
    }

    /// <summary>
    /// 营业结束事件
    /// </summary>
    public class BusinessEndEvent : IEvent
    {
    }

    /// <summary>
    /// 每日开始事件
    /// </summary>
    public class NewDayEvent : IEvent
    {
        public int Day { get; set; }
        public int Week { get; set; }
        public int Month { get; set; }
    }

    /// <summary>
    /// 时间管理器
    /// 管理游戏内时间和时间流速
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        #region 单例模式
        private static TimeManager _instance;
        public static TimeManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject timeManagerObj = new GameObject("TimeManager");
                    _instance = timeManagerObj.AddComponent<TimeManager>();
                    DontDestroyOnLoad(timeManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 内部类
        /// <summary>
        /// 时间事件
        /// </summary>
        private class TimeEvent
        {
            public float TriggerTime { get; set; }
            public Action Callback { get; set; }
            public bool IsRecurring { get; set; }
            public float Interval { get; set; }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 游戏内当前小时（0-23）
        /// </summary>
        private int _currentHour = 8;
        public int CurrentHour => _currentHour;

        /// <summary>
        /// 游戏内当前分钟（0-59）
        /// </summary>
        private int _currentMinute = 0;
        public int CurrentMinute => _currentMinute;

        /// <summary>
        /// 游戏内当前天数
        /// </summary>
        private int _currentDay = 1;
        public int CurrentDay => _currentDay;

        /// <summary>
        /// 游戏内当前周数
        /// </summary>
        private int _currentWeek = 1;
        public int CurrentWeek => _currentWeek;

        /// <summary>
        /// 游戏内当前月数
        /// </summary>
        private int _currentMonth = 1;
        public int CurrentMonth => _currentMonth;

        /// <summary>
        /// 游戏内时间流速（1.0表示正常速度）
        /// </summary>
        private float _timeScale = 1.0f;
        public float TimeScale
        {
            get { return _timeScale; }
            set { _timeScale = Mathf.Max(0, value); }
        }

        /// <summary>
        /// 游戏内每分钟对应的现实秒数
        /// </summary>
        public float SecondsPerMinute = 1.0f;

        /// <summary>
        /// 营业开始时间（小时）
        /// </summary>
        public int BusinessStartTime = 8;

        /// <summary>
        /// 营业结束时间（小时）
        /// </summary>
        public int BusinessEndTime = 24;

        /// <summary>
        /// 当前是否处于营业时段
        /// </summary>
        public bool IsBusinessTime => _currentHour >= BusinessStartTime && _currentHour < BusinessEndTime;

        /// <summary>
        /// 时间事件列表
        /// </summary>
        private List<TimeEvent> _timeEvents = new List<TimeEvent>();

        /// <summary>
        /// 时间累积（现实秒数）
        /// </summary>
        private float _timeAccumulator = 0;

        /// <summary>
        /// 游戏内时间（分钟）
        /// </summary>
        private float _gameTimeInMinutes = 0;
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

            // 初始化游戏内时间
            _gameTimeInMinutes = _currentHour * 60 + _currentMinute;
        }

        private void Update()
        {
            if (_timeScale <= 0)
                return;

            // 更新时间累积
            _timeAccumulator += Time.deltaTime * _timeScale;

            // 检查是否需要更新游戏内时间
            if (_timeAccumulator >= SecondsPerMinute)
            {
                // 更新游戏内时间
                _gameTimeInMinutes++;
                _timeAccumulator -= SecondsPerMinute;

                // 更新小时和分钟
                int totalMinutes = (int)_gameTimeInMinutes;
                _currentHour = totalMinutes / 60 % 24;
                _currentMinute = totalMinutes % 60;

                // 检查是否需要更新天数
                if (_currentHour == 0 && _currentMinute == 0)
                {
                    NewDay();
                }

                // 检查营业时段变化
                CheckBusinessTimeChange();

                // 触发时间变化事件
                EventManager.Instance.TriggerEvent(new GameTimeChangedEvent
                {
                    Hour = _currentHour,
                    Minute = _currentMinute,
                    Day = _currentDay,
                    Week = _currentWeek,
                    Month = _currentMonth
                });

                // 检查时间事件
                CheckTimeEvents();
            }
        }
        #endregion

        #region 时间控制
        /// <summary>
        /// 设置时间流速
        /// </summary>
        /// <param name="timeScale">时间流速（0表示暂停）</param>
        public void SetTimeScale(float timeScale)
        {
            _timeScale = Mathf.Max(0, timeScale);
            Debug.Log($"Set time scale to: {_timeScale}");
        }

        /// <summary>
        /// 设置游戏内时间
        /// </summary>
        /// <param name="hour">小时（0-23）</param>
        /// <param name="minute">分钟（0-59）</param>
        public void SetGameTime(int hour, int minute)
        {
            _currentHour = Mathf.Clamp(hour, 0, 23);
            _currentMinute = Mathf.Clamp(minute, 0, 59);
            _gameTimeInMinutes = _currentHour * 60 + _currentMinute;

            Debug.Log($"Set game time to: {_currentHour:00}:{_currentMinute:00}");

            // 触发时间变化事件
            EventManager.Instance.TriggerEvent(new GameTimeChangedEvent
            {
                Hour = _currentHour,
                Minute = _currentMinute,
                Day = _currentDay,
                Week = _currentWeek,
                Month = _currentMonth
            });

            // 检查营业时段变化
            CheckBusinessTimeChange();
        }

        /// <summary>
        /// 推进游戏内时间
        /// </summary>
        /// <param name="minutes">要推进的分钟数</param>
        public void AdvanceTime(int minutes)
        {
            _gameTimeInMinutes += minutes;

            // 更新小时和分钟
            int totalMinutes = (int)_gameTimeInMinutes;
            _currentHour = totalMinutes / 60 % 24;
            _currentMinute = totalMinutes % 60;

            // 检查是否需要更新天数
            int daysToAdvance = totalMinutes / (24 * 60);
            if (daysToAdvance > 0)
            {
                for (int i = 0; i < daysToAdvance; i++)
                {
                    NewDay();
                }
            }

            Debug.Log($"Advanced time by {minutes} minutes. New time: {_currentHour:00}:{_currentMinute:00}");

            // 触发时间变化事件
            EventManager.Instance.TriggerEvent(new GameTimeChangedEvent
            {
                Hour = _currentHour,
                Minute = _currentMinute,
                Day = _currentDay,
                Week = _currentWeek,
                Month = _currentMonth
            });

            // 检查营业时段变化
            CheckBusinessTimeChange();

            // 检查时间事件
            CheckTimeEvents();
        }
        #endregion

        #region 时间事件调度
        /// <summary>
        /// 注册时间事件
        /// </summary>
        /// <param name="delayMinutes">延迟分钟数</param>
        /// <param name="callback">回调函数</param>
        /// <param name="isRecurring">是否重复触发</param>
        /// <param name="intervalMinutes">重复间隔分钟数（仅当isRecurring为true时有效）</param>
        public void RegisterTimeEvent(float delayMinutes, Action callback, bool isRecurring = false, float intervalMinutes = 0)
        {
            float triggerTime = _gameTimeInMinutes + delayMinutes;
            
            var timeEvent = new TimeEvent
            {
                TriggerTime = triggerTime,
                Callback = callback,
                IsRecurring = isRecurring,
                Interval = intervalMinutes
            };
            
            _timeEvents.Add(timeEvent);
            Debug.Log($"Registered time event. Trigger time: {triggerTime}, Is recurring: {isRecurring}");
        }

        /// <summary>
        /// 移除时间事件
        /// </summary>
        /// <param name="callback">要移除的回调函数</param>
        public void RemoveTimeEvent(Action callback)
        {
            _timeEvents.RemoveAll(e => e.Callback == callback);
            Debug.Log("Removed time event");
        }

        /// <summary>
        /// 检查并触发时间事件
        /// </summary>
        private void CheckTimeEvents()
        {
            List<TimeEvent> eventsToRemove = new List<TimeEvent>();
            List<TimeEvent> eventsToAdd = new List<TimeEvent>();

            foreach (var timeEvent in _timeEvents)
            {
                if (_gameTimeInMinutes >= timeEvent.TriggerTime)
                {
                    // 触发事件回调
                    try
                    {
                        timeEvent.Callback?.Invoke();
                        Debug.Log("Triggered time event");
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error in time event callback: {e.Message}\n{e.StackTrace}");
                    }

                    // 处理重复事件
                    if (timeEvent.IsRecurring)
                    {
                        // 创建新的重复事件
                        var newEvent = new TimeEvent
                        {
                            TriggerTime = timeEvent.TriggerTime + timeEvent.Interval,
                            Callback = timeEvent.Callback,
                            IsRecurring = true,
                            Interval = timeEvent.Interval
                        };
                        eventsToAdd.Add(newEvent);
                    }

                    // 标记为要移除
                    eventsToRemove.Add(timeEvent);
                }
            }

            // 移除已触发的事件
            foreach (var timeEvent in eventsToRemove)
            {
                _timeEvents.Remove(timeEvent);
            }

            // 添加新的重复事件
            foreach (var timeEvent in eventsToAdd)
            {
                _timeEvents.Add(timeEvent);
            }
        }
        #endregion

        #region 日期管理
        /// <summary>
        /// 新的一天
        /// </summary>
        private void NewDay()
        {
            _currentDay++;
            
            // 检查是否需要更新周数（每周7天）
            if (_currentDay % 7 == 1)
            {
                _currentWeek++;
                
                // 检查是否需要更新月数（每月4周）
                if (_currentWeek % 4 == 1)
                {
                    _currentMonth++;
                }
            }

            Debug.Log($"New day: Day {_currentDay}, Week {_currentWeek}, Month {_currentMonth}");

            // 触发新的一天事件
            EventManager.Instance.TriggerEvent(new NewDayEvent
            {
                Day = _currentDay,
                Week = _currentWeek,
                Month = _currentMonth
            });
        }
        #endregion

        #region 营业时段管理
        /// <summary>
        /// 检查营业时段变化
        /// </summary>
        private void CheckBusinessTimeChange()
        {
            // 检查是否进入营业时段
            if (_currentHour == BusinessStartTime && _currentMinute == 0)
            {
                Debug.Log("Business started");
                EventManager.Instance.TriggerEvent(new BusinessStartEvent());
            }
            // 检查是否离开营业时段
            else if (_currentHour == BusinessEndTime && _currentMinute == 0)
            {
                Debug.Log("Business ended");
                EventManager.Instance.TriggerEvent(new BusinessEndEvent());
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 获取游戏内当前时间的字符串表示
        /// </summary>
        /// <returns>时间字符串（格式：HH:MM）</returns>
        public string GetCurrentTimeString()
        {   
            return $"{_currentHour:00}:{_currentMinute:00}";
        }

        /// <summary>
        /// 获取游戏内当前日期的字符串表示
        /// </summary>
        /// <returns>日期字符串（格式：Day X, Week Y, Month Z）</returns>
        public string GetCurrentDateString()
        {   
            return $"Day {_currentDay}, Week {_currentWeek}, Month {_currentMonth}";
        }

        /// <summary>
        /// 获取游戏内当前时间和日期的完整字符串表示
        /// </summary>
        /// <returns>完整时间日期字符串</returns>
        public string GetFullDateTimeString()
        {   
            return $"{GetCurrentDateString()} - {GetCurrentTimeString()}";
        }
        #endregion
    }
}