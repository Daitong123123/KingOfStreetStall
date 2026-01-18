using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;
using Systems.IngredientSystem;

namespace Systems.ToolSystem
{
    /// <summary>
    /// 厨具状态枚举
    /// </summary>
    public enum ToolState
    {
        Idle,           // 空闲
        InUse,          // 使用中
        Cleaning,       // 清洁中
        Broken,         // 损坏
        Upgrading       // 升级中
    }

    /// <summary>
    /// 厨具类
    /// 表示游戏中的厨具对象，包含属性、状态和行为
    /// </summary>
    public class Tool : MonoBehaviour, Systems.DragControlSystem.IDraggable
    {
        #region 公共参数
        /// <summary>
        /// 厨具ID（通过Inspector设置，用于加载对应的配置文件）
        /// </summary>
        [Header("厨具配置")]
        [SerializeField] public string ToolId = "Grill"; // 默认设置为烤架
        
        /// <summary>
        /// 初始等级
        /// </summary>
        [SerializeField] public int InitialLevel = 1;
        #endregion

        #region 字段和属性
        /// <summary>
        /// 厨具配置
        /// </summary>
        private ToolConfig _config;
        public ToolConfig Config { get { return _config; } }
        
        #region IDraggable接口实现
        /// <summary>
        /// 变换组件
        /// </summary>
        public Transform Transform { get { return transform; } }
        
        /// <summary>
        /// 是否可以拖拽
        /// </summary>
        public bool CanDrag { get { return true; } }
        
        /// <summary>
        /// 拖拽层级
        /// </summary>
        public int DragLayer { get { return 0; } }
        
        /// <summary>
        /// 原始位置
        /// </summary>
        private Vector3 OriginalPosition { get; set; }
        #endregion

        /// <summary>
        /// 当前状态
        /// </summary>
        private ToolState _currentState = ToolState.Idle;
        public ToolState CurrentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState != value)
                {
                    ToolState oldState = _currentState;
                    _currentState = value;
                    
                    // 触发状态变化事件
                    EventManager.Instance.TriggerEvent(new ToolStateChangedEvent
                    {
                        Tool = this,
                        OldState = oldState,
                        NewState = _currentState
                    });
                    
                    Debug.Log($"Tool {ToolId} state changed: {oldState} -> {_currentState}");
                }
            }
        }

        /// <summary>
        /// 当前等级
        /// </summary>
        private int _currentLevel = 1;
        public int CurrentLevel
        {
            get { return _currentLevel; }
            set
            {
                if (_currentLevel != value)
                {
                    int oldLevel = _currentLevel;
                    _currentLevel = Mathf.Clamp(value, 1, _config != null ? _config.MaxLevel : 5);
                    
                    // 触发等级变化事件
                    EventManager.Instance.TriggerEvent(new ToolLevelChangedEvent
                    {
                        Tool = this,
                        OldLevel = oldLevel,
                        NewLevel = _currentLevel
                    });
                    
                    Debug.Log($"Tool {ToolId} level changed: {oldLevel} -> {_currentLevel}");
                }
            }
        }

        /// <summary>
        /// 耐久度上限
        /// </summary>
        private float _maxDurability = 100f;
        public float MaxDurability
        {
            get { return _maxDurability; }
            private set
            {
                _maxDurability = Mathf.Max(value, 100f); // 最低100
            }
        }
        
        /// <summary>
        /// 耐久度（0-耐久度上限）
        /// </summary>
        private float _durability = 100f;
        public float Durability
        {
            get { return _durability; }
            set
            {
                float oldValue = _durability;
                _durability = Mathf.Clamp(value, 0f, _maxDurability);
                
                // 检查是否损坏
                if (_durability <= 0 && CurrentState != ToolState.Broken)
                {
                    CurrentState = ToolState.Broken;
                }
                
                // 触发耐久度变化事件
                EventManager.Instance.TriggerEvent(new ToolDurabilityChangedEvent
                {
                    Tool = this,
                    OldValue = oldValue,
                    NewValue = _durability
                });
            }
        }

        /// <summary>
        /// 当前效率百分比
        /// </summary>
        public float CurrentEfficiency
        {
            get
            {
                float baseEfficiency = 100f;
                
                // 基础效率计算
                if (_config == null)
                {
                    // 对于mock工具，效率随等级提升
                    baseEfficiency = 100f + (_currentLevel - 1) * 10f; // 每级提升10%
                }
                else
                {
                    // 效率计算公式：基础效率 + (等级-1) * 每级提升的效率
                    baseEfficiency = 100f + (_currentLevel - 1) * _config.EfficiencyPerLevel;
                }
                
                // 耐久度对效率的影响
                // 耐久度低于50%时，效率开始降低；耐久度越低，效率降低越多
                float durabilityFactor = 1.0f;
                if (Durability < 50f)
                {
                    durabilityFactor = 0.5f + (Durability / 100f);
                    durabilityFactor = Mathf.Clamp(durabilityFactor, 0.5f, 1.0f);
                }
                
                // 工具状态对效率的影响
                float stateFactor = 1.0f;
                if (CurrentState == ToolState.Broken)
                {
                    stateFactor = 0.0f; // 损坏的工具效率为0
                }
                
                // 最终效率
                float finalEfficiency = baseEfficiency * durabilityFactor * stateFactor;
                
                Debug.Log($"Tool {ToolId} efficiency breakdown - Base: {baseEfficiency}, Durability: {durabilityFactor}, State: {stateFactor}, Final: {finalEfficiency}");
                
                return finalEfficiency;
            }
        }

        /// <summary>
        /// 当前处理的食材
        /// </summary>
        private Ingredient _currentIngredient;
        public Ingredient CurrentIngredient { get { return _currentIngredient; } }

        /// <summary>
        /// 兼容的食材类型列表
        /// </summary>
        public List<string> CompatibleIngredientTypes { get; private set; }

        /// <summary>
        /// 可用的烹饪方式列表
        /// </summary>
        public List<string> AvailableCookingMethods { get; private set; }
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            CompatibleIngredientTypes = new List<string>();
            AvailableCookingMethods = new List<string>();
        }
        
        private void Start()
        {
            // 自动初始化厨具
            Initialize(ToolId);
        }
        
        private void Update()
        {
            // 处理厨具状态更新
            UpdateToolState();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化厨具
        /// </summary>
        /// <param name="toolId">厨具ID</param>
        public void Initialize(string toolId)
        {
            ToolId = toolId;
            
            // 加载配置
            _config = ConfigManager.Instance.GetToolConfig(toolId);
            
            if (_config != null)
            {
                // 设置初始等级，优先使用Inspector设置的值
                _currentLevel = InitialLevel;
                if (_currentLevel < 1)
                {
                    _currentLevel = _config.InitialLevel;
                }
                
                // 初始化兼容的食材类型和烹饪方式
                if (_config.CompatibleIngredientTypes != null)
                {
                    // 将枚举列表转换为字符串列表
                    foreach (var ingredientType in _config.CompatibleIngredientTypes)
                    {
                        CompatibleIngredientTypes.Add(ingredientType.ToString());
                    }
                }
                
                if (_config.AvailableCookingMethods != null)
                {
                    // 将枚举列表转换为字符串列表
                    foreach (var cookingMethod in _config.AvailableCookingMethods)
                    {
                        AvailableCookingMethods.Add(cookingMethod.ToString());
                    }
                }
            }
            else
            {
                Debug.LogError($"Tool config not found for: {toolId}");
            }
            
            Debug.Log($"Tool initialized: {toolId}, Level: {_currentLevel}");
        }
        #endregion

        #region 状态管理
        /// <summary>
        /// 更新厨具状态
        /// </summary>
        private void UpdateToolState()
        {
            // 这里可以添加状态更新逻辑
            // 比如处理烹饪时间、清洁时间等
        }
        
        /// <summary>
        /// 开始使用厨具
        /// </summary>
        /// <param name="ingredient">要处理的食材</param>
        /// <returns>是否成功开始使用</returns>
        public bool StartUsing(Ingredient ingredient)
        {
            if (CurrentState != ToolState.Idle || ingredient == null)
                return false;
            
            // 检查食材是否兼容
            if (!IsCompatibleWithIngredient(ingredient))
            {
                Debug.LogWarning($"Ingredient {ingredient.IngredientId} is not compatible with {ToolId}");
                return false;
            }
            
            // 设置当前食材
            _currentIngredient = ingredient;
            
            // 更新状态为使用中
            CurrentState = ToolState.InUse;
            
            // 触发使用开始事件
            EventManager.Instance.TriggerEvent(new ToolUseStartedEvent
            {
                Tool = this,
                Ingredient = ingredient
            });
            
            Debug.Log($"Tool {ToolId} started using ingredient: {ingredient.IngredientId}");
            return true;
        }
        
        /// <summary>
        /// 停止使用厨具
        /// </summary>
        public void StopUsing()
        {
            if (CurrentState != ToolState.InUse)
                return;
            
            // 触发使用停止事件
            EventManager.Instance.TriggerEvent(new ToolUseStoppedEvent
            {
                Tool = this,
                Ingredient = _currentIngredient
            });
            
            // 重置当前食材
            _currentIngredient = null;
            
            // 更新状态为空闲
            CurrentState = ToolState.Idle;
            
            Debug.Log($"Tool {ToolId} stopped using");
        }
        
        /// <summary>
        /// 清洁厨具
        /// </summary>
        public void Clean()
        {
            if (CurrentState != ToolState.Idle && CurrentState != ToolState.Broken)
                return;
            
            CurrentState = ToolState.Cleaning;
            
            // 这里可以添加清洁逻辑，比如延迟一段时间后恢复空闲状态
            // 实际游戏中可能需要使用协程或时间系统
            
            // 模拟清洁过程
            Invoke(nameof(OnCleaningComplete), 2f);
            
            Debug.Log($"Tool {ToolId} started cleaning");
        }
        
        /// <summary>
        /// 清洁完成
        /// </summary>
        private void OnCleaningComplete()
        {
            Durability = 100f; // 清洁恢复耐久度
            CurrentState = ToolState.Idle;
            
            Debug.Log($"Tool {ToolId} cleaning complete");
        }
        
        /// <summary>
        /// 升级厨具
        /// </summary>
        public bool Upgrade()
        {
            if (CurrentState != ToolState.Idle || (_config != null && CurrentLevel >= _config.MaxLevel))
                return false;
            
            // 计算升级所需金币
            float upgradeCost = CalculateUpgradeCost();
            
            // 检查是否有足够的金币
            if (!Systems.BusinessSystem.EconomySystem.Instance.HasEnoughBalance(upgradeCost))
            {
                Debug.LogWarning($"Insufficient balance for upgrading {ToolId}. Required: {upgradeCost}, Available: {Systems.BusinessSystem.EconomySystem.Instance.CurrentBalance}");
                return false;
            }
            
            // 消耗金币
            if (!Systems.BusinessSystem.EconomySystem.Instance.SubtractBalance(upgradeCost))
            {
                Debug.LogError($"Failed to deduct balance for upgrading {ToolId}");
                return false;
            }
            
            // 记录支出
            Systems.BusinessSystem.EconomySystem.Instance.AddExpense(upgradeCost, $"Upgrade {ToolId} to level {CurrentLevel + 1}");
            
            CurrentState = ToolState.Upgrading;
            
            // 这里可以添加升级逻辑，比如消耗资源、延迟升级完成
            // 实际游戏中可能需要使用协程或时间系统
            
            // 模拟升级过程
            Invoke(nameof(OnUpgradeComplete), 3f);
            
            Debug.Log($"Tool {ToolId} started upgrading. Cost: {upgradeCost}金币");
            return true;
        }
        
        /// <summary>
        /// 计算升级所需金币
        /// </summary>
        /// <returns>升级所需金币</returns>
        private float CalculateUpgradeCost()
        {
            // 基础升级成本
            float baseCost = 100f;
            
            // 每级升级成本增加50%
            float cost = baseCost * Mathf.Pow(1.5f, CurrentLevel - 1);
            
            // 对于不同类型的工具，可以根据ToolId调整成本
            switch (ToolId.ToLower())
            {
                case "grill":
                case "wok":
                    cost *= 1.2f; // 高级工具升级成本更高
                    break;
                case "cuttingboard":
                case "plate":
                    cost *= 0.8f; // 基础工具升级成本较低
                    break;
            }
            
            // 取整
            cost = Mathf.Round(cost);
            
            return cost;
        }
        
        /// <summary>
        /// 升级完成
        /// </summary>
        private void OnUpgradeComplete()
        {
            CurrentLevel++;
            
            // 升级效果：增加耐久度上限（每级增加10%）
            float oldMaxDurability = _maxDurability;
            MaxDurability *= 1.1f;
            
            // 升级效果：恢复满耐久度
            Durability = MaxDurability;
            
            // 可以添加更多升级效果，比如：
            // - 解锁新的烹饪方式
            // - 增加兼容的食材类型
            // - 减少清洁时间
            // - 提高烹饪质量加成
            
            CurrentState = ToolState.Idle;
            
            Debug.Log($"Tool {ToolId} upgraded to level {CurrentLevel}. MaxDurability increased from {oldMaxDurability} to {MaxDurability}");
        }
        #endregion

        #region 交互方法
        /// <summary>
        /// 处理食材
        /// </summary>
        /// <param name="ingredient">要处理的食材</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>处理后的食材</returns>
        public Ingredient ProcessIngredient(Ingredient ingredient, string cookingMethod)
        {
            if (ingredient == null || !StartUsing(ingredient))
                return null;
            
            // 检查烹饪方式是否可用
            if (!AvailableCookingMethods.Contains(cookingMethod))
            {
                Debug.LogWarning($"Cooking method {cookingMethod} is not available for {ToolId}");
                StopUsing();
                return null;
            }
            
            // 计算耐久度消耗
            float durabilityCost = CalculateDurabilityCost(cookingMethod);
            Durability -= durabilityCost;
            
            // 根据烹饪方式处理食材
            switch (cookingMethod)
            {
                case "Cut":
                    ingredient.Cut();
                    break;
                case "Cook":
                    ingredient.Cook();
                    break;
                case "Fry":
                    ingredient.Fry();
                    break;
                case "Boil":
                    ingredient.Boil();
                    break;
                case "Grill":
                    ingredient.Grill();
                    break;
                case "Mix":
                    ingredient.Mix();
                    break;
                default:
                    Debug.LogWarning($"Unknown cooking method: {cookingMethod}");
                    break;
            }
            
            // 应用效率加成
            ApplyEfficiencyBonus(ingredient);
            
            // 停止使用厨具
            StopUsing();
            
            return ingredient;
        }
        
        /// <summary>
        /// 计算耐久度消耗
        /// </summary>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>耐久度消耗值</returns>
        private float CalculateDurabilityCost(string cookingMethod)
        {
            // 基础消耗值
            float baseCost = 5f;
            
            // 根据烹饪方式调整消耗
            switch (cookingMethod)
            {
                case "Cut":
                    baseCost = 3f; // 切割消耗较少
                    break;
                case "Cook":
                    baseCost = 5f; // 烹饪消耗中等
                    break;
                case "Fry":
                    baseCost = 7f; // 油炸消耗较多
                    break;
                case "Boil":
                    baseCost = 4f; // 煮制消耗较少
                    break;
                case "Grill":
                    baseCost = 6f; // 烤制消耗中等
                    break;
                case "Mix":
                    baseCost = 2f; // 混合消耗最少
                    break;
            }
            
            // 工具等级影响消耗（等级越高，消耗越少）
            float levelFactor = 1.0f - ((CurrentLevel - 1) * 0.1f);
            levelFactor = Mathf.Clamp(levelFactor, 0.5f, 1.0f);
            
            // 最终消耗
            float finalCost = baseCost * levelFactor;
            
            Debug.Log($"Tool {ToolId} (Level {CurrentLevel}) durability cost for {cookingMethod}: {finalCost}");
            
            return finalCost;
        }
        
        /// <summary>
        /// 应用效率加成
        /// </summary>
        /// <param name="ingredient">食材</param>
        private void ApplyEfficiencyBonus(Ingredient ingredient)
        {
            // 这里可以添加效率加成逻辑
            // 比如根据厨具等级提升食材品质或减少烹饪时间
            float bonus = CurrentEfficiency / 100f;
            Debug.Log($"Applying efficiency bonus {bonus}x to ingredient {ingredient.IngredientId}");
        }
        
        /// <summary>
        /// 检查是否兼容指定食材
        /// </summary>
        /// <param name="ingredient">要检查的食材</param>
        /// <returns>是否兼容</returns>
        public bool IsCompatibleWithIngredient(Ingredient ingredient)
        {
            if (ingredient == null)
                return false;
            
            // 处理配置为null的情况（模拟食材或工具）
            if (_config == null || ingredient.Config == null)
            {
                // 如果工具是模拟对象（_config == null），则默认兼容所有食材
                // 或者工具支持"All"类型
                return _config == null || CompatibleIngredientTypes.Contains("All");
            }
            
            // 正常情况：检查食材类型是否兼容
            return CompatibleIngredientTypes.Contains(ingredient.Config.IngredientType.ToString());
        }
        
        /// <summary>
        /// 检查是否支持指定烹饪方式
        /// </summary>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>是否支持</returns>
        public bool SupportsCookingMethod(string cookingMethod)
        {
            return AvailableCookingMethods.Contains(cookingMethod);
        }
        
        #region IDraggable接口实现方法
        /// <summary>
        /// 开始拖拽
        /// </summary>
        /// <param name="startPosition">开始位置</param>
        public void OnBeginDrag(Vector2 startPosition)
        {
            // 记录原始位置
            OriginalPosition = transform.position;
            
            Debug.Log($"Started dragging tool: {ToolId}");
        }
        
        /// <summary>
        /// 拖拽中
        /// </summary>
        /// <param name="currentPosition">当前输入位置</param>
        /// <param name="newTransformPosition">新的变换位置</param>
        /// <param name="dragOffset">拖拽偏移量</param>
        public void OnDrag(Vector2 currentPosition, Vector3 newTransformPosition, Vector3 dragOffset)
        {
            // 应用拖拽位置
            transform.position = newTransformPosition;
        }
        
        /// <summary>
        /// 结束拖拽
        /// </summary>
        /// <param name="endPosition">结束位置</param>
        /// <param name="finalTransformPosition">最终变换位置</param>
        /// <param name="wasSuccessful">是否成功拖拽</param>
        public void OnEndDrag(Vector2 endPosition, Vector3 finalTransformPosition, bool wasSuccessful)
        {
            // 如果拖拽不成功，回到原始位置
            if (!wasSuccessful)
            {
                transform.position = OriginalPosition;
            }
            
            Debug.Log($"Ended dragging tool: {ToolId}, Was successful: {wasSuccessful}");
        }
        #endregion
        #endregion
    }
    
    #region 具体厨具类
    /// <summary>
    /// 砧板类
    /// </summary>
    public class CuttingBoard : Tool
    {
        // 砧板特有的功能可以在这里添加
    }
    
    /// <summary>
    /// 锅类
    /// </summary>
    public class Wok : Tool
    {
        // 锅特有的功能可以在这里添加
    }
    
    /// <summary>
    /// 炸锅类
    /// </summary>
    public class DeepFryer : Tool
    {
        // 炸锅特有的功能可以在这里添加
    }
    
    /// <summary>
    /// 搅拌机类
    /// </summary>
    public class Blender : Tool
    {
        // 搅拌机特有的功能可以在这里添加
    }
    
    /// <summary>
    /// 烤架类
    /// </summary>
    public class Grill : Tool
    {
        // 烤架特有的功能可以在这里添加
    }
    
    /// <summary>
    /// 盘子类
    /// </summary>
    public class Plate : Tool
    {
        // 盘子特有的功能可以在这里添加
    }
    #endregion
    
    #region 厨具相关事件
    /// <summary>
    /// 厨具状态变化事件
    /// </summary>
    public class ToolStateChangedEvent : IEvent
    {
        public Tool Tool;
        public ToolState OldState;
        public ToolState NewState;
    }
    
    /// <summary>
    /// 厨具等级变化事件
    /// </summary>
    public class ToolLevelChangedEvent : IEvent
    {
        public Tool Tool;
        public int OldLevel;
        public int NewLevel;
    }
    
    /// <summary>
    /// 厨具耐久度变化事件
    /// </summary>
    public class ToolDurabilityChangedEvent : IEvent
    {
        public Tool Tool;
        public float OldValue;
        public float NewValue;
    }
    
    /// <summary>
    /// 厨具使用开始事件
    /// </summary>
    public class ToolUseStartedEvent : IEvent
    {
        public Tool Tool;
        public Ingredient Ingredient;
    }
    
    /// <summary>
    /// 厨具使用停止事件
    /// </summary>
    public class ToolUseStoppedEvent : IEvent
    {
        public Tool Tool;
        public Ingredient Ingredient;
    }
    
    /// <summary>
    /// 厨具创建事件
    /// </summary>
    public class ToolCreatedEvent : IEvent
    {
        public Tool Tool;
    }
    
    /// <summary>
    /// 厨具移除事件
    /// </summary>
    public class ToolRemovedEvent : IEvent
    {
        public Tool Tool;
    }
    #endregion
}