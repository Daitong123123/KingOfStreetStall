using UnityEngine;
using Core;
using System;

namespace Systems.BusinessSystem
{
    /// <summary>
    /// 营业系统事件定义
    /// </summary>
    public class BusinessStartedEvent : IEvent
    {
        public DateTime StartTime;
    }

    public class BusinessEndedEvent : IEvent
    {
        public DateTime EndTime;
        public float TotalIncome;
        public float TotalExpense;
        public float Profit;
    }

    /// <summary>
    /// 经营管理器
    /// 负责营业流程管理
    /// </summary>
    public class BusinessManager : MonoBehaviour
    {
        #region 单例模式
        private static BusinessManager _instance;
        public static BusinessManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject businessManagerObj = new GameObject("BusinessManager");
                    _instance = businessManagerObj.AddComponent<BusinessManager>();
                    DontDestroyOnLoad(businessManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 是否正在营业
        /// </summary>
        private bool _isBusinessOpen = false;
        public bool IsBusinessOpen => _isBusinessOpen;

        /// <summary>
        /// 营业开始时间
        /// </summary>
        private DateTime _businessStartTime;
        public DateTime BusinessStartTime => _businessStartTime;

        /// <summary>
        /// 营业结束时间
        /// </summary>
        private DateTime _businessEndTime;
        public DateTime BusinessEndTime => _businessEndTime;

        /// <summary>
        /// 今日总收入
        /// </summary>
        private float _todayIncome = 0f;
        public float TodayIncome => _todayIncome;

        /// <summary>
        /// 今日总支出
        /// </summary>
        private float _todayExpense = 0f;
        public float TodayExpense => _todayExpense;

        /// <summary>
        /// 经济系统实例
        /// </summary>
        private EconomySystem _economySystem;

        /// <summary>
        /// 摊位管理器实例
        /// </summary>
        private StallManager _stallManager;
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

            // 初始化依赖系统
            _economySystem = EconomySystem.Instance;
            _stallManager = StallManager.Instance;
        }

        private void Start()
        {
            // 注册事件监听
            RegisterEvents();
        }

        private void OnDestroy()
        {
            // 取消事件监听
            UnregisterEvents();
        }
        #endregion

        #region 事件处理
        /// <summary>
        /// 注册事件监听
        /// </summary>
        private void RegisterEvents()
        {
            // 可以在这里注册其他系统的事件
        }

        /// <summary>
        /// 取消事件监听
        /// </summary>
        private void UnregisterEvents()
        {
            // 可以在这里取消其他系统的事件监听
        }
        #endregion

        #region 营业流程管理
        /// <summary>
        /// 开始营业
        /// </summary>
        public void StartBusiness()
        {
            if (_isBusinessOpen)
            {
                Debug.LogWarning("Business is already open.");
                return;
            }

            // 重置今日收支
            _todayIncome = 0f;
            _todayExpense = 0f;

            // 记录营业开始时间
            _businessStartTime = DateTime.Now;
            _isBusinessOpen = true;

            // 触发营业开始事件
            EventManager.Instance.TriggerEvent(new BusinessStartedEvent
            {
                StartTime = _businessStartTime
            });

            Debug.Log("Business started at: " + _businessStartTime.ToString("HH:mm:ss"));
        }

        /// <summary>
        /// 结束营业
        /// </summary>
        public void EndBusiness()
        {
            if (!_isBusinessOpen)
            {
                Debug.LogWarning("Business is not open.");
                return;
            }

            // 记录营业结束时间
            _businessEndTime = DateTime.Now;
            _isBusinessOpen = false;

            // 计算利润
            float profit = CalculateProfit();

            // 触发营业结束事件
            EventManager.Instance.TriggerEvent(new BusinessEndedEvent
            {
                EndTime = _businessEndTime,
                TotalIncome = _todayIncome,
                TotalExpense = _todayExpense,
                Profit = profit
            });

            Debug.Log("Business ended at: " + _businessEndTime.ToString("HH:mm:ss"));
            Debug.Log(string.Format("Daily Summary - Income: {0:C2}, Expense: {1:C2}, Profit: {2:C2}", _todayIncome, _todayExpense, profit));
        }

        /// <summary>
        /// 计算利润
        /// </summary>
        /// <returns>利润值</returns>
        public float CalculateProfit()
        {
            return _todayIncome - _todayExpense;
        }
        #endregion

        #region 收支管理
        /// <summary>
        /// 添加收入
        /// </summary>
        /// <param name="amount">收入金额</param>
        public void AddIncome(float amount)
        {
            if (amount > 0)
            {
                _todayIncome += amount;
                Debug.Log(string.Format("Added income: {0:C2}, Total income: {1:C2}", amount, _todayIncome));
            }
        }

        /// <summary>
        /// 添加支出
        /// </summary>
        /// <param name="amount">支出金额</param>
        public void AddExpense(float amount)
        {
            if (amount > 0)
            {
                _todayExpense += amount;
                Debug.Log(string.Format("Added expense: {0:C2}, Total expense: {1:C2}", amount, _todayExpense));
            }
        }

        /// <summary>
        /// 重置今日收支
        /// </summary>
        public void ResetDailyAccount()
        {
            _todayIncome = 0f;
            _todayExpense = 0f;
            Debug.Log("Daily account reset.");
        }
        
        /// <summary>
        /// 获取今日利润
        /// </summary>
        /// <returns>今日利润</returns>
        public float GetTodayProfit()
        {
            return _todayIncome - _todayExpense;
        }
        
        /// <summary>
        /// 结算每日收入和支出到经济系统
        /// </summary>
        public void SettleDailyAccounts()
        {
            // 将今日收入添加到经济系统
            if (_todayIncome > 0)
            {
                _economySystem.AddIncome(_todayIncome, "每日营业收入", EconomySystem.IncomeType.CustomerPayment);
            }
            
            // 将今日支出添加到经济系统
            if (_todayExpense > 0)
            {
                _economySystem.AddExpense(_todayExpense, "每日营业支出", EconomySystem.ExpenseType.Other);
            }
            
            Debug.Log(string.Format("Settled daily accounts: Income {0:C2}, Expense {1:C2}, Profit {2:C2}", _todayIncome, _todayExpense, GetTodayProfit()));
        }
        #endregion

        #region 营业状态检查
        /// <summary>
        /// 检查是否在营业时间段内
        /// </summary>
        /// <returns>是否在营业时间段内</returns>
        public bool IsInBusinessHours()
        {
            // 游戏设定的营业时间为8:00-24:00
            int currentHour = DateTime.Now.Hour;
            return currentHour >= 8 && currentHour < 24;
        }

        /// <summary>
        /// 获取今日营业时长（分钟）
        /// </summary>
        /// <returns>营业时长</returns>
        public float GetBusinessDuration()
        {
            if (!_isBusinessOpen)
            {
                return (float)(_businessEndTime - _businessStartTime).TotalMinutes;
            }
            else
            {
                return (float)(DateTime.Now - _businessStartTime).TotalMinutes;
            }
        }
        #endregion
    }
}