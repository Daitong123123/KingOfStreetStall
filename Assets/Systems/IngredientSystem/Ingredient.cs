using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;

namespace Systems.IngredientSystem
{


    /// <summary>
    /// 食材类
    /// 表示游戏中的食材对象，包含属性、状态和行为
    /// </summary>
    public class Ingredient : MonoBehaviour, Systems.DragControlSystem.IDraggable
    {
        #region 公共参数
        /// <summary>
        /// 食材ID（通过Inspector设置，用于加载对应的配置文件）
        /// </summary>
        [Header("食材配置")]
        [SerializeField] public string IngredientId = "Tomato"; // 默认设置为番茄
        
        /// <summary>
        /// 初始品质（1-5），通过Inspector设置
        /// </summary>
        [SerializeField] private int _initialQuality = 3;
        #endregion

        #region 字段和属性
        /// <summary>
        /// 食材配置
        /// </summary>
        private IngredientConfig _config;
        public IngredientConfig Config { get { return _config; } }
        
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
        private Data.IngredientState _currentState = Data.IngredientState.Raw;
        public Data.IngredientState CurrentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState != value)
                {
                    Data.IngredientState oldState = _currentState;
                    _currentState = value;
                    
                    // 触发状态变化事件
                    EventManager.Instance.TriggerEvent(new IngredientStateChangedEvent
                    {
                        Ingredient = this,
                        OldState = oldState,
                        NewState = _currentState
                    });
                    
                    Debug.Log($"Ingredient {IngredientId} state changed: {oldState} -> {_currentState}");
                }
            }
        }

        /// <summary>
        /// 新鲜度（0-100）
        /// </summary>
        private float _freshness = 100f;
        public float Freshness
        {
            get { return _freshness; }
            set
            {
                float oldValue = _freshness;
                _freshness = Mathf.Clamp(value, 0f, 100f);
                
                // 触发新鲜度变化事件
                EventManager.Instance.TriggerEvent(new IngredientFreshnessChangedEvent
                {
                    Ingredient = this,
                    OldValue = oldValue,
                    NewValue = _freshness
                });
            }
        }

        /// <summary>
        /// 品质（1-5）
        /// </summary>
        public int Quality { get; private set; }

        /// <summary>
        /// 食材标签列表
        /// </summary>
        private List<string> _tags = new List<string>();
        public List<string> Tags { get { return _tags; } }
        
        /// <summary>
        /// 是否变质
        /// </summary>
        public bool IsSpoiled { get { return _tags.Contains("Spoiled"); } }

        /// <summary>
        /// 父对象引用
        /// </summary>
        public GameObject ParentObject { get; set; }

        /// <summary>
        /// 是否可以被切割
        /// </summary>
        public bool CanBeCut { get; private set; }

        /// <summary>
        /// 是否可以被烹饪
        /// </summary>
        public bool CanBeCooked { get; private set; }
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 初始化默认标签
            _tags = new List<string>();
        }
        
        private void Start()
        {
            // 自动初始化食材
            Initialize(IngredientId, _initialQuality);
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化食材
        /// </summary>
        /// <param name="ingredientId">食材ID</param>
        /// <param name="quality">品质</param>
        public void Initialize(string ingredientId, int quality = 3)
        {
            IngredientId = ingredientId;
            Quality = Mathf.Clamp(quality, 1, 5);
            
            // 加载配置
            _config = ConfigManager.Instance.GetIngredientConfig(ingredientId);
            
            if (_config != null)
            {
                // 初始化标签
                // 将枚举标签转换为字符串标签
                IngredientTag initialTags = _config.InitialTags;
                if (initialTags != IngredientTag.None)
                {
                    // 检查并添加每个标签
                    if ((initialTags & IngredientTag.Fresh) != 0) AddTag("Fresh");
                    if ((initialTags & IngredientTag.Processed) != 0) AddTag("Processed");
                    if ((initialTags & IngredientTag.Organic) != 0) AddTag("Organic");
                    if ((initialTags & IngredientTag.Seasonal) != 0) AddTag("Seasonal");
                    if ((initialTags & IngredientTag.Spicy) != 0) AddTag("Spicy");
                    if ((initialTags & IngredientTag.Sweet) != 0) AddTag("Sweet");
                    if ((initialTags & IngredientTag.Sour) != 0) AddTag("Sour");
                    if ((initialTags & IngredientTag.Salty) != 0) AddTag("Salty");
                    if ((initialTags & IngredientTag.Bitter) != 0) AddTag("Bitter");
                }
                
                // 设置初始属性
                CanBeCut = _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Cut);
                CanBeCooked = _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Cook) || 
                             _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Fry) ||
                             _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Boil) ||
                             _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Grill) ||
                             _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Steam) ||
                             _config.CompatibleCookingMethods.Contains(Data.CookingMethod.Bake);
            }
            else
            {
                // 对于mock食材，默认可以被切割和烹饪
                CanBeCut = true;
                CanBeCooked = true;
                Debug.LogError($"Ingredient config not found for: {ingredientId}");
            }
            
            Debug.Log($"Ingredient initialized: {IngredientId}, Quality: {Quality}");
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
            
            Debug.Log($"Started dragging ingredient: {IngredientId}");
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
            
            Debug.Log($"Ended dragging ingredient: {IngredientId}, Was successful: {wasSuccessful}");
        }
        #endregion
        #endregion

        #region 标签管理
        /// <summary>
        /// 添加标签
        /// </summary>
        /// <param name="tag">标签名称</param>
        public void AddTag(string tag)
        {
            if (!_tags.Contains(tag))
            {
                _tags.Add(tag);
                
                // 触发标签变化事件
                EventManager.Instance.TriggerEvent(new IngredientTagAddedEvent
                {
                    Ingredient = this,
                    Tag = tag
                });
                
                Debug.Log($"Added tag '{tag}' to {IngredientId}");
            }
        }

        /// <summary>
        /// 移除标签
        /// </summary>
        /// <param name="tag">标签名称</param>
        public void RemoveTag(string tag)
        {
            if (_tags.Contains(tag))
            {
                _tags.Remove(tag);
                
                // 触发标签变化事件
                EventManager.Instance.TriggerEvent(new IngredientTagRemovedEvent
                {
                    Ingredient = this,
                    Tag = tag
                });
                
                Debug.Log($"Removed tag '{tag}' from {IngredientId}");
            }
        }

        /// <summary>
        /// 检查是否有指定标签
        /// </summary>
        /// <param name="tag">标签名称</param>
        /// <returns>是否有该标签</returns>
        public bool HasTag(string tag)
        {
            return _tags.Contains(tag);
        }
        
        /// <summary>
        /// 检查是否有指定的所有标签
        /// </summary>
        /// <param name="tags">标签列表</param>
        /// <returns>是否有所有标签</returns>
        public bool HasAllTags(IEnumerable<string> tags)
        {
            foreach (string tag in tags)
            {
                if (!_tags.Contains(tag))
                {
                    return false;
                }
            }
            return true;
        }
        
        /// <summary>
        /// 检查是否有指定的任意一个标签
        /// </summary>
        /// <param name="tags">标签列表</param>
        /// <returns>是否有任意一个标签</returns>
        public bool HasAnyTag(IEnumerable<string> tags)
        {
            foreach (string tag in tags)
            {
                if (_tags.Contains(tag))
                {
                    return true;
                }
            }
            return false;
        }
        
        /// <summary>
        /// 获取标签组合效果
        /// </summary>
        /// <returns>标签组合效果描述</returns>
        public string GetTagCombinationEffect()
        {
            // 示例：某些标签组合会产生特殊效果
            if (HasAllTags(new[] { "Fresh", "Cut", "Cooked" }))
            {
                return "完美食材：新鲜且处理得当";
            }
            else if (HasAllTags(new[] { "Spoiled", "Cooked" }))
            {
                return "危险：变质食材已烹饪";
            }
            else if (HasAnyTag(new[] { "Burnt", "Spoiled" }))
            {
                return "不可食用";
            }
            else if (HasAllTags(new[] { "Cut", "Spiced" }))
            {
                return "调味食材";
            }
            return "普通食材";
        }
        
        /// <summary>
        /// 获取标签对属性的影响
        /// </summary>
        /// <param name="baseValue">基础值</param>
        /// <returns>受标签影响后的值</returns>
        public float GetTagAffectedValue(float baseValue, string attributeType)
        {
            float multiplier = 1.0f;
            
            // 标签对不同属性的影响
            switch (attributeType)
            {
                case "Taste":
                    if (HasTag("Fresh")) multiplier *= 1.2f;
                    if (HasTag("Spiced")) multiplier *= 1.1f;
                    if (HasTag("Spoiled")) multiplier *= 0.0f;
                    if (HasTag("Burnt")) multiplier *= 0.0f;
                    break;
                case "FreshnessDecay":
                    if (HasTag("Frozen")) multiplier *= 0.1f;
                    if (HasTag("Cut")) multiplier *= 2.0f;
                    break;
                case "CookingTime":
                    if (HasTag("Cut")) multiplier *= 0.5f;
                    if (HasTag("Thick")) multiplier *= 1.5f;
                    break;
            }
            
            return baseValue * multiplier;
        }
        #endregion

        #region 状态转换
        /// <summary>
        /// 切割食材
        /// </summary>
        public void Cut()
        {
            if (CanBeCut)
            {
                CurrentState = Data.IngredientState.Cut;
                AddTag("Cut");
            }
        }

        /// <summary>
        /// 烹饪食材
        /// </summary>
        public void Cook()
        {
            if (CanBeCooked)
            {
                CurrentState = Data.IngredientState.Cooked;
                AddTag("Cooked");
            }
        }

        /// <summary>
        /// 油炸食材
        /// </summary>
        public void Fry()
        {
            if (CanBeCooked)
            {
                CurrentState = Data.IngredientState.Fried;
                AddTag("Fried");
            }
        }

        /// <summary>
        /// 煮制食材
        /// </summary>
        public void Boil()
        {
            if (CanBeCooked)
            {
                CurrentState = Data.IngredientState.Boiled;
                AddTag("Boiled");
            }
        }
        
        /// <summary>
        /// 烤制食材
        /// </summary>
        public void Grill()
        {
            if (CanBeCooked)
            {
                CurrentState = Data.IngredientState.Grilled;
                AddTag("Grilled");
            }
        }

        /// <summary>
        /// 混合食材
        /// </summary>
        public void Mix()
        {
            CurrentState = Data.IngredientState.Mixed;
            AddTag("Mixed");
        }

        /// <summary>
        /// 添加调料
        /// </summary>
        public void AddSpice()
        {
            AddTag("Spiced");
        }

        /// <summary>
        /// 将食材烧焦
        /// </summary>
        public void Burn()
        {
            CurrentState = Data.IngredientState.Burnt;
            AddTag("Burnt");
        }
        #endregion

        #region 交互方法
        /// <summary>
        /// 与其他食材混合
        /// </summary>
        /// <param name="other">其他食材</param>
        /// <returns>混合后的新食材</returns>
        public Ingredient MixWith(Ingredient other)
        {
            // 这里实现食材混合逻辑
            // 实际游戏中可能需要更复杂的逻辑，比如食谱匹配
            Debug.Log($"Mixing {IngredientId} with {other.IngredientId}");
            
            // 添加混合标签
            AddTag("Mixed");
            other.AddTag("Mixed");
            
            return this;
        }
        
        /// <summary>
        /// 获取食材的味道值
        /// </summary>
        /// <returns>味道值</returns>
        public float GetTasteValue()
        {
            if (CurrentState == Data.IngredientState.Burnt || IsSpoiled)
                return 0f;
            
            float baseTaste = _config != null ? _config.BaseTasteValue : 50f;
            float freshnessMultiplier = Freshness / 100f;
            float qualityMultiplier = Quality / 5f;
            
            return baseTaste * freshnessMultiplier * qualityMultiplier;
        }
        #endregion
    }

    #region 食材相关事件
    /// <summary>
    /// 食材状态变化事件
    /// </summary>
    public class IngredientStateChangedEvent : IEvent
    {
        public Ingredient Ingredient;
        public Data.IngredientState OldState;
        public Data.IngredientState NewState;
    }

    /// <summary>
    /// 食材新鲜度变化事件
    /// </summary>
    public class IngredientFreshnessChangedEvent : IEvent
    {
        public Ingredient Ingredient;
        public float OldValue;
        public float NewValue;
    }

    /// <summary>
    /// 食材标签添加事件
    /// </summary>
    public class IngredientTagAddedEvent : IEvent
    {
        public Ingredient Ingredient;
        public string Tag;
    }

    /// <summary>
    /// 食材标签移除事件
    /// </summary>
    public class IngredientTagRemovedEvent : IEvent
    {
        public Ingredient Ingredient;
        public string Tag;
    }
    #endregion
}