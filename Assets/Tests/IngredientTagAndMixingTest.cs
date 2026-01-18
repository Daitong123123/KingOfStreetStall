using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Core;
using Systems.IngredientSystem;
using Data;

/// <summary>
/// 食材标签和混合系统测试脚本
/// 用于测试食材标签系统和食材混合系统的功能
/// </summary>
public class IngredientTagAndMixingTest : MonoBehaviour
{
    private List<Ingredient> _testIngredients = new List<Ingredient>();
    private bool _mixedEventTriggered = false;
    
    private void Start()
    {
        Debug.Log("=== Starting Ingredient Tag and Mixing System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 订阅混合事件
        EventManager.Instance.RegisterEvent<IngredientMixedEvent>(OnIngredientMixed);
        
        // 测试标签系统
        TestTagSystem();
        
        // 测试标签效果
        TestTagEffects();
        
        // 测试混合系统
        TestMixingSystem();
        
        // 清理资源
        Cleanup();
        
        Debug.Log("=== Ingredient Tag and Mixing System Test Completed ===");
    }
    
    /// <summary>
    /// 初始化系统
    /// </summary>
    private void InitializeSystems()
    {
        Debug.Log("\n--- Initializing Systems ---");
        
        // 初始化食材系统
        IngredientManager.Instance.Initialize();
        Debug.Log("✓ IngredientSystem initialized");
    }
    
    /// <summary>
    /// 创建测试食材
    /// </summary>
    private Ingredient CreateTestIngredient(string ingredientId, int quality = 3)
    {
        // 尝试创建实际食材
        Ingredient ingredient = IngredientManager.Instance.CreateIngredient(ingredientId, quality);
        
        // 如果创建失败，使用模拟食材
        if (ingredient == null)
        {
            Debug.LogWarning($"✗ Failed to create {ingredientId}, using mock ingredient instead");
            
            // 创建模拟食材
            GameObject mockObj = new GameObject($"Mock_{ingredientId}");
            ingredient = mockObj.AddComponent<Ingredient>();
            
            // 直接调用Initialize方法初始化
            ingredient.Initialize(ingredientId, quality);
            
            // 添加到IngredientManager
            System.Reflection.FieldInfo ingredientsField = typeof(IngredientManager).GetField("_ingredients", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (ingredientsField != null)
            {
                List<Ingredient> ingredients = ingredientsField.GetValue(IngredientManager.Instance) as List<Ingredient>;
                if (ingredients != null && !ingredients.Contains(ingredient))
                {
                    ingredients.Add(ingredient);
                }
            }
        }
        
        if (ingredient != null)
        {
            _testIngredients.Add(ingredient);
        }
        
        return ingredient;
    }
    
    /// <summary>
    /// 测试标签系统
    /// </summary>
    private void TestTagSystem()
    {
        Debug.Log("\n--- Testing Tag System ---");
        
        // 创建测试食材
        Ingredient tomato = CreateTestIngredient("Tomato", 4);
        if (tomato == null)
        {
            Debug.LogError("✗ Failed to create test ingredient");
            return;
        }
        
        // 测试添加标签
        Debug.Log("\n1. Testing Tag Addition:");
        IngredientManager.Instance.AddTagToIngredient(tomato, "Fresh");
        IngredientManager.Instance.AddTagToIngredient(tomato, "Cut");
        
        Assert.IsTrue(tomato.HasTag("Fresh"), "✗ Tomato should have 'Fresh' tag");
        Assert.IsTrue(tomato.HasTag("Cut"), "✗ Tomato should have 'Cut' tag");
        
        // 测试检查单个标签
        Debug.Log("\n2. Testing Single Tag Check:");
        bool hasFreshTag = tomato.HasTag("Fresh");
        bool hasSpoiledTag = tomato.HasTag("Spoiled");
        Debug.Log($"✓ Has 'Fresh' tag: {hasFreshTag}");
        Debug.Log($"✓ Has 'Spoiled' tag: {hasSpoiledTag}");
        
        Assert.IsTrue(hasFreshTag, "✗ Tomato should have 'Fresh' tag");
        Assert.IsFalse(hasSpoiledTag, "✗ Tomato should not have 'Spoiled' tag");
        
        // 测试HasAllTags
        Debug.Log("\n3. Testing HasAllTags:");
        bool hasAllTags = tomato.HasAllTags(new[] { "Fresh", "Cut" });
        bool hasAllTagsFalse = tomato.HasAllTags(new[] { "Fresh", "Cooked" });
        Debug.Log($"✓ Has all tags (Fresh, Cut): {hasAllTags}");
        Debug.Log($"✓ Has all tags (Fresh, Cooked): {hasAllTagsFalse}");
        
        Assert.IsTrue(hasAllTags, "✗ Tomato should have all tags: Fresh, Cut");
        Assert.IsFalse(hasAllTagsFalse, "✗ Tomato should not have all tags: Fresh, Cooked");
        
        // 测试HasAnyTag
        Debug.Log("\n4. Testing HasAnyTag:");
        bool hasAnyTag = tomato.HasAnyTag(new[] { "Cooked", "Cut" });
        bool hasAnyTagFalse = tomato.HasAnyTag(new[] { "Fried", "Boiled" });
        Debug.Log($"✓ Has any tag (Cooked, Cut): {hasAnyTag}");
        Debug.Log($"✓ Has any tag (Fried, Boiled): {hasAnyTagFalse}");
        
        Assert.IsTrue(hasAnyTag, "✗ Tomato should have any tag: Cooked, Cut");
        Assert.IsFalse(hasAnyTagFalse, "✗ Tomato should not have any tag: Fried, Boiled");
        
        // 测试移除标签
        Debug.Log("\n5. Testing Tag Removal:");
        IngredientManager.Instance.RemoveTagFromIngredient(tomato, "Fresh");
        bool stillHasFreshTag = tomato.HasTag("Fresh");
        Debug.Log($"✓ Has 'Fresh' tag after removal: {stillHasFreshTag}");
        
        Assert.IsFalse(stillHasFreshTag, "✗ Tomato should not have 'Fresh' tag after removal");
    }
    
    /// <summary>
    /// 测试标签效果
    /// </summary>
    private void TestTagEffects()
    {
        Debug.Log("\n--- Testing Tag Effects ---");
        
        // 创建测试食材
        Ingredient tomato = CreateTestIngredient("Tomato", 4);
        if (tomato == null)
        {
            Debug.LogError("✗ Failed to create test ingredient");
            return;
        }
        
        // 添加各种标签
        tomato.AddTag("Fresh");
        tomato.AddTag("Cut");
        tomato.AddTag("Cooked");
        
        // 测试标签组合效果
        Debug.Log("\n1. Testing Tag Combination Effect:");
        string combinationEffect = tomato.GetTagCombinationEffect();
        Debug.Log($"✓ Tag combination effect: {combinationEffect}");
        
        // 测试标签对味道值的影响
        Debug.Log("\n2. Testing Tag Affected Taste Value:");
        float baseTaste = 50f;
        float tasteWithTags = tomato.GetTagAffectedValue(baseTaste, "Taste");
        Debug.Log($"✓ Base taste: {baseTaste}");
        Debug.Log($"✓ Taste with tags: {tasteWithTags}");
        
        // 测试标签对新鲜度衰减的影响
        Debug.Log("\n3. Testing Tag Affected Freshness Decay:");
        float baseDecay = 1.0f;
        float decayWithTags = tomato.GetTagAffectedValue(baseDecay, "FreshnessDecay");
        Debug.Log($"✓ Base freshness decay: {baseDecay}");
        Debug.Log($"✓ Freshness decay with tags: {decayWithTags}");
        
        // 测试标签对烹饪时间的影响
        Debug.Log("\n4. Testing Tag Affected Cooking Time:");
        float baseCookingTime = 10.0f;
        float cookingTimeWithTags = tomato.GetTagAffectedValue(baseCookingTime, "CookingTime");
        Debug.Log($"✓ Base cooking time: {baseCookingTime}");
        Debug.Log($"✓ Cooking time with tags: {cookingTimeWithTags}");
    }
    
    /// <summary>
    /// 测试混合系统
    /// </summary>
    private void TestMixingSystem()
    {
        Debug.Log("\n--- Testing Mixing System ---");
        
        // 创建测试食材
        Ingredient tomato = CreateTestIngredient("Tomato", 4);
        Ingredient potato = CreateTestIngredient("Potato", 3);
        Ingredient beef = CreateTestIngredient("Beef", 5);
        
        if (tomato == null || potato == null || beef == null)
        {
            Debug.LogError("✗ Failed to create test ingredients");
            return;
        }
        
        // 测试基本混合功能（两个食材）
        Debug.Log("\n1. Testing Basic Mixing (2 ingredients):");
        List<Ingredient> twoIngredients = new List<Ingredient> { tomato, potato };
        MixedResult result1 = IngredientManager.Instance.MixIngredients(twoIngredients);
        Debug.Log($"✓ Mixing result: {result1.Message}");
        Debug.Log($"✓ Success: {result1.Success}");
        
        Assert.IsTrue(result1.Success, "✗ Basic mixing should succeed");
        
        // 重置测试食材列表
        _testIngredients.Clear();
        
        // 创建新的测试食材用于下一个测试
        Ingredient tomato2 = CreateTestIngredient("Tomato", 4);
        Ingredient potato2 = CreateTestIngredient("Potato", 3);
        Ingredient beef2 = CreateTestIngredient("Beef", 5);
        
        // 测试三个食材混合
        Debug.Log("\n2. Testing Mixing with 3 ingredients:");
        List<Ingredient> threeIngredients = new List<Ingredient> { tomato2, potato2, beef2 };
        MixedResult result2 = IngredientManager.Instance.MixIngredients(threeIngredients);
        Debug.Log($"✓ Mixing result: {result2.Message}");
        Debug.Log($"✓ Success: {result2.Success}");
        
        Assert.IsTrue(result2.Success, "✗ Mixing with 3 ingredients should succeed");
        
        // 测试混合事件触发
        Debug.Log("\n3. Testing Mixed Event:");
        Debug.Log($"✓ Mixed event triggered: {_mixedEventTriggered}");
        
        // 测试混合结果
        if (result2.ResultIngredient != null)
        {
            Debug.Log("\n4. Testing Mixed Result:");
            Debug.Log($"✓ Result ingredient: {result2.ResultIngredient.IngredientId}");
            Debug.Log($"✓ Result state: {result2.ResultIngredient.CurrentState}");
            Debug.Log($"✓ Result tags: {string.Join(", ", result2.ResultIngredient.Tags)}");
            
            Assert.IsTrue(result2.ResultIngredient.HasTag("Mixed"), "✗ Result should have 'Mixed' tag");
            Assert.IsTrue(result2.ResultIngredient.HasTag("Dish"), "✗ Result should have 'Dish' tag");
        }
    }
    
    /// <summary>
    /// 处理食材混合事件
    /// </summary>
    private void OnIngredientMixed(IngredientMixedEvent e)
    {
        Debug.Log($"✓ IngredientMixedEvent triggered: {e.Result.Message}");
        _mixedEventTriggered = true;
    }
    
    /// <summary>
    /// 清理资源
    /// </summary>
    private void Cleanup()
    {
        Debug.Log("\n--- Cleaning Up Resources ---");
        
        // 取消订阅事件
        EventManager.Instance.UnregisterEvent<IngredientMixedEvent>(OnIngredientMixed);
        
        // 清理所有食材
        IngredientManager.Instance.ClearAllIngredients();
        Debug.Log("✓ Cleared all ingredients");
        
        // 清理测试食材列表
        _testIngredients.Clear();
    }
    
    /// <summary>
    /// 断言工具类
    /// </summary>
    private static class Assert
    {
        public static void IsTrue(bool condition, string errorMessage)
        {
            if (!condition)
            {
                Debug.LogError(errorMessage);
            }
            else
            {
                Debug.Log("✓ Test passed");
            }
        }
        
        public static void IsFalse(bool condition, string errorMessage)
        {
            IsTrue(!condition, errorMessage);
        }
    }
}
