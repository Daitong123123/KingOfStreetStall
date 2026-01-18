using UnityEngine;
using System.Collections.Generic;
using Core;
using System.IO;

namespace Systems.RecipeSystem
{
    /// <summary>
    /// 食谱管理器
    /// 负责食谱的加载、存储和匹配
    /// </summary>
    public class RecipeManager : MonoBehaviour
    {
        #region 单例模式
        private static RecipeManager _instance;
        public static RecipeManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject recipeManagerObj = new GameObject("RecipeManager");
                    _instance = recipeManagerObj.AddComponent<RecipeManager>();
                    DontDestroyOnLoad(recipeManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 食谱列表
        /// </summary>
        private List<Recipe> _recipes = new List<Recipe>();
        
        /// <summary>
        /// 食谱字典，用于快速查找
        /// Key: 食谱ID
        /// Value: 食谱对象
        /// </summary>
        private Dictionary<string, Recipe> _recipeDictionary = new Dictionary<string, Recipe>();
        
        /// <summary>
        /// 配置文件路径
        /// </summary>
        private string _recipeConfigPath
        {
            get { return Application.dataPath + "/Config/Recipes.json"; }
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
            
            // 初始化食谱数据
            InitializeRecipes();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化食谱数据
        /// </summary>
        private void InitializeRecipes()
        {
            Debug.Log("Initializing recipes...");
            
            // 从配置文件加载食谱数据
            LoadRecipesFromFile();
            
            // 如果没有配置文件，使用默认食谱数据
            if (_recipes.Count == 0)
            {
                Debug.Log("No recipe config file found, using default recipes");
                InitializeDefaultRecipes();
            }
            
            // 构建食谱字典
            BuildRecipeDictionary();
            
            Debug.Log($"Initialized {_recipes.Count} recipes");
        }
        
        /// <summary>
        /// 初始化默认食谱数据
        /// </summary>
        private void InitializeDefaultRecipes()
        {
            // 创建一些默认食谱
            Recipe basicDish = new Recipe
            {
                RecipeId = "basic_dish",
                Name = "基础料理",
                Description = "简单的基础料理",
                Ingredients = new List<RecipeIngredient>
                {
                    new RecipeIngredient { IngredientId = "rice", Quantity = 1, IsRequired = true },
                    new RecipeIngredient { IngredientId = "vegetable", Quantity = 1, IsRequired = true }
                },
                Effects = new List<RecipeEffect>
                {
                    new RecipeEffect { EffectType = "QualityBonus", EffectValue = 5f },
                    new RecipeEffect { EffectType = "CreativityBonus", EffectValue = 1f }
                },
                BaseQuality = 3,
                CreativityBonus = 0.5f,
                UnlockLevel = 1
            };
            
            Recipe specialDish = new Recipe
            {
                RecipeId = "special_dish",
                Name = "特色料理",
                Description = "具有特色的高级料理",
                Ingredients = new List<RecipeIngredient>
                {
                    new RecipeIngredient { IngredientId = "rice", Quantity = 1, IsRequired = true },
                    new RecipeIngredient { IngredientId = "meat", Quantity = 1, IsRequired = true },
                    new RecipeIngredient { IngredientId = "vegetable", Quantity = 1, IsRequired = true },
                    new RecipeIngredient { IngredientId = "spice", Quantity = 1, IsRequired = false }
                },
                Effects = new List<RecipeEffect>
                {
                    new RecipeEffect { EffectType = "QualityBonus", EffectValue = 10f },
                    new RecipeEffect { EffectType = "CreativityBonus", EffectValue = 2f }
                },
                BaseQuality = 5,
                CreativityBonus = 1.5f,
                UnlockLevel = 3
            };
            
            _recipes.Add(basicDish);
            _recipes.Add(specialDish);
        }
        
        /// <summary>
        /// 从文件加载食谱数据
        /// </summary>
        private void LoadRecipesFromFile()
        {
            try
            {
                if (File.Exists(_recipeConfigPath))
                {
                    string jsonData = File.ReadAllText(_recipeConfigPath);
                    RecipeConfigData configData = JsonUtility.FromJson<RecipeConfigData>(jsonData);
                    _recipes = configData.Recipes;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load recipes from file: " + e.Message);
                _recipes.Clear();
            }
        }
        
        /// <summary>
        /// 构建食谱字典
        /// </summary>
        private void BuildRecipeDictionary()
        {
            _recipeDictionary.Clear();
            foreach (Recipe recipe in _recipes)
            {
                if (!_recipeDictionary.ContainsKey(recipe.RecipeId))
                {
                    _recipeDictionary.Add(recipe.RecipeId, recipe);
                }
            }
        }
        #endregion

        #region 食谱管理
        /// <summary>
        /// 获取所有食谱
        /// </summary>
        /// <returns>所有食谱列表</returns>
        public List<Recipe> GetAllRecipes()
        {
            return new List<Recipe>(_recipes);
        }
        
        /// <summary>
        /// 根据食谱ID获取食谱
        /// </summary>
        /// <param name="recipeId">食谱ID</param>
        /// <returns>食谱对象，如果不存在则返回null</returns>
        public Recipe GetRecipeById(string recipeId)
        {
            if (_recipeDictionary.ContainsKey(recipeId))
            {
                return _recipeDictionary[recipeId];
            }
            return null;
        }
        
        /// <summary>
        /// 获取玩家已解锁的食谱
        /// </summary>
        /// <param name="playerLevel">玩家等级</param>
        /// <returns>已解锁的食谱列表</returns>
        public List<Recipe> GetUnlockedRecipes(int playerLevel)
        {
            return _recipes.FindAll(recipe => recipe.UnlockLevel <= playerLevel);
        }
        #endregion

        #region 食谱匹配
        /// <summary>
        /// 匹配食谱
        /// </summary>
        /// <param name="ingredients">使用的食材列表，格式为：食材ID -> 数量</param>
        /// <returns>匹配结果，包括匹配到的食谱和匹配分数</returns>
        public RecipeMatchResult MatchRecipe(Dictionary<string, int> ingredients)
        {
            RecipeMatchResult bestMatch = new RecipeMatchResult
            {
                Recipe = null,
                MatchScore = 0f,
                IsPerfectMatch = false
            };
            
            // 遍历所有食谱，找到最佳匹配
            foreach (Recipe recipe in _recipes)
            {
                float matchScore = CalculateMatchScore(recipe, ingredients);
                
                if (matchScore > bestMatch.MatchScore)
                {
                    bestMatch.Recipe = recipe;
                    bestMatch.MatchScore = matchScore;
                    bestMatch.IsPerfectMatch = IsPerfectMatch(recipe, ingredients);
                }
            }
            
            return bestMatch;
        }
        
        /// <summary>
        /// 计算食谱匹配分数
        /// </summary>
        /// <param name="recipe">食谱</param>
        /// <param name="ingredients">使用的食材列表</param>
        /// <returns>匹配分数</returns>
        private float CalculateMatchScore(Recipe recipe, Dictionary<string, int> ingredients)
        {
            float score = 0f;
            int matchedRequiredIngredients = 0;
            int totalRequiredIngredients = recipe.Ingredients.FindAll(ing => ing.IsRequired).Count;
            
            // 检查每种食材
            foreach (RecipeIngredient recipeIngredient in recipe.Ingredients)
            {
                if (ingredients.ContainsKey(recipeIngredient.IngredientId))
                {
                    int availableQuantity = ingredients[recipeIngredient.IngredientId];
                    
                    if (availableQuantity >= recipeIngredient.Quantity)
                    {
                        // 匹配到所需数量
                        if (recipeIngredient.IsRequired)
                        {
                            matchedRequiredIngredients++;
                            score += 10f; // 必需食材匹配加分
                        }
                        else
                        {
                            score += 5f; // 可选食材匹配加分
                        }
                    }
                    else
                    {
                        // 部分匹配
                        score += 2f;
                    }
                }
                else if (recipeIngredient.IsRequired)
                {
                    // 缺少必需食材，大幅扣分
                    score -= 15f;
                }
            }
            
            // 计算匹配率
            float requiredMatchRate = totalRequiredIngredients > 0 ? (float)matchedRequiredIngredients / totalRequiredIngredients : 0f;
            
            // 基础匹配分数 = 匹配到的食材分数 * 必需食材匹配率
            return score * requiredMatchRate;
        }
        
        /// <summary>
        /// 检查是否为完美匹配
        /// </summary>
        /// <param name="recipe">食谱</param>
        /// <param name="ingredients">使用的食材列表</param>
        /// <returns>是否为完美匹配</returns>
        private bool IsPerfectMatch(Recipe recipe, Dictionary<string, int> ingredients)
        {
            // 检查所有必需食材都已匹配，且数量足够
            foreach (RecipeIngredient recipeIngredient in recipe.Ingredients)
            {
                if (recipeIngredient.IsRequired)
                {
                    if (!ingredients.ContainsKey(recipeIngredient.IngredientId) || 
                        ingredients[recipeIngredient.IngredientId] < recipeIngredient.Quantity)
                    {
                        return false;
                    }
                }
            }
            
            // 检查没有多余的食材（可选，根据游戏设计调整）
            // 这里简化处理，只要匹配所有必需食材就算完美匹配
            return true;
        }
        #endregion
    }
    
    /// <summary>
    /// 食谱配置数据
    /// </summary>
    [System.Serializable]
    public class RecipeConfigData
    {
        /// <summary>
        /// 食谱列表
        /// </summary>
        public List<Recipe> Recipes;
    }
    
    /// <summary>
    /// 食谱匹配结果
    /// </summary>
    public class RecipeMatchResult
    {
        /// <summary>
        /// 匹配到的食谱
        /// </summary>
        public Recipe Recipe;
        
        /// <summary>
        /// 匹配分数
        /// </summary>
        public float MatchScore;
        
        /// <summary>
        /// 是否为完美匹配
        /// </summary>
        public bool IsPerfectMatch;
    }
}