using UnityEngine;
using Core;
using System;

namespace Systems.BusinessSystem
{
    /// <summary>
    /// 摊位装饰数据结构
    /// </summary>
    [Serializable]
    public struct StallDecoration
    {
        public string DecorationId;
        public string DecorationName;
        public string DecorationType;
        public string Color;
        public float Price;
        public bool IsUnlocked;
    }

    /// <summary>
    /// 摊位升级事件
    /// </summary>
    public class StallUpgradedEvent : IEvent
    {
        public int OldLevel;
        public int NewLevel;
    }

    /// <summary>
    /// 摊位装饰改变事件
    /// </summary>
    public class StallDecorationChangedEvent : IEvent
    {
        public StallDecoration NewDecoration;
    }

    /// <summary>
    /// 摊位管理器
    /// 负责摊位管理和升级
    /// </summary>
    public class StallManager : MonoBehaviour
    {
        #region 单例模式
        private static StallManager _instance;
        public static StallManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject stallManagerObj = new GameObject("StallManager");
                    _instance = stallManagerObj.AddComponent<StallManager>();
                    DontDestroyOnLoad(stallManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 当前摊位等级
        /// </summary>
        private int _stallLevel = 1;
        public int StallLevel => _stallLevel;

        /// <summary>
        /// 摊位最大等级
        /// </summary>
        private const int MAX_STALL_LEVEL = 10;
        public int MaxStallLevel => MAX_STALL_LEVEL;

        /// <summary>
        /// 当前摊位装饰
        /// </summary>
        private StallDecoration _currentDecoration;
        public StallDecoration CurrentDecoration => _currentDecoration;

        /// <summary>
        /// 摊位容量（工作台空间）
        /// </summary>
        public int StallCapacity => CalculateStallCapacity();

        /// <summary>
        /// 摊位解锁的装饰列表
        /// </summary>
        private System.Collections.Generic.List<StallDecoration> _unlockedDecorations = new System.Collections.Generic.List<StallDecoration>();
        public System.Collections.Generic.List<StallDecoration> UnlockedDecorations => _unlockedDecorations;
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

            // 初始化摊位数据
            InitializeStallData();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化摊位数据
        /// </summary>
        private void InitializeStallData()
        {
            // 设置初始装饰
            _currentDecoration = new StallDecoration
            {
                DecorationId = "default",
                DecorationName = "默认装饰",
                DecorationType = "basic",
                Color = "blue",
                Price = 0f,
                IsUnlocked = true
            };

            // 添加初始装饰到解锁列表
            _unlockedDecorations.Add(_currentDecoration);

            Debug.Log("StallManager initialized with level 1, default decoration");
        }
        #endregion

        #region 摊位升级
        /// <summary>
        /// 升级摊位
        /// </summary>
        /// <returns>是否升级成功</returns>
        public bool UpgradeStall()
        {
            // 检查是否已达到最大等级
            if (_stallLevel >= MAX_STALL_LEVEL)
            {
                Debug.LogWarning("Stall is already at maximum level.");
                return false;
            }

            // 计算升级所需金币
            float upgradeCost = CalculateUpgradeCost(_stallLevel + 1);

            // 检查是否有足够的金币
            if (EconomySystem.Instance.CurrentBalance < upgradeCost)
            {
                Debug.LogWarning("Insufficient funds for stall upgrade.");
                return false;
            }

            // 扣除升级费用
            EconomySystem.Instance.SubtractBalance(upgradeCost);

            // 记录旧等级
            int oldLevel = _stallLevel;

            // 提升等级
            _stallLevel++;

            // 触发摊位升级事件
            EventManager.Instance.TriggerEvent(new StallUpgradedEvent
            {
                OldLevel = oldLevel,
                NewLevel = _stallLevel
            });

            Debug.Log(string.Format("Stall upgraded from level {0} to {1}, cost: {2:C2}", oldLevel, _stallLevel, upgradeCost));

            return true;
        }

        /// <summary>
        /// 计算升级所需金币
        /// </summary>
        /// <param name="targetLevel">目标等级</param>
        /// <returns>升级所需金币</returns>
        private float CalculateUpgradeCost(int targetLevel)
        {
            // 升级成本计算公式：基础成本 * 等级平方
            const float BASE_UPGRADE_COST = 100f;
            return BASE_UPGRADE_COST * Mathf.Pow(targetLevel, 2);
        }

        /// <summary>
        /// 计算当前摊位容量
        /// </summary>
        /// <returns>摊位容量</returns>
        private int CalculateStallCapacity()
        {
            // 基础容量 + 等级提升的容量
            const int BASE_CAPACITY = 4;
            return BASE_CAPACITY + (_stallLevel - 1) * 2;
        }
        #endregion

        #region 摊位外观定制
        /// <summary>
        /// 定制摊位外观
        /// </summary>
        /// <param name="decoration">装饰数据</param>
        /// <returns>是否定制成功</returns>
        public bool CustomizeStall(StallDecoration decoration)
        {
            // 检查装饰是否已解锁
            if (!decoration.IsUnlocked)
            {
                Debug.LogWarning(string.Format("Decoration {0} is not unlocked.", decoration.DecorationName));
                return false;
            }

            // 更新当前装饰
            _currentDecoration = decoration;

            // 触发装饰改变事件
            EventManager.Instance.TriggerEvent(new StallDecorationChangedEvent
            {
                NewDecoration = decoration
            });

            Debug.Log(string.Format("Stall decoration changed to {0}", decoration.DecorationName));

            return true;
        }

        /// <summary>
        /// 解锁新装饰
        /// </summary>
        /// <param name="decoration">装饰数据</param>
        /// <returns>是否解锁成功</returns>
        public bool UnlockDecoration(StallDecoration decoration)
        {
            // 检查是否已有足够金币
            if (EconomySystem.Instance.CurrentBalance < decoration.Price)
            {
                Debug.LogWarning("Insufficient funds to unlock decoration.");
                return false;
            }

            // 扣除解锁费用
            EconomySystem.Instance.SubtractBalance(decoration.Price);

            // 检查是否已解锁
            if (_unlockedDecorations.Exists(d => d.DecorationId == decoration.DecorationId))
            {
                Debug.LogWarning(string.Format("Decoration {0} is already unlocked.", decoration.DecorationName));
                return false;
            }

            // 解锁装饰
            decoration.IsUnlocked = true;
            _unlockedDecorations.Add(decoration);

            Debug.Log(string.Format("Decoration {0} unlocked, cost: {1:C2}", decoration.DecorationName, decoration.Price));

            return true;
        }
        #endregion

        #region 摊位属性
        /// <summary>
        /// 获取当前摊位等级的描述
        /// </summary>
        /// <returns>摊位等级描述</returns>
        public string GetStallLevelDescription()
        {
            switch (_stallLevel)
            {
                case 1:
                    return "小推车摊位 - 基础设施，适合初学者";
                case 2:
                    return "改良小推车 - 增加了工作台空间";
                case 3:
                    return "固定摊位 - 更加稳定的经营场所";
                case 4:
                    return "标准摊位 - 配备基础装饰";
                case 5:
                    return "升级摊位 - 更大的工作台和更好的装饰";
                case 6:
                    return "高级摊位 - 吸引更多顾客";
                case 7:
                    return "豪华摊位 - 提供优质服务";
                case 8:
                    return "美食摊位 - 专业设备和装饰";
                case 9:
                    return "星级摊位 - 知名美食地点";
                case 10:
                    return "美食帝国 - 街头美食的传奇";
                default:
                    return string.Format("摊位等级 {0}", _stallLevel);
            }
        }

        /// <summary>
        /// 检查是否可以升级
        /// </summary>
        /// <returns>是否可以升级</returns>
        public bool CanUpgrade()
        {
            if (_stallLevel >= MAX_STALL_LEVEL)
                return false;

            float upgradeCost = CalculateUpgradeCost(_stallLevel + 1);
            return EconomySystem.Instance.CurrentBalance >= upgradeCost;
        }
        #endregion
    }
}