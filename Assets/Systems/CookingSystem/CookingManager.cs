using System.Collections.Generic;
using UnityEngine;
using Core;
using Systems.IngredientSystem;
using Systems.ToolSystem;

namespace Systems.CookingSystem
{
    /// <summary>
    /// 烹饪系统管理器
    /// 负责管理所有烹饪相关的逻辑和动作
    /// </summary>
    public class CookingManager : MonoBehaviour
    {
        #region 单例模式
        private static CookingManager _instance;
        public static CookingManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerObj = new GameObject("CookingManager");
                    _instance = managerObj.AddComponent<CookingManager>();
                    DontDestroyOnLoad(managerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 当前活跃的烹饪动作列表
        /// </summary>
        private List<ICookingAction> _activeCookingActions = new List<ICookingAction>();
        
        /// <summary>
        /// 烹饪动作工厂
        /// </summary>
        private CookingActionFactory _actionFactory;
        
        /// <summary>
        /// 当前正在烹饪的食材数量
        /// </summary>
        public int CurrentCookingCount { get { return _activeCookingActions.Count; } }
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
            
            // 初始化组件
            InitializeComponents();
        }
        
        private void Update()
        {
            // 更新所有活跃的烹饪动作
            UpdateCookingActions();
        }
        
        private void OnDestroy()
        {
            // 清理所有烹饪动作
            ClearAllCookingActions();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _actionFactory = new CookingActionFactory();
            
            Debug.Log("CookingManager initialized with action factory");
        }
        
        /// <summary>
        /// 初始化烹饪系统
        /// </summary>
        public void Initialize()
        {
            // 这里可以添加初始化逻辑
            Debug.Log("CookingSystem initialized");
        }
        #endregion

        #region 烹饪动作管理
        /// <summary>
        /// 开始烹饪动作
        /// </summary>
        /// <param name="ingredient">要处理的食材</param>
        /// <param name="tool">使用的厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>创建的烹饪动作</returns>
        public ICookingAction StartCooking(Ingredient ingredient, Tool tool, string cookingMethod)
        {
            if (ingredient == null || tool == null || string.IsNullOrEmpty(cookingMethod))
            {
                Debug.LogError("Invalid parameters for StartCooking");
                return null;
            }
            
            // 检查厨具是否支持该烹饪方式
            if (!tool.SupportsCookingMethod(cookingMethod))
            {
                Debug.LogError($"Tool {tool.ToolId} does not support cooking method: {cookingMethod}");
                return null;
            }
            
            // 检查厨具是否可以处理该食材
            if (!tool.IsCompatibleWithIngredient(ingredient))
            {
                Debug.LogError($"Tool {tool.ToolId} is not compatible with ingredient {ingredient.IngredientId}");
                return null;
            }
            
            // 创建烹饪动作
            ICookingAction cookingAction = _actionFactory.CreateCookingAction(ingredient, tool, cookingMethod);
            if (cookingAction != null)
            {
                // 添加到活跃列表
                _activeCookingActions.Add(cookingAction);
                
                // 开始执行烹饪动作
                cookingAction.Execute();
                
                // 触发烹饪开始事件
                EventManager.Instance.TriggerEvent(new CookingStartedEvent
                {
                    CookingAction = cookingAction,
                    Ingredient = ingredient,
                    Tool = tool,
                    CookingMethod = cookingMethod
                });
                
                Debug.Log($"Started cooking: {cookingMethod} {ingredient.IngredientId} with {tool.ToolId}");
            }
            
            return cookingAction;
        }
        
        /// <summary>
        /// 停止烹饪动作
        /// </summary>
        /// <param name="cookingAction">要停止的烹饪动作</param>
        public void StopCooking(ICookingAction cookingAction)
        {
            if (cookingAction != null && _activeCookingActions.Contains(cookingAction))
            {
                // 取消烹饪动作
                cookingAction.Cancel();
                
                // 从活跃列表中移除
                _activeCookingActions.Remove(cookingAction);
                
                // 触发烹饪停止事件
                EventManager.Instance.TriggerEvent(new CookingStoppedEvent
                {
                    CookingAction = cookingAction,
                    Ingredient = cookingAction.Ingredient,
                    Tool = cookingAction.Tool,
                    WasCompleted = cookingAction.IsCompleted
                });
                
                Debug.Log($"Stopped cooking: {cookingAction.CookingMethod} {cookingAction.Ingredient.IngredientId}");
            }
        }
        
        /// <summary>
        /// 停止所有烹饪动作
        /// </summary>
        public void StopAllCooking()
        {
            for (int i = _activeCookingActions.Count - 1; i >= 0; i--)
            {
                StopCooking(_activeCookingActions[i]);
            }
        }
        
        /// <summary>
        /// 更新所有烹饪动作
        /// </summary>
        private void UpdateCookingActions()
        {
            for (int i = _activeCookingActions.Count - 1; i >= 0; i--)
            {
                ICookingAction action = _activeCookingActions[i];
                
                // 更新动作
                action.Update();
                
                // 检查动作是否完成
                if (action.IsCompleted || action.IsCanceled)
                {
                    // 从活跃列表中移除
                    _activeCookingActions.RemoveAt(i);
                    
                    // 触发烹饪完成事件
                    EventManager.Instance.TriggerEvent(new CookingCompletedEvent
                    {
                        CookingAction = action,
                        Ingredient = action.Ingredient,
                        Tool = action.Tool,
                        WasCanceled = action.IsCanceled
                    });
                    
                    Debug.Log($"Cooking completed: {action.CookingMethod} {action.Ingredient.IngredientId}, Canceled: {action.IsCanceled}");
                }
            }
        }
        
        /// <summary>
        /// 清理所有烹饪动作
        /// </summary>
        private void ClearAllCookingActions()
        {
            StopAllCooking();
            Debug.Log("All cooking actions cleared");
        }
        
        /// <summary>
        /// 查找食材相关的烹饪动作
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <returns>相关的烹饪动作</returns>
        public ICookingAction FindCookingActionForIngredient(Ingredient ingredient)
        {
            return _activeCookingActions.Find(action => action.Ingredient == ingredient);
        }
        
        /// <summary>
        /// 查找厨具相关的烹饪动作
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>相关的烹饪动作</returns>
        public List<ICookingAction> FindCookingActionsForTool(Tool tool)
        {
            return _activeCookingActions.FindAll(action => action.Tool == tool);
        }
        #endregion
        
        #region 工具方法
        /// <summary>
        /// 检查是否可以执行指定的烹饪方式
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tool">厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>是否可以执行</returns>
        public bool CanCook(Ingredient ingredient, Tool tool, string cookingMethod)
        {
            if (ingredient == null || tool == null || string.IsNullOrEmpty(cookingMethod))
                return false;
            
            return tool.SupportsCookingMethod(cookingMethod) && tool.IsCompatibleWithIngredient(ingredient);
        }
        
        /// <summary>
        /// 获取烹饪时间
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>烹饪时间（秒）</returns>
        public float GetCookingTime(Ingredient ingredient, string cookingMethod)
        {
            return GetCookingTime(ingredient, null, cookingMethod);
        }
        
        /// <summary>
        /// 获取烹饪时间（带工具参数）
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tool">使用的厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>烹饪时间（秒）</returns>
        public float GetCookingTime(Ingredient ingredient, Tool tool, string cookingMethod)
        {
            if (ingredient == null || string.IsNullOrEmpty(cookingMethod))
                return 1.0f; // 默认1秒
            
            // 基础烹饪时间（秒）
            float baseTime = 1.0f;
            
            // 1. 根据食材配置获取基础烹饪时间
            if (ingredient.Config != null)
            {
                // 使用IngredientConfig中的CookingTime属性
                baseTime = ingredient.Config.CookingTime;
            }
            else
            {
                // 没有配置文件时使用基于食材品质的默认值
                baseTime = 1.0f + (5 - ingredient.Quality) * 0.2f;
            }
            
            // 2. 应用食材标签影响
            float tagAffectedTime = ingredient.GetTagAffectedValue(baseTime, "CookingTime");
            
            // 3. 应用烹饪方式的影响（不同烹饪方式有不同的基础时间）
            float cookingMethodMultiplier = 1.0f;
            switch (cookingMethod.ToLower())
            {
                case "fry":
                case "grill":
                    cookingMethodMultiplier = 1.2f;
                    break;
                case "boil":
                case "steam":
                    cookingMethodMultiplier = 1.5f;
                    break;
                case "stirfry":
                    cookingMethodMultiplier = 0.8f;
                    break;
                case "cut":
                case "mix":
                    cookingMethodMultiplier = 0.5f;
                    break;
            }
            
            // 4. 应用厨具效率影响
            float efficiencyMultiplier = 1.0f;
            if (tool != null)
            {
                // 效率越高，烹饪时间越短
                // 效率100%对应正常时间，效率200%对应时间减半
                efficiencyMultiplier = 100f / tool.CurrentEfficiency;
                efficiencyMultiplier = Mathf.Clamp(efficiencyMultiplier, 0.5f, 2.0f); // 限制在0.5-2.0倍
            }
            
            // 最终烹饪时间
            float finalTime = tagAffectedTime * cookingMethodMultiplier * efficiencyMultiplier;
            
            // 确保烹饪时间在合理范围内
            finalTime = Mathf.Clamp(finalTime, 0.5f, 10.0f);
            
            return finalTime;
        }
        
        /// <summary>
        /// 获取烹饪质量分数
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tool">使用的厨具</param>
        /// <param name="actualCookingTime">实际烹饪时间（秒）</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>烹饪质量分数（0-100）</returns>
        public float GetCookingQuality(Ingredient ingredient, Tool tool, float actualCookingTime, string cookingMethod)
        {
            if (ingredient == null || tool == null || string.IsNullOrEmpty(cookingMethod))
                return 50f; // 默认中等质量
            
            // 变质或烧焦食材直接返回极低质量
            if (ingredient.HasTag("Spoiled") || ingredient.HasTag("Burnt"))
                return 10f; // 极低质量
            
            float qualityScore = 0f;
            
            // 1. 计算最佳烹饪时间
            float optimalCookingTime = GetCookingTime(ingredient, cookingMethod);
            
            // 2. 烹饪时间影响（0-40分）
            // 时间偏差率（实际时间与最佳时间的差值百分比）
            float timeDeviation = Mathf.Abs(actualCookingTime - optimalCookingTime) / optimalCookingTime;
            float timeScore = 40f;
            
            // 根据时间偏差计算分数
            if (timeDeviation <= 0.1f) // 偏差在10%以内，完美
            {
                timeScore = 40f;
            }
            else if (timeDeviation <= 0.25f) // 偏差在25%以内，优秀
            {
                timeScore = 30f;
            }
            else if (timeDeviation <= 0.5f) // 偏差在50%以内，良好
            {
                timeScore = 20f;
            }
            else if (timeDeviation <= 1.0f) // 偏差在100%以内，一般
            {
                timeScore = 10f;
            }
            else // 偏差超过100%，较差
            {
                timeScore = 0f;
            }
            
            // 3. 厨具影响（0-25分）
            // 基于厨具等级和效率
            float levelFactor = tool.CurrentLevel / 5f; // 等级因子（0-1）
            float efficiencyFactor = tool.CurrentEfficiency / 200f; // 效率因子（0-1，假设最大效率200%）
            // 调整权重，效率占比60%，等级占比40%
            float toolScore = (levelFactor * 0.4f + efficiencyFactor * 0.6f) * 25f;
            toolScore = Mathf.Clamp(toolScore, 0f, 25f);
            
            // 4. 食材影响（0-30分）
            // 基于食材品质和新鲜度
            float ingredientQualityFactor = ingredient.Quality / 5f;
            float freshnessFactor = ingredient.Freshness / 100f;
            float ingredientScore = (ingredientQualityFactor * 0.6f + freshnessFactor * 0.4f) * 30f;
            ingredientScore = Mathf.Clamp(ingredientScore, 0f, 30f);
            
            // 5. 标签影响（0-10分）
            // 基于食材标签组合
            float tagScore = 5f; // 默认基础分
            
            // 正面标签组合加分
            if (ingredient.HasAllTags(new[] { "Fresh", "Cut", "Cooked" }))
            {
                tagScore += 5f; // 完美食材组合
            }
            else if (ingredient.HasTag("Fresh"))
            {
                tagScore += 3f; // 新鲜食材
            }
            
            tagScore = Mathf.Clamp(tagScore, 0f, 10f);
            
            // 计算总分
            qualityScore = timeScore + toolScore + ingredientScore + tagScore;
            
            // 确保总分在0-100范围内
            qualityScore = Mathf.Clamp(qualityScore, 0f, 100f);
            
            return qualityScore;
        }
        #endregion
    }
    
    #region 烹饪动作接口和实现
    /// <summary>
    /// 烹饪动作接口
    /// 定义烹饪动作的基本行为
    /// </summary>
    public interface ICookingAction
    {
        /// <summary>
        /// 食材
        /// </summary>
        Ingredient Ingredient { get; }
        
        /// <summary>
        /// 厨具
        /// </summary>
        Tool Tool { get; }
        
        /// <summary>
        /// 烹饪方式
        /// </summary>
        string CookingMethod { get; }
        
        /// <summary>
        /// 是否完成
        /// </summary>
        bool IsCompleted { get; }
        
        /// <summary>
        /// 是否被取消
        /// </summary>
        bool IsCanceled { get; }
        
        /// <summary>
        /// 执行烹饪动作
        /// </summary>
        void Execute();
        
        /// <summary>
        /// 更新烹饪动作
        /// </summary>
        void Update();
        
        /// <summary>
        /// 取消烹饪动作
        /// </summary>
        void Cancel();
    }
    
    /// <summary>
    /// 基础烹饪动作类
    /// 实现了ICookingAction接口的基本功能
    /// </summary>
    public abstract class BaseCookingAction : ICookingAction
    {
        #region 属性
        public Ingredient Ingredient { get; protected set; }
        public Tool Tool { get; protected set; }
        public string CookingMethod { get; protected set; }
        public bool IsCompleted { get; protected set; } = false;
        public bool IsCanceled { get; protected set; } = false;
        
        /// <summary>
        /// 烹饪持续时间（秒）
        /// </summary>
        protected float CookingDuration { get; set; } = 1.0f;
        
        /// <summary>
        /// 已经烹饪的时间（秒）
        /// </summary>
        protected float ElapsedTime { get; set; } = 0.0f;
        
        /// <summary>
        /// 烹饪进度（0-1）
        /// </summary>
        public float Progress { get { return Mathf.Clamp01(ElapsedTime / CookingDuration); } }
        #endregion
        
        #region 构造方法
        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tool">厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        public BaseCookingAction(Ingredient ingredient, Tool tool, string cookingMethod)
        {
            Ingredient = ingredient;
            Tool = tool;
            CookingMethod = cookingMethod;
            
            // 设置烹饪时间，考虑工具效率影响
            CookingDuration = CookingManager.Instance.GetCookingTime(ingredient, tool, cookingMethod);
        }
        #endregion
        
        #region ICookingAction实现
        /// <summary>
        /// 执行烹饪动作
        /// </summary>
        public virtual void Execute()
        {
            // 设置厨具状态为使用中
            Tool.StartUsing(Ingredient);
            
            Debug.Log($"Executing cooking action: {CookingMethod} {Ingredient.IngredientId}");
        }
        
        /// <summary>
        /// 更新烹饪动作
        /// </summary>
        public virtual void Update()
        {
            if (IsCompleted || IsCanceled)
                return;
            
            // 更新时间
            ElapsedTime += Time.deltaTime;
            
            // 检查是否完成
            if (ElapsedTime >= CookingDuration)
            {
                CompleteCooking();
            }
        }
        
        /// <summary>
        /// 取消烹饪动作
        /// </summary>
        public virtual void Cancel()
        {
            IsCanceled = true;
            IsCompleted = true;
            
            // 设置厨具状态为空闲
            Tool.StopUsing();
            
            Debug.Log($"Canceled cooking action: {CookingMethod} {Ingredient.IngredientId}");
        }
        #endregion
        
        #region 烹饪完成处理
        /// <summary>
        /// 完成烹饪
        /// </summary>
        protected virtual void CompleteCooking()
        {
            IsCompleted = true;
            
            // 应用烹饪结果
            ApplyCookingResult();
            
            // 设置厨具状态为空闲
            Tool.StopUsing();
            
            Debug.Log($"Completed cooking action: {CookingMethod} {Ingredient.IngredientId}");
        }
        
        /// <summary>
        /// 应用烹饪结果
        /// </summary>
        protected abstract void ApplyCookingResult();
        #endregion
    }
    
    /// <summary>
    /// 切割动作
    /// </summary>
    public class CuttingAction : BaseCookingAction
    {
        public CuttingAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "Cut") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Cut();
        }
    }
    
    /// <summary>
    /// 翻炒动作
    /// </summary>
    public class StirFryAction : BaseCookingAction
    {
        public StirFryAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "StirFry") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Cook();
            Ingredient.AddTag("StirFried");
        }
    }
    
    /// <summary>
    /// 油炸动作
    /// </summary>
    public class FryingAction : BaseCookingAction
    {
        public FryingAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "Fry") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Fry();
        }
    }
    
    /// <summary>
    /// 煮制动作
    /// </summary>
    public class BoilingAction : BaseCookingAction
    {
        public BoilingAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "Boil") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Boil();
        }
    }
    
    /// <summary>
    /// 烤制动作
    /// </summary>
    public class GrillingAction : BaseCookingAction
    {
        public GrillingAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "Grill") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Grill();
        }
    }
    
    /// <summary>
    /// 混合动作
    /// </summary>
    public class MixingAction : BaseCookingAction
    {
        public MixingAction(Ingredient ingredient, Tool tool) : base(ingredient, tool, "Mix") { }
        
        protected override void ApplyCookingResult()
        {
            Ingredient.Mix();
        }
    }
    #endregion
    
    #region 烹饪动作工厂
    /// <summary>
    /// 烹饪动作工厂
    /// 负责创建烹饪动作实例
    /// </summary>
    public class CookingActionFactory
    {
        /// <summary>
        /// 创建烹饪动作
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tool">厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>创建的烹饪动作</returns>
        public ICookingAction CreateCookingAction(Ingredient ingredient, Tool tool, string cookingMethod)
        {
            switch (cookingMethod.ToLower())
            {
                case "cut":
                    return new CuttingAction(ingredient, tool);
                case "stirfry":
                    return new StirFryAction(ingredient, tool);
                case "fry":
                    return new FryingAction(ingredient, tool);
                case "boil":
                    return new BoilingAction(ingredient, tool);
                case "grill":
                    return new GrillingAction(ingredient, tool);
                case "mix":
                    return new MixingAction(ingredient, tool);
                default:
                    Debug.LogError($"Unknown cooking method: {cookingMethod}");
                    return null;
            }
        }
    }
    #endregion
    
    #region 烹饪相关事件
    /// <summary>
    /// 烹饪开始事件
    /// </summary>
    public class CookingStartedEvent : IEvent
    {
        public ICookingAction CookingAction;
        public Ingredient Ingredient;
        public Tool Tool;
        public string CookingMethod;
    }
    
    /// <summary>
    /// 烹饪停止事件
    /// </summary>
    public class CookingStoppedEvent : IEvent
    {
        public ICookingAction CookingAction;
        public Ingredient Ingredient;
        public Tool Tool;
        public bool WasCompleted;
    }
    
    /// <summary>
    /// 烹饪完成事件
    /// </summary>
    public class CookingCompletedEvent : IEvent
    {
        public ICookingAction CookingAction;
        public Ingredient Ingredient;
        public Tool Tool;
        public bool WasCanceled;
    }
    
    /// <summary>
    /// 烹饪进度更新事件
    /// </summary>
    public class CookingProgressEvent : IEvent
    {
        public ICookingAction CookingAction;
        public float Progress;
        public float ElapsedTime;
        public float TotalTime;
    }
    #endregion
}