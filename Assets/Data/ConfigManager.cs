using System;
using System.Collections.Generic;
using UnityEngine;
using Core;

namespace Data
{
    /// <summary>
    /// 配置数据管理器
    /// 管理食材、厨具、顾客等配置数据
    /// </summary>
    public class ConfigManager : MonoBehaviour
    {
        #region 单例模式
        private static ConfigManager _instance;
        public static ConfigManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject configManagerObj = new GameObject("ConfigManager");
                    _instance = configManagerObj.AddComponent<ConfigManager>();
                    DontDestroyOnLoad(configManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 配置数据缓存字典
        /// Key: 配置类型+配置名称
        /// Value: 配置数据对象
        /// </summary>
        private Dictionary<string, object> _configCache = new Dictionary<string, object>();

        /// <summary>
        /// 配置文件路径前缀
        /// </summary>
        private const string CONFIG_PATH_PREFIX = "Config/";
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

        #region 配置加载
        /// <summary>
        /// 加载指定类型的配置
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="configName">配置名称</param>
        /// <returns>配置数据对象</returns>
        public T LoadConfig<T>(string configName) where T : ScriptableObject
        {
            string cacheKey = $"{typeof(T).Name}_{configName}";
            
            // 检查缓存
            if (_configCache.ContainsKey(cacheKey))
            {
                return _configCache[cacheKey] as T;
            }

            // 从Resources加载配置文件
            string fullPath = $"{CONFIG_PATH_PREFIX}{typeof(T).Name}_{configName}";
            T configObj = Resources.Load<T>(fullPath);
            
            if (configObj != null)
            {
                // 添加到缓存
                _configCache[cacheKey] = configObj;
                Debug.Log($"Loaded config: {fullPath}");
            }
            else
            {
                Debug.LogError($"Failed to load config: {fullPath}");
            }

            return configObj;
        }

        /// <summary>
        /// 加载所有配置
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <returns>配置数据对象列表</returns>
        public List<T> LoadAllConfigs<T>() where T : ScriptableObject
        {
            List<T> configs = new List<T>();
            string configType = typeof(T).Name;
            
            // 从Resources加载所有指定类型的配置
            T[] loadedConfigs = Resources.LoadAll<T>(CONFIG_PATH_PREFIX);
            
            foreach (T config in loadedConfigs)
            {
                string configName = config.name.Replace($"{configType}_", "");
                string cacheKey = $"{configType}_{configName}";
                
                if (!_configCache.ContainsKey(cacheKey))
                {
                    _configCache[cacheKey] = config;
                    configs.Add(config);
                    Debug.Log($"Loaded config: {config.name}");
                }
            }
            
            return configs;
        }
        #endregion

        #region 配置获取
        /// <summary>
        /// 获取食材配置
        /// </summary>
        /// <param name="ingredientName">食材名称</param>
        /// <returns>食材配置对象</returns>
        public IngredientConfig GetIngredientConfig(string ingredientName)
        {
            return LoadConfig<IngredientConfig>(ingredientName);
        }

        /// <summary>
        /// 获取厨具配置
        /// </summary>
        /// <param name="toolName">厨具名称</param>
        /// <returns>厨具配置对象</returns>
        public ToolConfig GetToolConfig(string toolName)
        {
            return LoadConfig<ToolConfig>(toolName);
        }

        /// <summary>
        /// 获取顾客配置
        /// </summary>
        /// <param name="customerName">顾客名称</param>
        /// <returns>顾客配置对象</returns>
        public CustomerConfig GetCustomerConfig(string customerName)
        {
            return LoadConfig<CustomerConfig>(customerName);
        }

        /// <summary>
        /// 获取食谱配置
        /// </summary>
        /// <param name="recipeName">食谱名称</param>
        /// <returns>食谱配置对象</returns>
        public RecipeConfig GetRecipeConfig(string recipeName)
        {
            return LoadConfig<RecipeConfig>(recipeName);
        }
        #endregion

        #region 配置缓存管理
        /// <summary>
        /// 清除指定配置缓存
        /// </summary>
        /// <typeparam name="T">配置类型</typeparam>
        /// <param name="configName">配置名称</param>
        public void ClearConfigCache<T>(string configName)
        {
            string cacheKey = $"{typeof(T).Name}_{configName}";
            if (_configCache.ContainsKey(cacheKey))
            {
                _configCache.Remove(cacheKey);
                Debug.Log($"Cleared config cache: {cacheKey}");
            }
        }

        /// <summary>
        /// 清除所有配置缓存
        /// </summary>
        public void ClearAllConfigCache()
        {
            _configCache.Clear();
            Debug.Log("Cleared all config cache");
        }
        #endregion
    }

    #region 枚举定义
    /// <summary>
    /// 食材类型枚举
    /// </summary>
    public enum IngredientType
    {
        Vegetable,
        Fruit,
        Meat,
        Seafood,
        Grain,
        Dairy,
        Condiment,
        Other
    }

    /// <summary>
    /// 烹饪方式枚举
    /// </summary>
    public enum CookingMethod
    {
        Raw,
        Cut,
        Cook,
        Fry,
        Boil,
        Grill,
        Steam,
        Bake,
        Mix
    }

    /// <summary>
    /// 食材标签枚举
    /// </summary>
    [System.Flags]
    public enum IngredientTag
    {
        None = 0,
        Fresh = 1 << 0,
        Processed = 1 << 1,
        Organic = 1 << 2,
        Seasonal = 1 << 3,
        Spicy = 1 << 4,
        Sweet = 1 << 5,
        Sour = 1 << 6,
        Salty = 1 << 7,
        Bitter = 1 << 8
    }

    /// <summary>
    /// 厨具类型枚举
    /// </summary>
    public enum ToolType
    {
        CuttingBoard,
        Knife,
        Pot,
        Pan,
        Oven,
        Grill,
        Mixer,
        Wok,
        DeepFryer,
        Blender,
        Plate,
        Other
    }

    /// <summary>
    /// 顾客配置类型枚举
    /// </summary>
    public enum CustomerConfigType
    {
        Student,
        OfficeWorker,
        Elderly,
        Child,
        Foodie,
        Tourist,
        Vegetarian,
        Other
    }

    /// <summary>
    /// 菜品类型枚举
    /// </summary>
    public enum DishType
    {
        Appetizer,
        MainCourse,
        Soup,
        Salad,
        Dessert,
        Drink,
        Snack,
        Other
    }
    #endregion

    #region 配置数据基类
    /// <summary>
    /// 配置数据基类
    /// </summary>
    public abstract class BaseConfig : ScriptableObject
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public string ConfigId;

        /// <summary>
        /// 配置名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 配置描述
        /// </summary>
        [TextArea]
        public string Description;
    }
    #endregion

    #region 具体配置数据类
    /// <summary>
    /// 食材配置
    /// </summary>
    [CreateAssetMenu(fileName = "IngredientConfig", menuName = "Config/IngredientConfig")]
    public class IngredientConfig : BaseConfig
    {
        /// <summary>
        /// 食材类型
        /// </summary>
        public IngredientType IngredientType;

        /// <summary>
        /// 基础价格
        /// </summary>
        public float BasePrice;

        /// <summary>
        /// 保鲜时间（天）
        /// </summary>
        public float FreshnessDuration;

        /// <summary>
        /// 烹饪时间（分钟）
        /// </summary>
        public float CookingTime;

        /// <summary>
        /// 基础味道值
        /// </summary>
        public float BaseTasteValue;

        /// <summary>
        /// 兼容的烹饪方式列表
        /// </summary>
        public List<CookingMethod> CompatibleCookingMethods;

        /// <summary>
        /// 初始标签
        /// </summary>
        public IngredientTag InitialTags;
    }

    /// <summary>
    /// 厨具配置
    /// </summary>
    [CreateAssetMenu(fileName = "ToolConfig", menuName = "Config/ToolConfig")]
    public class ToolConfig : BaseConfig
    {
        /// <summary>
        /// 厨具类型
        /// </summary>
        public ToolType ToolType;

        /// <summary>
        /// 基础价格
        /// </summary>
        public float BasePrice;

        /// <summary>
        /// 最大等级
        /// </summary>
        public int MaxLevel;

        /// <summary>
        /// 初始等级
        /// </summary>
        public int InitialLevel;

        /// <summary>
        /// 可处理的食材类型列表
        /// </summary>
        public List<IngredientType> CompatibleIngredientTypes;

        /// <summary>
        /// 可执行的烹饪方式列表
        /// </summary>
        public List<CookingMethod> AvailableCookingMethods;

        /// <summary>
        /// 每级提升的效率百分比
        /// </summary>
        public float EfficiencyPerLevel;
    }

    /// <summary>
    /// 顾客配置
    /// </summary>
    [CreateAssetMenu(fileName = "CustomerConfig", menuName = "Config/CustomerConfig")]
    public class CustomerConfig : BaseConfig
    {
        /// <summary>
        /// 顾客类型
        /// </summary>
        public CustomerConfigType CustomerType;

        /// <summary>
        /// 出现概率
        /// </summary>
        [Range(0, 1)]
        public float SpawnProbability;

        /// <summary>
        /// 耐心值（分钟）
        /// </summary>
        public float PatienceDuration;

        /// <summary>
        /// 基础支付金额
        /// </summary>
        public float BasePayment;

        /// <summary>
        /// 对品质的敏感度
        /// </summary>
        [Range(0, 1)]
        public float QualitySensitivity;

        /// <summary>
        /// 偏好的菜品类型列表
        /// </summary>
        public List<DishType> PreferredDishTypes;

        /// <summary>
        /// 可能的订单列表
        /// </summary>
        public List<string> PossibleOrders;
    }

    /// <summary>
    /// 食谱配置
    /// </summary>
    [CreateAssetMenu(fileName = "RecipeConfig", menuName = "Config/RecipeConfig")]
    public class RecipeConfig : BaseConfig
    {
        /// <summary>
        /// 菜品类型
        /// </summary>
        public DishType DishType;

        /// <summary>
        /// 所需食材列表
        /// </summary>
        public List<RecipeIngredient> RequiredIngredients;

        /// <summary>
        /// 烹饪方式
        /// </summary>
        public CookingMethod CookingMethod;

        /// <summary>
        /// 所需厨具
        /// </summary>
        public string RequiredTool;

        /// <summary>
        /// 基础烹饪时间
        /// </summary>
        public float BaseCookingTime;

        /// <summary>
        /// 基础售价
        /// </summary>
        public float BaseSellingPrice;

        /// <summary>
        /// 预期品质
        /// </summary>
        [Range(1, 5)]
        public int ExpectedQuality;
    }

    /// <summary>
    /// 食材状态枚举
    /// </summary>
    public enum IngredientState
    {
        Raw,
        Cut,
        Cooked,
        Fried,
        Boiled,
        Grilled,
        Steamed,
        Baked,
        Mixed,
        Burnt
    }

    /// <summary>
    /// 食谱食材项
    /// </summary>
    [Serializable]
    public class RecipeIngredient
    {
        /// <summary>
        /// 食材名称
        /// </summary>
        public string IngredientName;

        /// <summary>
        /// 所需数量
        /// </summary>
        public int Quantity;

        /// <summary>
        /// 所需状态
        /// </summary>
        public IngredientState RequiredState;
    }
    #endregion
}