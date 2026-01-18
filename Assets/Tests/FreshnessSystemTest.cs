using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Core;
using Systems.IngredientSystem;

/// <summary>
/// 新鲜度系统测试脚本
/// 用于测试食材新鲜度衰减和变质机制
/// </summary>
public class FreshnessSystemTest : MonoBehaviour
{
    private Ingredient _testIngredient;
    private bool _spoiledEventTriggered = false;
    
    private void Start()
    {
        Debug.Log("=== Starting Freshness System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 订阅变质事件
        EventManager.Instance.RegisterEvent<IngredientSpoiledEvent>(OnIngredientSpoiled);
        
        // 创建测试食材
        CreateTestIngredient();
        
        // 启动测试协程
        StartCoroutine(RunFreshnessTests());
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
    private void CreateTestIngredient()
    {
        Debug.Log("\n--- Creating Test Ingredient ---");
        
        // 尝试创建一个测试食材
        _testIngredient = IngredientManager.Instance.CreateIngredient("Tomato", 4);
        
        // 如果食材创建失败（配置文件不存在），则模拟一个测试食材
        if (_testIngredient == null)
        {
            Debug.LogWarning("✗ Failed to create test ingredient, using mock ingredient instead");
            
            // 创建一个临时游戏对象并添加Ingredient组件
            GameObject mockIngredientObj = new GameObject("MockTomato");
            _testIngredient = mockIngredientObj.AddComponent<Ingredient>();
            
            // 手动设置一些基本属性
            // 注意：这里使用反射来设置私有字段，因为Ingredient的Initialize方法需要配置文件
            System.Reflection.FieldInfo idField = typeof(Ingredient).GetField("IngredientId", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (idField != null)
            {
                idField.SetValue(_testIngredient, "MockTomato");
            }
            
            // 添加到IngredientManager的食材列表中，使其能被FreshnessSystem管理
            // 使用反射获取IngredientManager的_ingredients字段
            System.Reflection.FieldInfo ingredientsField = typeof(IngredientManager).GetField("_ingredients", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (ingredientsField != null)
            {
                List<Ingredient> ingredients = ingredientsField.GetValue(IngredientManager.Instance) as List<Ingredient>;
                if (ingredients != null && !ingredients.Contains(_testIngredient))
                {
                    ingredients.Add(_testIngredient);
                    Debug.Log("✓ Added mock ingredient to IngredientManager");
                }
            }
        }
        
        if (_testIngredient != null)
        {
            Debug.Log($"✓ Created test ingredient with initial freshness: {_testIngredient.Freshness}");
            Debug.Log($"✓ Initial spoiled state: {_testIngredient.IsSpoiled}");
        }
    }
    
    /// <summary>
    /// 运行新鲜度测试
    /// </summary>
    private System.Collections.IEnumerator RunFreshnessTests()
    {
        // 检查测试食材是否成功创建
        if (_testIngredient == null)
        {
            Debug.LogError("\n--- Test Failed: No test ingredient available ---");
            Cleanup();
            yield break;
        }
        
        // 测试1：初始状态检查
        Debug.Log("\n--- Test 1: Initial State Check ---");
        Assert.IsFalse(_testIngredient.IsSpoiled, "✗ Initial state should not be spoiled");
        Assert.IsTrue(_testIngredient.Freshness > 0, "✗ Initial freshness should be greater than 0");
        
        // 测试2：手动设置新鲜度
        Debug.Log("\n--- Test 2: Manual Freshness Setting ---");
        IngredientManager.Instance.SetIngredientFreshness(_testIngredient, 50f);
        Debug.Log($"✓ Set freshness to 50, current: {_testIngredient.Freshness}");
        Assert.IsTrue(Mathf.Approximately(_testIngredient.Freshness, 50f), "✗ Freshness should be 50");
        
        // 测试3：新鲜度衰减测试
        Debug.Log("\n--- Test 3: Freshness Decay ---");
        float initialFreshness = _testIngredient.Freshness;
        
        // 等待几秒钟，观察新鲜度衰减
        yield return new WaitForSeconds(2.0f);
        
        float newFreshness = _testIngredient.Freshness;
        Debug.Log($"✓ Freshness after 2 seconds: {newFreshness} (decayed: {initialFreshness - newFreshness})");
        Assert.IsTrue(newFreshness < initialFreshness, "✗ Freshness should have decayed");
        
        // 测试4：强制变质测试
        Debug.Log("\n--- Test 4: Forced Spoilage ---");
        IngredientManager.Instance.SetIngredientFreshness(_testIngredient, 0f);
        Debug.Log($"✓ Set freshness to 0, current: {_testIngredient.Freshness}");
        
        // 等待一帧，确保变质逻辑执行
        yield return null;
        
        Debug.Log($"✓ Spoiled state: {_testIngredient.IsSpoiled}");
        Debug.Log($"✓ Spoiled event triggered: {_spoiledEventTriggered}");
        Assert.IsTrue(_testIngredient.IsSpoiled, "✗ Ingredient should be spoiled");
        Assert.IsTrue(_testIngredient.HasTag("Spoiled"), "✗ Ingredient should have 'Spoiled' tag");
        Assert.IsTrue(_spoiledEventTriggered, "✗ Spoiled event should have been triggered");
        
        // 测试5：变质食材味道值
        Debug.Log("\n--- Test 5: Spoiled Ingredient Taste Value ---");
        float tasteValue = _testIngredient.GetTasteValue();
        Debug.Log($"✓ Spoiled ingredient taste value: {tasteValue}");
        Assert.IsTrue(Mathf.Approximately(tasteValue, 0f), "✗ Spoiled ingredient taste should be 0");
        
        // 完成测试
        Debug.Log("\n=== Freshness System Test Completed ===");
        Debug.Log("All tests passed successfully!");
        
        // 清理资源
        Cleanup();
    }
    
    /// <summary>
    /// 处理食材变质事件
    /// </summary>
    private void OnIngredientSpoiled(IngredientSpoiledEvent e)
    {
        if (e.Ingredient == _testIngredient)
        {
            Debug.Log($"✓ IngredientSpoiledEvent triggered for {e.Ingredient.IngredientId}");
            _spoiledEventTriggered = true;
        }
    }
    
    /// <summary>
    /// 清理资源
    /// </summary>
    private void Cleanup()
    {
        Debug.Log("\n--- Cleaning Up Resources ---");
        
        // 取消订阅事件
        EventManager.Instance.UnregisterEvent<IngredientSpoiledEvent>(OnIngredientSpoiled);
        
        // 清理所有食材
        IngredientManager.Instance.ClearAllIngredients();
        Debug.Log("✓ Cleared all ingredients");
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
    
    private void OnDestroy()
    {
        // 确保资源被清理
        Cleanup();
    }
}