using System;
using System.Collections.Generic;
using UnityEngine;
using Core;

namespace Data
{
    /// <summary>
    /// 玩家数据变化事件
    /// </summary>
    public class PlayerDataChangedEvent : IEvent
    {
        /// <summary>
        /// 变化类型
        /// </summary>
        public string ChangeType;

        /// <summary>
        /// 旧值
        /// </summary>
        public object OldValue;

        /// <summary>
        /// 新值
        /// </summary>
        public object NewValue;
    }

    /// <summary>
    /// 玩家数据管理器
    /// 管理玩家的金币、等级、库存等数据
    /// </summary>
    public class PlayerDataManager : MonoBehaviour
    {
        #region 单例模式
        private static PlayerDataManager _instance;
        public static PlayerDataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject playerDataManagerObj = new GameObject("PlayerDataManager");
                    _instance = playerDataManagerObj.AddComponent<PlayerDataManager>();
                    DontDestroyOnLoad(playerDataManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 内部类
        /// <summary>
        /// 玩家物品数据
        /// </summary>
        [Serializable]
        private class PlayerItem
        {
            /// <summary>
            /// 物品ID
            /// </summary>
            public string ItemId;

            /// <summary>
            /// 物品数量
            /// </summary>
            public int Quantity;

            /// <summary>
            /// 物品品质
            /// </summary>
            public int Quality;
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 玩家金币
        /// </summary>
        private int _gold;
        public int Gold
        {
            get { return _gold; }
            set
            {
                int oldValue = _gold;
                _gold = Mathf.Max(0, value);
                
                // 触发金币变化事件
                EventManager.Instance.TriggerEvent(new PlayerDataChangedEvent
                {
                    ChangeType = "Gold",
                    OldValue = oldValue,
                    NewValue = _gold
                });
            }
        }

        /// <summary>
        /// 玩家等级
        /// </summary>
        private int _level = 1;
        public int Level
        {
            get { return _level; }
            private set
            {
                int oldValue = _level;
                _level = Mathf.Max(1, value);
                
                // 触发等级变化事件
                EventManager.Instance.TriggerEvent(new PlayerDataChangedEvent
                {
                    ChangeType = "Level",
                    OldValue = oldValue,
                    NewValue = _level
                });
            }
        }

        /// <summary>
        /// 玩家当前经验
        /// </summary>
        private int _currentExperience;
        public int CurrentExperience
        {
            get { return _currentExperience; }
            private set
            {
                int oldValue = _currentExperience;
                _currentExperience = Mathf.Max(0, value);
                
                // 检查是否升级
                CheckLevelUp();
                
                // 触发经验变化事件
                EventManager.Instance.TriggerEvent(new PlayerDataChangedEvent
                {
                    ChangeType = "Experience",
                    OldValue = oldValue,
                    NewValue = _currentExperience
                });
            }
        }

        /// <summary>
        /// 玩家所需经验
        /// </summary>
        public int RequiredExperience
        {
            get { return CalculateRequiredExperience(_level); }
        }

        /// <summary>
        /// 玩家物品库存
        /// Key: 物品ID
        /// Value: 物品数据
        /// </summary>
        private Dictionary<string, PlayerItem> _inventory = new Dictionary<string, PlayerItem>();

        /// <summary>
        /// 最大库存容量
        /// </summary>
        public int MaxInventoryCapacity { get; set; } = 100;

        /// <summary>
        /// 当前库存物品数量
        /// </summary>
        public int CurrentInventoryCount
        {
            get { return _inventory.Count; }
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

            // 初始化默认数据
            InitializeDefaultData();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化默认数据
        /// </summary>
        public void InitializeDefaultData()
        {
            // 设置初始金币
            Gold = 1000;
            
            // 设置初始经验和等级
            SetLevel(1);
            SetExperience(0);
            
            // 清空库存
            _inventory.Clear();
            
            Debug.Log("Initialized default player data");
        }
        #endregion

        #region 金币管理
        /// <summary>
        /// 增加金币
        /// </summary>
        /// <param name="amount">增加数量</param>
        public void AddGold(int amount)
        {
            if (amount > 0)
            {
                Gold += amount;
                Debug.Log($"Added {amount} gold. Current gold: {Gold}");
            }
        }
        
        /// <summary>
        /// 减少金币
        /// </summary>
        /// <param name="amount">减少数量</param>
        /// <returns>是否减少成功</returns>
        public bool RemoveGold(int amount)
        {
            if (amount > 0 && _gold >= amount)
            {
                Gold -= amount;
                Debug.Log($"Removed {amount} gold. Current gold: {Gold}");
                return true;
            }
            return false;
        }
        #endregion

        #region 经验和等级管理
        /// <summary>
        /// 增加经验
        /// </summary>
        /// <param name="amount">增加数量</param>
        public void AddExperience(int amount)
        {
            if (amount > 0)
            {
                CurrentExperience += amount;
                Debug.Log($"Added {amount} experience. Current: {CurrentExperience}/{RequiredExperience}");
            }
        }
        
        /// <summary>
        /// 直接设置等级（用于存档加载）
        /// </summary>
        /// <param name="level">要设置的等级</param>
        public void SetLevel(int level)
        {
            if (level > 0)
            {
                _level = level;
                Debug.Log($"Level set to: {_level}");
            }
        }
        
        /// <summary>
        /// 直接设置经验值（用于存档加载）
        /// </summary>
        /// <param name="experience">要设置的经验值</param>
        public void SetExperience(int experience)
        {
            if (experience >= 0)
            {
                _currentExperience = experience;
                Debug.Log($"Experience set to: {_currentExperience}");
            }
        }
        
        /// <summary>
        /// 计算升级所需经验
        /// </summary>
        /// <param name="level">当前等级</param>
        /// <returns>升级所需经验</returns>
        private int CalculateRequiredExperience(int level)
        {
            // 经验公式：baseExperience * level^1.5
            const int baseExperience = 100;
            return Mathf.RoundToInt(baseExperience * Mathf.Pow(level, 1.5f));
        }
        
        /// <summary>
        /// 检查是否升级
        /// </summary>
        private void CheckLevelUp()
        {
            while (CurrentExperience >= RequiredExperience)
            {
                // 减去当前等级所需经验
                CurrentExperience -= RequiredExperience;
                
                // 升级
                Level++;
                
                Debug.Log($"Level up! New level: {Level}");
            }
        }
        #endregion

        #region 库存管理
        /// <summary>
        /// 添加物品到库存
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <param name="quantity">物品数量</param>
        /// <param name="quality">物品品质</param>
        /// <returns>是否添加成功</returns>
        public bool AddItem(string itemId, int quantity, int quality)
        {
            if (quantity <= 0 || string.IsNullOrEmpty(itemId))
                return false;
            
            // 检查库存容量
            if (_inventory.Count >= MaxInventoryCapacity && !_inventory.ContainsKey(itemId))
            {
                Debug.LogWarning("Inventory is full");
                return false;
            }
            
            if (_inventory.ContainsKey(itemId))
            {
                // 更新现有物品
                _inventory[itemId].Quantity += quantity;
            }
            else
            {
                // 添加新物品
                _inventory.Add(itemId, new PlayerItem
                {
                    ItemId = itemId,
                    Quantity = quantity,
                    Quality = quality
                });
            }
            
            // 触发库存变化事件
            EventManager.Instance.TriggerEvent(new PlayerDataChangedEvent
            {
                ChangeType = "Inventory",
                OldValue = null,
                NewValue = new { ItemId = itemId, Quantity = quantity, Quality = quality }
            });
            
            Debug.Log($"Added {quantity}x {itemId} (Quality: {quality}) to inventory");
            return true;
        }
        
        /// <summary>
        /// 从库存中移除物品
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <param name="quantity">物品数量</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveItem(string itemId, int quantity)
        {
            if (quantity <= 0 || string.IsNullOrEmpty(itemId) || !_inventory.ContainsKey(itemId))
                return false;
            
            PlayerItem item = _inventory[itemId];
            if (item.Quantity < quantity)
                return false;
            
            item.Quantity -= quantity;
            
            // 如果数量为0，从字典中移除
            if (item.Quantity <= 0)
            {
                _inventory.Remove(itemId);
            }
            
            // 触发库存变化事件
            EventManager.Instance.TriggerEvent(new PlayerDataChangedEvent
            {
                ChangeType = "Inventory",
                OldValue = new { ItemId = itemId, Quantity = quantity },
                NewValue = null
            });
            
            Debug.Log($"Removed {quantity}x {itemId} from inventory");
            return true;
        }
        
        /// <summary>
        /// 检查库存中是否有指定物品
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <param name="quantity">所需数量</param>
        /// <returns>是否有足够数量的物品</returns>
        public bool HasItem(string itemId, int quantity = 1)
        {
            return _inventory.ContainsKey(itemId) && _inventory[itemId].Quantity >= quantity;
        }
        
        /// <summary>
        /// 获取库存中物品的数量
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <returns>物品数量</returns>
        public int GetItemQuantity(string itemId)
        {
            return _inventory.ContainsKey(itemId) ? _inventory[itemId].Quantity : 0;
        }
        
        /// <summary>
        /// 获取库存中物品的品质
        /// </summary>
        /// <param name="itemId">物品ID</param>
        /// <returns>物品品质</returns>
        public int GetItemQuality(string itemId)
        {
            return _inventory.ContainsKey(itemId) ? _inventory[itemId].Quality : 0;
        }
        #endregion
    }
}