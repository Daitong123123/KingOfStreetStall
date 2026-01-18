using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;

namespace Systems.IngredientSystem
{
    /// <summary>
    /// 食材管理器
    /// 负责管理所有食材实例，提供创建、查找和管理食材的功能
    /// </summary>
    public class IngredientManager : MonoBehaviour
    {
        #region 单例模式
        private static IngredientManager _instance;
        public static IngredientManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerObj = new GameObject("IngredientManager");
                    _instance = managerObj.AddComponent<IngredientManager>();
                    DontDestroyOnLoad(managerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 食材实例列表
        /// </summary>
        private List<Ingredient> _ingredients = new List<Ingredient>();
        
        /// <summary>
        /// 食材工厂
        /// </summary>
        private IngredientFactory _factory;
        
        /// <summary>
        /// 标签系统
        /// </summary>
        private IngredientTagSystem _tagSystem;
        
        /// <summary>
        /// 新鲜度系统
        /// </summary>
        private FreshnessSystem _freshnessSystem;
        
        /// <summary>
        /// 食材混合系统
        /// </summary>
        private IngredientMixingSystem _mixingSystem;
        
        /// <summary>
        /// 是否启用新鲜度系统
        /// </summary>
        public bool EnableFreshnessSystem { get; set; } = true;
        
        /// <summary>
        /// 当前场景中的食材数量
        /// </summary>
        public int CurrentIngredientCount { get { return _ingredients.Count; } }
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
            // 更新新鲜度
            if (EnableFreshnessSystem && _freshnessSystem != null)
            {
                _freshnessSystem.Update();
            }
        }
        
        private void OnDestroy()
        {
            // 清理资源
            ClearAllIngredients();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _factory = new IngredientFactory();
            _tagSystem = new IngredientTagSystem();
            _freshnessSystem = new FreshnessSystem();
            _mixingSystem = new IngredientMixingSystem(this);
            
            Debug.Log("IngredientManager initialized with factory, tag system, freshness system and mixing system");
        }
        
        /// <summary>
        /// 初始化食材系统
        /// </summary>
        public void Initialize()
        {
            // 这里可以添加初始化逻辑，比如加载配置或预创建食材
            Debug.Log("IngredientSystem initialized");
        }
        #endregion

        #region 食材管理
        /// <summary>
        /// 创建食材实例
        /// </summary>
        /// <param name="ingredientId">食材ID</param>
        /// <param name="quality">品质（1-5）</param>
        /// <returns>创建的食材实例</returns>
        public Ingredient CreateIngredient(string ingredientId, int quality = 3)
        {
            Ingredient ingredient = _factory.CreateIngredient(ingredientId, quality);
            if (ingredient != null)
            {
                _ingredients.Add(ingredient);
                
                // 触发食材创建事件
                EventManager.Instance.TriggerEvent(new IngredientCreatedEvent
                {
                    Ingredient = ingredient
                });
                
                Debug.Log($"Created ingredient: {ingredientId}, Quality: {quality}, Total: {_ingredients.Count}");
            }
            return ingredient;
        }
        
        /// <summary>
        /// 从场景中移除食材
        /// </summary>
        /// <param name="ingredient">要移除的食材</param>
        public void RemoveIngredient(Ingredient ingredient)
        {
            if (ingredient != null && _ingredients.Contains(ingredient))
            {
                // 触发食材移除事件
                EventManager.Instance.TriggerEvent(new IngredientRemovedEvent
                {
                    Ingredient = ingredient
                });
                
                _ingredients.Remove(ingredient);
                
                // 销毁游戏对象
                Destroy(ingredient.gameObject);
                
                Debug.Log($"Removed ingredient: {ingredient.IngredientId}, Total: {_ingredients.Count}");
            }
        }
        
        /// <summary>
        /// 清理所有食材
        /// </summary>
        public void ClearAllIngredients()
        {
            for (int i = _ingredients.Count - 1; i >= 0; i--)
            {
                RemoveIngredient(_ingredients[i]);
            }
            
            Debug.Log("All ingredients cleared");
        }
        
        /// <summary>
        /// 查找场景中的所有食材
        /// </summary>
        /// <returns>食材列表</returns>
        public List<Ingredient> FindAllIngredients()
        {
            return new List<Ingredient>(_ingredients);
        }
        
        /// <summary>
        /// 根据ID查找食材
        /// </summary>
        /// <param name="ingredientId">食材ID</param>
        /// <returns>找到的食材列表</returns>
        public List<Ingredient> FindIngredientsById(string ingredientId)
        {
            List<Ingredient> result = new List<Ingredient>();
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient.IngredientId == ingredientId)
                {
                    result.Add(ingredient);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 根据状态查找食材
        /// </summary>
        /// <param name="state">食材状态</param>
        /// <returns>找到的食材列表</returns>
        public List<Ingredient> FindIngredientsByState(IngredientState state)
        {
            List<Ingredient> result = new List<Ingredient>();
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient.CurrentState == state)
                {
                    result.Add(ingredient);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 根据标签查找食材
        /// </summary>
        /// <param name="tag">标签名称</param>
        /// <returns>找到的食材列表</returns>
        public List<Ingredient> FindIngredientsByTag(string tag)
        {
            List<Ingredient> result = new List<Ingredient>();
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient.HasTag(tag))
                {
                    result.Add(ingredient);
                }
            }
            return result;
        }
        #endregion

        #region 标签系统方法
        /// <summary>
        /// 添加标签到食材
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        public void AddTagToIngredient(Ingredient ingredient, string tag)
        {
            _tagSystem.AddTag(ingredient, tag);
        }
        
        /// <summary>
        /// 从食材移除标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        public void RemoveTagFromIngredient(Ingredient ingredient, string tag)
        {
            _tagSystem.RemoveTag(ingredient, tag);
        }
        
        /// <summary>
        /// 检查食材是否有指定标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        /// <returns>是否有该标签</returns>
        public bool HasTag(Ingredient ingredient, string tag)
        {
            return _tagSystem.HasTag(ingredient, tag);
        }
        
        /// <summary>
        /// 获取食材的所有标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <returns>标签列表</returns>
        public List<string> GetIngredientTags(Ingredient ingredient)
        {
            return _tagSystem.GetTags(ingredient);
        }
        #endregion

        #region 新鲜度系统方法
        /// <summary>
        /// 设置食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="freshness">新鲜度（0-100）</param>
        public void SetIngredientFreshness(Ingredient ingredient, float freshness)
        {
            _freshnessSystem.SetFreshness(ingredient, freshness);
        }
        
        /// <summary>
        /// 获取食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <returns>新鲜度</returns>
        public float GetIngredientFreshness(Ingredient ingredient)
        {
            return ingredient != null ? ingredient.Freshness : 0f;
        }
        
        /// <summary>
        /// 更新食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="deltaTime">时间增量</param>
        public void UpdateIngredientFreshness(Ingredient ingredient, float deltaTime)
        {
            _freshnessSystem.UpdateIngredient(ingredient, deltaTime);
        }
        #endregion
        
        #region 批量操作
        /// <summary>
        /// 批量创建食材
        /// </summary>
        /// <param name="ingredientId">食材ID</param>
        /// <param name="count">数量</param>
        /// <param name="quality">品质（1-5）</param>
        /// <returns>创建的食材列表</returns>
        public List<Ingredient> CreateIngredients(string ingredientId, int count, int quality = 3)
        {
            List<Ingredient> result = new List<Ingredient>();
            for (int i = 0; i < count; i++)
            {
                Ingredient ingredient = CreateIngredient(ingredientId, quality);
                if (ingredient != null)
                {
                    result.Add(ingredient);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 批量移除食材
        /// </summary>
        /// <param name="ingredients">要移除的食材列表</param>
        public void RemoveIngredients(List<Ingredient> ingredients)
        {
            foreach (Ingredient ingredient in ingredients)
            {
                RemoveIngredient(ingredient);
            }
        }
        
        #region 食材混合系统方法
        /// <summary>
        /// 查找匹配的食谱
        /// </summary>
        /// <param name="ingredients">食材列表</param>
        /// <returns>匹配的食谱配置</returns>
        public RecipeConfig FindMatchingRecipe(List<Ingredient> ingredients)
        {
            return _mixingSystem != null ? _mixingSystem.FindMatchingRecipe(ingredients) : null;
        }
        
        /// <summary>
        /// 混合食材
        /// </summary>
        /// <param name="ingredients">要混合的食材列表</param>
        /// <returns>混合后的结果</returns>
        public MixedResult MixIngredients(List<Ingredient> ingredients)
        {
            if (_mixingSystem != null)
            {
                MixedResult result = _mixingSystem.MixIngredients(ingredients);
                
                // 触发混合事件
                if (result.Success)
                {
                    EventManager.Instance.TriggerEvent(new IngredientMixedEvent
                    {
                        Result = result,
                        OriginalIngredients = ingredients
                    });
                }
                
                return result;
            }
            
            return new MixedResult { Success = false, Message = "Mixing system not initialized" };
        }
        #endregion
        #endregion
    }
    
    #region 食材工厂类
    /// <summary>
    /// 食材工厂
    /// 负责创建食材实例
    /// </summary>
    public class IngredientFactory
    {
        /// <summary>
        /// 创建食材实例
        /// </summary>
        /// <param name="ingredientId">食材ID</param>
        /// <param name="quality">品质（1-5）</param>
        /// <returns>创建的食材实例</returns>
        public Ingredient CreateIngredient(string ingredientId, int quality = 3)
        {
            // 加载食材配置
            IngredientConfig config = ConfigManager.Instance.GetIngredientConfig(ingredientId);
            if (config == null)
            {
                Debug.LogError($"Failed to create ingredient: Config not found for {ingredientId}");
                return null;
            }
            
            // 创建游戏对象
            GameObject ingredientObj = new GameObject(ingredientId);
            
            // 添加Ingredient组件
            Ingredient ingredient = ingredientObj.AddComponent<Ingredient>();
            
            // 初始化食材
            ingredient.Initialize(ingredientId, quality);
            
            // 这里可以添加其他组件，比如SpriteRenderer、Collider等
            // 实际游戏中可能需要从资源管理器加载食材模型
            
            return ingredient;
        }
    }
    #endregion
    
    #region 食材标签系统
    /// <summary>
    /// 食材标签系统
    /// 管理食材的标签
    /// </summary>
    public class IngredientTagSystem
    {
        /// <summary>
        /// 添加标签到食材
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        public void AddTag(Ingredient ingredient, string tag)
        {
            if (ingredient != null)
            {
                ingredient.AddTag(tag);
            }
        }
        
        /// <summary>
        /// 从食材移除标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        public void RemoveTag(Ingredient ingredient, string tag)
        {
            if (ingredient != null)
            {
                ingredient.RemoveTag(tag);
            }
        }
        
        /// <summary>
        /// 检查食材是否有指定标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="tag">标签名称</param>
        /// <returns>是否有该标签</returns>
        public bool HasTag(Ingredient ingredient, string tag)
        {
            return ingredient != null && ingredient.HasTag(tag);
        }
        
        /// <summary>
        /// 获取食材的所有标签
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <returns>标签列表</returns>
        public List<string> GetTags(Ingredient ingredient)
        {
            return ingredient != null ? ingredient.Tags : new List<string>();
        }
    }
    #endregion
    
    #region 新鲜度系统
    /// <summary>
    /// 新鲜度系统
    /// 管理食材的新鲜度
    /// </summary>
    public class FreshnessSystem
    {
        /// <summary>
        /// 更新所有食材的新鲜度
        /// </summary>
        public void Update()
        {
            // 获取所有食材
            List<Ingredient> ingredients = IngredientManager.Instance.FindAllIngredients();
            float deltaTime = Time.deltaTime; // 使用Unity时间增量
            
            foreach (Ingredient ingredient in ingredients)
            {
                if (ingredient != null)
                {
                    // 更新新鲜度
                    UpdateIngredient(ingredient, deltaTime);
                    
                    // 检查是否变质
                    if (ingredient.Freshness <= 0 && !ingredient.HasTag("Spoiled"))
                    {
                        // 标记为变质
                        ingredient.AddTag("Spoiled");
                        ingredient.Freshness = 0; // 确保新鲜度不会低于0
                        
                        // 触发变质事件
                        EventManager.Instance.TriggerEvent(new IngredientSpoiledEvent
                        {
                            Ingredient = ingredient
                        });
                    }
                }
            }
        }
        
        /// <summary>
        /// 更新单个食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="deltaTime">时间增量（小时）</param>
        public void UpdateIngredient(Ingredient ingredient, float deltaTime)
        {
            if (ingredient != null)
            {
                float decay = 5f * deltaTime; // 默认每小时下降5点新鲜度
                ingredient.Freshness -= decay;
            }
        }
        
        /// <summary>
        /// 设置食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <param name="freshness">新鲜度（0-100）</param>
        public void SetFreshness(Ingredient ingredient, float freshness)
        {
            if (ingredient != null)
            {
                ingredient.Freshness = freshness;
            }
        }
        
        /// <summary>
        /// 获取食材的新鲜度
        /// </summary>
        /// <param name="ingredient">食材</param>
        /// <returns>新鲜度</returns>
        public float GetFreshness(Ingredient ingredient)
        {
            return ingredient != null ? ingredient.Freshness : 0f;
        }
    }
    #endregion
    
    #region 食材混合系统
    /// <summary>
    /// 食材混合系统
    /// 管理食材的混合和食谱匹配
    /// </summary>
    public class IngredientMixingSystem
    {
        private IngredientManager _manager;
        
        public IngredientMixingSystem(IngredientManager manager)
        {
            _manager = manager;
        }
        
        /// <summary>
        /// 查找匹配的食谱
        /// </summary>
        /// <param name="ingredients">食材列表</param>
        /// <returns>匹配的食谱配置</returns>
        public RecipeConfig FindMatchingRecipe(List<Ingredient> ingredients)
        {
            // 获取所有食谱配置
            List<RecipeConfig> allRecipes = ConfigManager.Instance.LoadAllConfigs<RecipeConfig>();
            
            foreach (RecipeConfig recipe in allRecipes)
            {
                if (IsRecipeMatch(recipe, ingredients))
                {
                    return recipe;
                }
            }
            
            return null; // 没有匹配的食谱
        }
        
        /// <summary>
        /// 检查食材是否匹配食谱
        /// </summary>
        /// <param name="recipe">食谱配置</param>
        /// <param name="ingredients">食材列表</param>
        /// <returns>是否匹配</returns>
        private bool IsRecipeMatch(RecipeConfig recipe, List<Ingredient> ingredients)
        {
            // 简单匹配：检查是否包含所有所需食材类型
            // 实际游戏中可能需要更复杂的匹配逻辑，比如数量、状态等
            
            // 检查食材数量是否足够
            if (ingredients.Count < recipe.RequiredIngredients.Count)
            {
                return false;
            }
            
            // 检查是否包含所有所需食材
            foreach (RecipeIngredient requiredIngredient in recipe.RequiredIngredients)
            {
                bool found = false;
                foreach (Ingredient ingredient in ingredients)
                {
                    // 检查食材类型是否匹配
                    if (ingredient.IngredientId == requiredIngredient.IngredientName)
                    {
                        // 检查食材状态是否匹配（如果有要求）
                        if (requiredIngredient.RequiredState == Data.IngredientState.Raw || 
                            ingredient.CurrentState == requiredIngredient.RequiredState)
                        {
                            found = true;
                            break;
                        }
                    }
                }
                
                if (!found)
                {
                    return false;
                }
            }
            
            return true;
        }
        
        /// <summary>
        /// 混合食材
        /// </summary>
        /// <param name="ingredients">要混合的食材列表</param>
        /// <returns>混合后的结果</returns>
        public MixedResult MixIngredients(List<Ingredient> ingredients)
        {
            if (ingredients == null || ingredients.Count < 2)
            {
                return new MixedResult { Success = false, Message = "至少需要两种食材才能混合" };
            }
            
            // 查找匹配的食谱
            RecipeConfig matchedRecipe = FindMatchingRecipe(ingredients);
            
            if (matchedRecipe != null)
            {
                // 混合成功，创建新的菜品
                return CreateMixedDish(ingredients, matchedRecipe);
            }
            else
            {
                // 没有匹配的食谱，但仍允许混合（创意混合）
                return CreateCreativeMixedDish(ingredients);
            }
        }
        
        /// <summary>
        /// 创建匹配食谱的菜品
        /// </summary>
        /// <param name="ingredients">食材列表</param>
        /// <param name="recipe">匹配的食谱</param>
        /// <returns>混合结果</returns>
        private MixedResult CreateMixedDish(List<Ingredient> ingredients, RecipeConfig recipe)
        {
            // 获取IngredientManager的_ingredients字段
            System.Reflection.FieldInfo ingredientsField = typeof(IngredientManager).GetField("_ingredients", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            List<Ingredient> managerIngredients = null;
            if (ingredientsField != null)
            {
                managerIngredients = ingredientsField.GetValue(_manager) as List<Ingredient>;
            }
            
            // 创建新的菜品对象
            GameObject dishObj = new GameObject($"Dish_{recipe.Name}");
            Ingredient dish = dishObj.AddComponent<Ingredient>();
            
            // 设置菜品属性
            // 使用反射设置私有字段
            System.Reflection.FieldInfo idField = typeof(Ingredient).GetField("IngredientId", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (idField != null)
            {
                idField.SetValue(dish, $"Dish_{recipe.Name}");
            }
            
            // 设置菜品状态和标签
            dish.CurrentState = Data.IngredientState.Mixed;
            dish.AddTag("Dish");
            dish.AddTag(recipe.DishType.ToString());
            dish.AddTag("Cooked");
            
            // 添加到食材管理器
            if (managerIngredients != null)
            {
                managerIngredients.Add(dish);
            }
            
            // 销毁原始食材
            foreach (Ingredient ingredient in ingredients)
            {
                if (ingredient != null)
                {
                    _manager.RemoveIngredient(ingredient);
                }
            }
            
            return new MixedResult
            {
                Success = true,
                Message = $"成功制作 {recipe.Name}",
                ResultIngredient = dish,
                Recipe = recipe
            };
        }
        
        /// <summary>
        /// 创建创意混合菜品
        /// </summary>
        /// <param name="ingredients">食材列表</param>
        /// <returns>混合结果</returns>
        private MixedResult CreateCreativeMixedDish(List<Ingredient> ingredients)
        {
            // 获取IngredientManager的_ingredients字段
            System.Reflection.FieldInfo ingredientsField = typeof(IngredientManager).GetField("_ingredients", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            List<Ingredient> managerIngredients = null;
            if (ingredientsField != null)
            {
                managerIngredients = ingredientsField.GetValue(_manager) as List<Ingredient>;
            }
            
            // 创建创意菜品
            GameObject dishObj = new GameObject($"CreativeDish");
            Ingredient dish = dishObj.AddComponent<Ingredient>();
            
            // 设置菜品属性
            dish.Initialize("CreativeDish", 3);
            
            // 设置菜品状态和标签
            dish.CurrentState = IngredientState.Mixed;
            dish.AddTag("Dish");
            dish.AddTag("Creative");
            
            // 添加到食材管理器
            if (managerIngredients != null)
            {
                managerIngredients.Add(dish);
            }
            
            // 销毁原始食材
            foreach (Ingredient ingredient in ingredients)
            {
                if (ingredient != null)
                {
                    _manager.RemoveIngredient(ingredient);
                }
            }
            
            return new MixedResult
            {
                Success = true,
                Message = "创意混合成功",
                ResultIngredient = dish,
                Recipe = null
            };
        }
    }
    #endregion
    
    #region 食材相关事件
    /// <summary>
    /// 食材创建事件
    /// </summary>
    public class IngredientCreatedEvent : IEvent
    {
        public Ingredient Ingredient;
    }
    
    /// <summary>
    /// 食材移除事件
    /// </summary>
    public class IngredientRemovedEvent : IEvent
    {
        public Ingredient Ingredient;
    }
    
    /// <summary>
    /// 食材变质事件
    /// </summary>
    public class IngredientSpoiledEvent : IEvent
    {
        public Ingredient Ingredient;
    }
    
    /// <summary>
    /// 食材混合事件
    /// </summary>
    public class IngredientMixedEvent : IEvent
    {
        public MixedResult Result;
        public List<Ingredient> OriginalIngredients;
    }
    #endregion
    
    #region 混合结果类
    /// <summary>
    /// 食材混合结果
    /// </summary>
    public class MixedResult
    {
        /// <summary>
        /// 是否混合成功
        /// </summary>
        public bool Success;
        
        /// <summary>
        /// 结果消息
        /// </summary>
        public string Message;
        
        /// <summary>
        /// 混合后的食材
        /// </summary>
        public Ingredient ResultIngredient;
        
        /// <summary>
        /// 匹配的食谱（如果有）
        /// </summary>
        public RecipeConfig Recipe;
    }
    #endregion
}