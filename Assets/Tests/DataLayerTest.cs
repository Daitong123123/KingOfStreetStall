using UnityEngine;
using Data;
using Systems.RecipeSystem;
using Core;
using System.Collections.Generic;

/// <summary>
/// 数据层测试脚本
/// 用于测试存档系统和食谱系统的功能
/// </summary>
public class DataLayerTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Data Layer Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 测试存档系统
        TestSaveSystem();
        
        // 测试食谱系统
        TestRecipeSystem();
        
        Debug.Log("=== Data Layer Test Completed ===");
    }
    
    /// <summary>
    /// 初始化系统
    /// </summary>
    private void InitializeSystems()
    {
        Debug.Log("\n--- Initializing Systems ---");
        
        // 初始化EventManager
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
        Debug.Log("✓ EventManager initialized");
        
        // 初始化PlayerDataManager
        if (PlayerDataManager.Instance == null)
        {
            GameObject playerDataManagerObj = new GameObject("PlayerDataManager");
            playerDataManagerObj.AddComponent<PlayerDataManager>();
        }
        Debug.Log("✓ PlayerDataManager initialized");
        
        // 初始化SaveManager
        if (SaveManager.Instance == null)
        {
            GameObject saveManagerObj = new GameObject("SaveManager");
            saveManagerObj.AddComponent<SaveManager>();
        }
        Debug.Log("✓ SaveManager initialized");
        
        // 初始化RecipeManager
        if (RecipeManager.Instance == null)
        {
            GameObject recipeManagerObj = new GameObject("RecipeManager");
            recipeManagerObj.AddComponent<RecipeManager>();
        }
        Debug.Log("✓ RecipeManager initialized");
        
        // 初始化GameManager
        if (GameManager.Instance == null)
        {
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
        }
        Debug.Log("✓ GameManager initialized");
    }
    
    /// <summary>
    /// 测试存档系统
    /// </summary>
    private void TestSaveSystem()
    {
        Debug.Log("\n--- Testing Save System ---");
        
        // 获取PlayerDataManager实例
        PlayerDataManager playerDataManager = PlayerDataManager.Instance;
        
        // 保存初始数据
        int initialGold = playerDataManager.Gold;
        int initialLevel = playerDataManager.Level;
        int initialExperience = playerDataManager.CurrentExperience;
        
        Debug.Log($"Initial Data: Gold={initialGold}, Level={initialLevel}, Experience={initialExperience}");
        
        // 修改数据
        playerDataManager.AddGold(500);
        playerDataManager.AddExperience(100);
        
        Debug.Log($"Modified Data: Gold={playerDataManager.Gold}, Level={playerDataManager.Level}, Experience={playerDataManager.CurrentExperience}");
        
        // 使用GameManager保存游戏
        GameManager.Instance.SaveGame();
        Debug.Log("✓ Game saved using GameManager");
        
        // 重置数据
        playerDataManager.InitializeDefaultData();
        Debug.Log($"Reset Data: Gold={playerDataManager.Gold}, Level={playerDataManager.Level}, Experience={playerDataManager.CurrentExperience}");
        
        // 使用GameManager加载游戏
        GameManager.Instance.LoadGame();
        Debug.Log("✓ Game loaded using GameManager");
        
        // 验证加载后的数据
        Debug.Log($"Loaded Data: Gold={playerDataManager.Gold}, Level={playerDataManager.Level}, Experience={playerDataManager.CurrentExperience}");
        
        if (playerDataManager.Gold == initialGold + 500)
        {
            Debug.Log("✓ Gold data loaded correctly");
        }
        else
        {
            Debug.LogError("✗ Gold data loaded incorrectly");
        }
        
        Debug.Log("✓ Save System Test Completed");
    }
    
    /// <summary>
    /// 测试食谱系统
    /// </summary>
    private void TestRecipeSystem()
    {
        Debug.Log("\n--- Testing Recipe System ---");
        
        // 获取RecipeManager实例
        RecipeManager recipeManager = RecipeManager.Instance;
        
        // 获取所有食谱
        List<Recipe> allRecipes = recipeManager.GetAllRecipes();
        Debug.Log($"Total recipes: {allRecipes.Count}");
        
        // 显示所有食谱信息
        foreach (Recipe recipe in allRecipes)
        {
            Debug.Log($"Recipe: {recipe.Name} (ID: {recipe.RecipeId}), Unlock Level: {recipe.UnlockLevel}");
            
            // 显示食材需求
            Debug.Log("  Ingredients:");
            foreach (Systems.RecipeSystem.RecipeIngredient ingredient in recipe.Ingredients)
            {
                Debug.Log($"    - {ingredient.IngredientId}: {ingredient.Quantity} (Required: {ingredient.IsRequired})");
            }
            
            // 显示食谱效果
            Debug.Log("  Effects:");
            foreach (Systems.RecipeSystem.RecipeEffect effect in recipe.Effects)
            {
                Debug.Log($"    - {effect.EffectType}: {effect.EffectValue}");
            }
        }
        
        // 测试食谱匹配
        Debug.Log("\n--- Testing Recipe Matching ---");
        
        // 测试基础料理匹配
        Dictionary<string, int> basicIngredients = new Dictionary<string, int>
        {
            { "rice", 1 },
            { "vegetable", 1 }
        };
        
        RecipeMatchResult basicMatch = recipeManager.MatchRecipe(basicIngredients);
        Debug.Log($"Basic Match - Recipe: {basicMatch.Recipe?.Name}, Score: {basicMatch.MatchScore:F2}, Perfect: {basicMatch.IsPerfectMatch}");
        
        // 测试特色料理匹配
        Dictionary<string, int> specialIngredients = new Dictionary<string, int>
        {
            { "rice", 1 },
            { "meat", 1 },
            { "vegetable", 1 },
            { "spice", 1 }
        };
        
        RecipeMatchResult specialMatch = recipeManager.MatchRecipe(specialIngredients);
        Debug.Log($"Special Match - Recipe: {specialMatch.Recipe?.Name}, Score: {specialMatch.MatchScore:F2}, Perfect: {specialMatch.IsPerfectMatch}");
        
        // 测试不完整的食材匹配
        Dictionary<string, int> incompleteIngredients = new Dictionary<string, int>
        {
            { "rice", 1 }
        };
        
        RecipeMatchResult incompleteMatch = recipeManager.MatchRecipe(incompleteIngredients);
        Debug.Log($"Incomplete Match - Recipe: {incompleteMatch.Recipe?.Name}, Score: {incompleteMatch.MatchScore:F2}, Perfect: {incompleteMatch.IsPerfectMatch}");
        
        // 测试食谱获取
        Recipe recipeById = recipeManager.GetRecipeById("basic_dish");
        if (recipeById != null)
        {
            Debug.Log($"✓ Recipe by ID found: {recipeById.Name}");
        }
        else
        {
            Debug.LogError("✗ Recipe by ID not found");
        }
        
        // 测试解锁食谱获取
        List<Recipe> unlockedRecipes = recipeManager.GetUnlockedRecipes(2);
        Debug.Log($"Unlocked recipes at level 2: {unlockedRecipes.Count}");
        foreach (Recipe recipe in unlockedRecipes)
        {
            Debug.Log($"  - {recipe.Name} (Unlock Level: {recipe.UnlockLevel})");
        }
        
        Debug.Log("✓ Recipe System Test Completed");
    }
}