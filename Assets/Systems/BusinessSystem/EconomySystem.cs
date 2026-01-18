using UnityEngine;
using Core;
using System;

namespace Systems.BusinessSystem
{
    /// <summary>
    /// 经济系统事件定义
    /// </summary>
    public class BalanceChangedEvent : IEvent
    {
        public float OldBalance;
        public float NewBalance;
    }

    public class DepositChangedEvent : IEvent
    {
        public float OldDeposit;
        public float NewDeposit;
    }

    public class IncomeAddedEvent : IEvent
    {
        public float Amount;
        public string Source;
    }

    public class ExpenseAddedEvent : IEvent
    {
        public float Amount;
        public string Reason;
    }

    /// <summary>
    /// 经济系统
    /// 负责金币管理、收支记录和存款系统
    /// </summary>
    public class EconomySystem : MonoBehaviour
    {
        #region 单例模式
        private static EconomySystem _instance;
        public static EconomySystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject economySystemObj = new GameObject("EconomySystem");
                    _instance = economySystemObj.AddComponent<EconomySystem>();
                    DontDestroyOnLoad(economySystemObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 当前金币余额
        /// </summary>
        private float _currentBalance = 1000f;
        public float CurrentBalance => _currentBalance;

        /// <summary>
        /// 存款金额
        /// </summary>
        private float _deposit = 0f;
        public float Deposit => _deposit;

        /// <summary>
        /// 存款利率（每日）
        /// </summary>
        private const float INTEREST_RATE = 0.005f; // 0.5%每日利息
        public float InterestRate => INTEREST_RATE;

        /// <summary>
        /// 总财富（余额+存款）
        /// </summary>
        public float TotalWealth => _currentBalance + _deposit;

        /// <summary>
        /// 每日固定维护成本
        /// </summary>
        private const float DAILY_MAINTENANCE_COST = 50f;
        public float DailyMaintenanceCost => DAILY_MAINTENANCE_COST;
        
        /// <summary>
        /// 今日总收入
        /// </summary>
        private float _todayTotalIncome = 0f;
        public float TodayTotalIncome => _todayTotalIncome;
        
        /// <summary>
        /// 今日总支出
        /// </summary>
        private float _todayTotalExpense = 0f;
        public float TodayTotalExpense => _todayTotalExpense;
        
        /// <summary>
        /// 收入类型
        /// </summary>
        public enum IncomeType
        {
            CustomerPayment,
            Interest,
            Bonus,
            Other
        }
        
        /// <summary>
        /// 支出类型
        /// </summary>
        public enum ExpenseType
        {
            Maintenance,
            IngredientPurchase,
            ToolUpgrade,
            StallUpgrade,
            DecorationPurchase,
            Other
        }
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

            // 注册事件监听
            RegisterEvents();

            Debug.Log("EconomySystem initialized with starting balance: " + _currentBalance);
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
            // 监听业务系统的收入和支出事件
            EventManager.Instance.RegisterEvent<Systems.CustomerSystem.CustomerPaidEvent>(OnCustomerPaid);
        }
        
        /// <summary>
        /// 取消事件监听
        /// </summary>
        private void UnregisterEvents()
        {
            EventManager.Instance.UnregisterEvent<Systems.CustomerSystem.CustomerPaidEvent>(OnCustomerPaid);
        }
        
        /// <summary>
        /// 处理顾客支付事件
        /// </summary>
        /// <param name="e">顾客支付事件</param>
        private void OnCustomerPaid(Systems.CustomerSystem.CustomerPaidEvent e)
        {
            // 添加收入到经济系统
            AddIncome(e.Amount, "顾客支付");
            
            // 通知业务系统添加收入
            BusinessManager.Instance.AddIncome(e.Amount);
        }
        #endregion

        #region 收入和支出管理
        /// <summary>
        /// 添加收入
        /// </summary>
        /// <param name="amount">收入金额</param>
        /// <param name="source">收入来源</param>
        /// <param name="incomeType">收入类型</param>
        public void AddIncome(float amount, string source = "Unknown", IncomeType incomeType = IncomeType.Other)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Income amount must be positive.");
                return;
            }

            float oldBalance = _currentBalance;
            _currentBalance += amount;
            
            // 更新今日总收入
            _todayTotalIncome += amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = oldBalance,
                NewBalance = _currentBalance
            });

            EventManager.Instance.TriggerEvent(new IncomeAddedEvent
            {
                Amount = amount,
                Source = source
            });

            Debug.Log(string.Format("Added income: {0:C2} from {1} ({2}), Current balance: {3:C2}", amount, source, incomeType, _currentBalance));
        }

        /// <summary>
        /// 添加支出
        /// </summary>
        /// <param name="amount">支出金额</param>
        /// <param name="reason">支出原因</param>
        /// <param name="expenseType">支出类型</param>
        public void AddExpense(float amount, string reason = "Unknown", ExpenseType expenseType = ExpenseType.Other)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Expense amount must be positive.");
                return;
            }

            if (_currentBalance < amount)
            {
                Debug.LogWarning(string.Format("Insufficient funds for expense: {0:C2} (Reason: {1}) Current balance: {2:C2}", amount, reason, _currentBalance));
                return;
            }

            float oldBalance = _currentBalance;
            _currentBalance -= amount;
            
            // 更新今日总支出
            _todayTotalExpense += amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = oldBalance,
                NewBalance = _currentBalance
            });

            EventManager.Instance.TriggerEvent(new ExpenseAddedEvent
            {
                Amount = amount,
                Reason = reason
            });

            Debug.Log(string.Format("Added expense: {0:C2} for {1} ({2}), Current balance: {3:C2}", amount, reason, expenseType, _currentBalance));
        }
        
        /// <summary>
        /// 重置每日总收入和支出
        /// </summary>
        public void ResetDailyTotals()
        {
            _todayTotalIncome = 0f;
            _todayTotalExpense = 0f;
            Debug.Log("Daily income and expense totals reset.");
        }
        
        /// <summary>
        /// 计算今日利润
        /// </summary>
        /// <returns>今日利润</returns>
        public float CalculateDailyProfit()
        {
            return _todayTotalIncome - _todayTotalExpense;
        }

        /// <summary>
        /// 增加金币余额
        /// </summary>
        /// <param name="amount">增加的金额</param>
        public void AddBalance(float amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Amount must be positive.");
                return;
            }

            float oldBalance = _currentBalance;
            _currentBalance += amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = oldBalance,
                NewBalance = _currentBalance
            });
        }

        /// <summary>
        /// 减少金币余额
        /// </summary>
        /// <param name="amount">减少的金额</param>
        /// <returns>是否减少成功</returns>
        public bool SubtractBalance(float amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Amount must be positive.");
                return false;
            }

            if (_currentBalance < amount)
            {
                Debug.LogWarning("Insufficient funds.");
                return false;
            }

            float oldBalance = _currentBalance;
            _currentBalance -= amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = oldBalance,
                NewBalance = _currentBalance
            });

            return true;
        }
        #endregion

        #region 存款系统
        /// <summary>
        /// 存款
        /// </summary>
        /// <param name="amount">存款金额</param>
        /// <returns>是否存款成功</returns>
        public bool AddDeposit(float amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Deposit amount must be positive.");
                return false;
            }

            if (_currentBalance < amount)
            {
                Debug.LogWarning("Insufficient funds for deposit.");
                return false;
            }

            // 从余额中扣除存款金额
            _currentBalance -= amount;

            float oldDeposit = _deposit;
            _deposit += amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = _currentBalance + amount,
                NewBalance = _currentBalance
            });

            EventManager.Instance.TriggerEvent(new DepositChangedEvent
            {
                OldDeposit = oldDeposit,
                NewDeposit = _deposit
            });

            Debug.Log(string.Format("Deposited: {0:C2}, Current deposit: {1:C2}, Remaining balance: {2:C2}", amount, _deposit, _currentBalance));

            return true;
        }

        /// <summary>
        /// 取款
        /// </summary>
        /// <param name="amount">取款金额</param>
        /// <returns>是否取款成功</returns>
        public bool WithdrawDeposit(float amount)
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Withdrawal amount must be positive.");
                return false;
            }

            if (_deposit < amount)
            {
                Debug.LogWarning("Insufficient funds in deposit.");
                return false;
            }

            // 从存款中扣除取款金额
            _deposit -= amount;

            float oldBalance = _currentBalance;
            _currentBalance += amount;

            // 触发事件
            EventManager.Instance.TriggerEvent(new BalanceChangedEvent
            {
                OldBalance = oldBalance,
                NewBalance = _currentBalance
            });

            EventManager.Instance.TriggerEvent(new DepositChangedEvent
            {
                OldDeposit = _deposit + amount,
                NewDeposit = _deposit
            });

            Debug.Log(string.Format("Withdrew: {0:C2}, Remaining deposit: {1:C2}, Current balance: {2:C2}", amount, _deposit, _currentBalance));

            return true;
        }

        /// <summary>
        /// 计算存款利息
        /// </summary>
        /// <returns>计算的利息金额</returns>
        public float CalculateInterest()
        {
            float interest = _deposit * INTEREST_RATE;
            return interest;
        }

        /// <summary>
        /// 结算存款利息
        /// </summary>
        public void SettleInterest()
        {
            float interest = CalculateInterest();
            if (interest > 0)
            {
                _deposit += interest;
                Debug.Log(string.Format("Interest earned: {0:C2}, New deposit: {1:C2}", interest, _deposit));
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 检查是否有足够的金币
        /// </summary>
        /// <param name="amount">需要的金额</param>
        /// <returns>是否有足够的金币</returns>
        public bool HasEnoughBalance(float amount)
        {
            return _currentBalance >= amount;
        }

        /// <summary>
        /// 获取总财富
        /// </summary>
        /// <returns>总财富（余额+存款）</returns>
        public float GetTotalWealth()
        {
            return TotalWealth;
        }

        /// <summary>
        /// 支付每日维护成本
        /// </summary>
        /// <returns>是否支付成功</returns>
        public bool PayDailyMaintenance()
        {
            return SubtractBalance(DAILY_MAINTENANCE_COST);
        }
        
        /// <summary>
        /// 重置经济系统（仅用于测试）
        /// </summary>
        public void ResetEconomy()
        {
            _currentBalance = 1000f;
            _deposit = 0f;
            ResetDailyTotals();
            Debug.Log("Economy system reset.");
        }
        
        /// <summary>
        /// 开始新的一天
        /// </summary>
        public void StartNewDay()
        {
            // 重置每日总收入和支出
            ResetDailyTotals();
            
            Debug.Log("New day started in economy system.");
        }


        #endregion
    }
}