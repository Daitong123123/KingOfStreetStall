using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;
using Systems.IngredientSystem;
using Systems.CookingSystem;
using Systems.ToolSystem;

/// <summary>
/// 烹饪系统测试
/// 测试烹饪时间计算、烤制动作和烹饪质量计算功能
/// </summary>
public class CookingSystemTest : MonoBehaviour
{
    #region 测试配置
    // 测试食材列表
    private List<Ingredient> _testIngredients = new List<Ingredient>();
    
    // 测试厨具列表
    private List<Tool> _testTools = new List<Tool>();
    
    // 事件监听器计数
    private int _cookingCompletedEventCount = 0;
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("=== Starting Cooking System Test ===");
        
        // 注册事件监听器
        RegisterEventListeners();
        
        // 初始化系统
        InitializeSystems();
        
        // 运行测试
        TestCookingTimeCalculation();
        TestGrillingAction();
        TestCookingQualityCalculation();
        
        // 清理资源
        Cleanup();
        
        Debug.Log("=== Cooking System Test Completed ===");
    }
    
    private void OnDestroy()
    {
        // 注销事件监听器
        UnregisterEventListeners();
    }
    #endregion

    #region 系统初始化
    /// <summary>
    /// 初始化测试所需的系统
    /// </summary>
    private void InitializeSystems()
    {
        Debug.Log("\n--- Initializing Systems ---");
        
        // 确保核心系统已初始化
        if (EventManager.Instance == null)
        {
            new GameObject("EventManager").AddComponent<EventManager>();
        }
        
        // 确保IngredientManager已初始化
        if (IngredientManager.Instance == null)
        {
            new GameObject("IngredientManager").AddComponent<IngredientManager>();
        }
        
        // 确保CookingManager已初始化
        if (CookingManager.Instance == null)
        {
            new GameObject("CookingManager").AddComponent<CookingManager>();
        }
        
        // 确保ToolManager已初始化
        if (ToolManager.Instance == null)
        {
            new GameObject("ToolManager").AddComponent<ToolManager>();
        }
        
        // 初始化IngredientManager
        IngredientManager.Instance.Initialize();
        
        Debug.Log("✓ All systems initialized");
    }
    #endregion

    #region 事件处理
    /// <summary>
    /// 注册事件监听器
    /// </summary>
    private void RegisterEventListeners()
    {
        EventManager.Instance.RegisterEvent<CookingCompletedEvent>(OnCookingCompleted);
        Debug.Log("Registered listener for event: CookingCompletedEvent");
    }
    
    /// <summary>
    /// 注销事件监听器
    /// </summary>
    private void UnregisterEventListeners()
    {
        EventManager.Instance.UnregisterEvent<CookingCompletedEvent>(OnCookingCompleted);
        Debug.Log("Unregistered listener for event: CookingCompletedEvent");
    }
    
    /// <summary>
    /// 烹饪完成事件处理
    /// </summary>
    private void OnCookingCompleted(CookingCompletedEvent e)
    {
        _cookingCompletedEventCount++;
        Debug.Log($"✓ CookingCompletedEvent triggered: {e.CookingAction.CookingMethod} {e.Ingredient.IngredientId}, WasCanceled: {e.WasCanceled}");
    }
    #endregion

    #region 测试辅助方法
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
    /// 创建测试厨具
    /// </summary>
    private Tool CreateTestTool(string toolId, int level = 1)
    {
        // 尝试创建实际厨具
        Tool tool = ToolManager.Instance.CreateTool(toolId);
        
        // 如果创建失败，使用模拟厨具
        if (tool == null)
        {
            Debug.LogWarning($"✗ Failed to create {toolId}, using mock tool instead");
            
            // 创建模拟厨具
            GameObject mockObj = new GameObject($"Mock_{toolId}");
            tool = mockObj.AddComponent<Tool>();
            
            // 直接调用Initialize方法初始化
            tool.Initialize(toolId);
            
            // 设置厨具等级
            if (level > 1)
            {
                // 使用反射设置等级
                System.Reflection.FieldInfo levelField = typeof(Tool).GetField("_currentLevel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (levelField != null)
                {
                    levelField.SetValue(tool, level);
                }
            }
            
            // 为模拟工具添加适当的烹饪方法和兼容食材类型
            // 根据工具ID添加相应的烹饪方法
            switch (toolId.ToLower())
            {
                case "grill":
                    // 烤架支持烤制方法
                    tool.AvailableCookingMethods.Add("Grill");
                    // 添加兼容的食材类型
                    tool.CompatibleIngredientTypes.Add("Meat");
                    tool.CompatibleIngredientTypes.Add("Vegetable");
                    break;
                case "pan":
                    // 平底锅支持煎、炒等方法
                    tool.AvailableCookingMethods.Add("Fry");
                    tool.AvailableCookingMethods.Add("StirFry");
                    tool.AvailableCookingMethods.Add("Cook");
                    // 添加兼容的食材类型
                    tool.CompatibleIngredientTypes.Add("All");
                    break;
                default:
                    // 默认支持所有烹饪方法和食材类型
                    tool.AvailableCookingMethods.Add("Grill");
                    tool.AvailableCookingMethods.Add("Fry");
                    tool.AvailableCookingMethods.Add("Boil");
                    tool.AvailableCookingMethods.Add("StirFry");
                    tool.AvailableCookingMethods.Add("Cook");
                    tool.CompatibleIngredientTypes.Add("All");
                    break;
            }
            
            // 添加到ToolManager
            System.Reflection.FieldInfo toolsField = typeof(ToolManager).GetField("_tools", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (toolsField != null)
            {
                List<Tool> tools = toolsField.GetValue(ToolManager.Instance) as List<Tool>;
                if (tools != null && !tools.Contains(tool))
                {
                    tools.Add(tool);
                }
            }
        }
        else
        {
            // 设置厨具等级
            if (level > 1)
            {
                // 使用反射设置等级
                System.Reflection.FieldInfo levelField = typeof(Tool).GetField("_currentLevel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (levelField != null)
                {
                    levelField.SetValue(tool, level);
                }
            }
        }
        
        if (tool != null)
        {
            _testTools.Add(tool);
        }
        
        return tool;
    }
    #endregion

    #region 测试用例
    /// <summary>
    /// 测试烹饪时间计算
    /// </summary>
    private void TestCookingTimeCalculation()
    {
        Debug.Log("\n--- Testing Cooking Time Calculation ---");
        
        // 创建测试食材
        Ingredient tomato = CreateTestIngredient("Tomato", 4);
        Ingredient beef = CreateTestIngredient("Beef", 5);
        
        // 创建测试厨具（虽然当前烹饪时间计算不直接使用厨具，但预留接口）
        Tool pan = CreateTestTool("Pan", 2);
        
        // 测试1: 基本烹饪时间计算
        Debug.Log("\n1. Testing Basic Cooking Time Calculation:");
        
        float tomatoFryTime = CookingManager.Instance.GetCookingTime(tomato, "Fry");
        float beefGrillTime = CookingManager.Instance.GetCookingTime(beef, "Grill");
        
        Debug.Log($"✓ Tomato fry time: {tomatoFryTime} seconds");
        Debug.Log($"✓ Beef grill time: {beefGrillTime} seconds");
        
        // 验证时间在合理范围内
        Assert.IsTrue(tomatoFryTime >= 0.5f && tomatoFryTime <= 10.0f, "Tomato fry time should be between 0.5 and 10 seconds");
        Assert.IsTrue(beefGrillTime >= 0.5f && beefGrillTime <= 10.0f, "Beef grill time should be between 0.5 and 10 seconds");
        
        // 测试2: 标签对烹饪时间的影响
        Debug.Log("\n2. Testing Tag Effects on Cooking Time:");
        
        // 记录原始时间
        float originalTime = CookingManager.Instance.GetCookingTime(tomato, "Boil");
        
        // 添加Cut标签，应该减少烹饪时间
        tomato.AddTag("Cut");
        float cutTime = CookingManager.Instance.GetCookingTime(tomato, "Boil");
        
        Debug.Log($"✓ Original boil time: {originalTime} seconds");
        Debug.Log($"✓ Boil time with Cut tag: {cutTime} seconds");
        
        // 验证Cut标签减少了烹饪时间
        Assert.IsTrue(cutTime < originalTime, "Cut tag should reduce cooking time");
        
        // 测试3: 不同烹饪方式的时间差异
        Debug.Log("\n3. Testing Different Cooking Methods:");
        
        float tomatoGrillTime = CookingManager.Instance.GetCookingTime(tomato, "Grill");
        float tomatoBoilTime = CookingManager.Instance.GetCookingTime(tomato, "Boil");
        float tomatoStirFryTime = CookingManager.Instance.GetCookingTime(tomato, "StirFry");
        
        Debug.Log($"✓ Tomato grill time: {tomatoGrillTime} seconds");
        Debug.Log($"✓ Tomato boil time: {tomatoBoilTime} seconds");
        Debug.Log($"✓ Tomato stir-fry time: {tomatoStirFryTime} seconds");
        
        // 验证不同烹饪方式有不同的时间
        Assert.IsFalse(Mathf.Approximately(tomatoGrillTime, tomatoBoilTime), "Different cooking methods should have different times");
        Assert.IsFalse(Mathf.Approximately(tomatoBoilTime, tomatoStirFryTime), "Different cooking methods should have different times");
        
        Debug.Log("✓ All cooking time calculation tests passed!");
    }
    
    /// <summary>
    /// 测试烤制动作
    /// </summary>
    private void TestGrillingAction()
    {
        Debug.Log("\n--- Testing Grilling Action ---");
        
        // 创建测试食材和厨具
        Ingredient chicken = CreateTestIngredient("Chicken", 3);
        Tool grill = CreateTestTool("Grill", 2);
        
        // 测试1: 烤制动作创建
        Debug.Log("\n1. Testing Grilling Action Creation:");
        
        ICookingAction grillingAction = CookingManager.Instance.StartCooking(chicken, grill, "Grill");
        
        Assert.IsNotNull(grillingAction, "Grilling action should be created successfully");
        Assert.AreEqual("Grill", grillingAction.CookingMethod, "Cooking method should be Grill");
        Assert.AreEqual(chicken, grillingAction.Ingredient, "Ingredient should match");
        Assert.AreEqual(grill, grillingAction.Tool, "Tool should match");
        
        Debug.Log("✓ Grilling action created successfully");
        
        // 测试2: 烤制动作执行（这里只验证创建，不实际等待执行完成）
        Debug.Log("\n2. Testing Grilling Action Execution:");
        
        // 模拟执行烤制动作（实际执行会在Update中进行）
        grillingAction.Execute();
        
        Debug.Log("✓ Grilling action executed");
        
        // 测试3: 直接调用Grill方法
        Debug.Log("\n3. Testing Direct Grill Method:");
        
        Ingredient pork = CreateTestIngredient("Pork", 4);
        pork.Grill();
        
        Assert.AreEqual(IngredientState.Cooked, pork.CurrentState, "Ingredient state should be Cooked after grilling");
        Assert.IsTrue(pork.HasTag("Grilled"), "Ingredient should have Grilled tag after grilling");
        
        Debug.Log("✓ Direct Grill method works correctly");
        
        Debug.Log("✓ All grilling action tests passed!");
    }
    
    /// <summary>
    /// 测试烹饪质量计算
    /// </summary>
    private void TestCookingQualityCalculation()
    {
        Debug.Log("\n--- Testing Cooking Quality Calculation ---");
        
        // 创建测试食材和厨具
        Ingredient tomato = CreateTestIngredient("Tomato", 4);
        Ingredient beef = CreateTestIngredient("Beef", 5);
        Ingredient spoiledIngredient = CreateTestIngredient("SpoiledFood", 1);
        
        Tool highLevelGrill = CreateTestTool("Grill", 5); // 高级烤架
        Tool lowLevelPan = CreateTestTool("Pan", 1); // 低级平底锅
        
        // 标记食材为变质
        spoiledIngredient.AddTag("Spoiled");
        
        // 测试1: 完美烹饪质量（时间准确，高级厨具，优质食材）
        Debug.Log("\n1. Testing Perfect Cooking Quality:");
        
        float optimalTime = CookingManager.Instance.GetCookingTime(beef, "Grill");
        float perfectQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime, "Grill");
        
        Debug.Log($"✓ Optimal cooking time: {optimalTime} seconds");
        Debug.Log($"✓ Perfect quality score: {perfectQuality}");
        
        // 验证完美烹饪质量较高
        Assert.IsTrue(perfectQuality >= 80f, "Perfect cooking should result in high quality score");
        
        // 测试2: 不同时间偏差的质量
        Debug.Log("\n2. Testing Quality with Different Time Deviations:");
        
        float perfectTimeQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime, "Grill");
        float goodTimeQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime * 1.2f, "Grill");
        float badTimeQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime * 2.0f, "Grill");
        
        Debug.Log($"✓ Perfect time (100%): {perfectTimeQuality}");
        Debug.Log($"✓ Good time (120%): {goodTimeQuality}");
        Debug.Log($"✓ Bad time (200%): {badTimeQuality}");
        
        // 验证时间偏差越大，质量越低
        Assert.IsTrue(perfectTimeQuality > goodTimeQuality, "Perfect time should have higher quality than good time");
        Assert.IsTrue(goodTimeQuality > badTimeQuality, "Good time should have higher quality than bad time");
        
        // 测试3: 不同厨具等级的影响
        Debug.Log("\n3. Testing Tool Level Impact:");
        
        float highLevelQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime, "Grill");
        float lowLevelQuality = CookingManager.Instance.GetCookingQuality(beef, lowLevelPan, optimalTime, "Fry");
        
        Debug.Log($"✓ High level tool quality: {highLevelQuality}");
        Debug.Log($"✓ Low level tool quality: {lowLevelQuality}");
        
        // 验证高级厨具质量更高
        Assert.IsTrue(highLevelQuality > lowLevelQuality, "High level tool should produce higher quality");
        
        // 测试4: 变质食材的质量
        Debug.Log("\n4. Testing Spoiled Ingredient Quality:");
        
        float spoiledQuality = CookingManager.Instance.GetCookingQuality(spoiledIngredient, highLevelGrill, optimalTime, "Grill");
        
        Debug.Log($"✓ Spoiled ingredient quality: {spoiledQuality}");
        
        // 验证变质食材质量较低
        Assert.IsTrue(spoiledQuality <= 20f, "Spoiled ingredient should have very low quality");
        
        Debug.Log("✓ All cooking quality calculation tests passed!");
    }
    #endregion

    #region 测试清理
    /// <summary>
    /// 清理测试资源
    /// </summary>
    private void Cleanup()
    {
        Debug.Log("\n--- Cleaning Up Test Resources ---");
        
        // 清理测试食材
        foreach (Ingredient ingredient in _testIngredients)
        {
            if (ingredient != null)
            {
                IngredientManager.Instance.RemoveIngredient(ingredient);
            }
        }
        _testIngredients.Clear();
        
        // 清理测试厨具
        foreach (Tool tool in _testTools)
        {
            if (tool != null)
            {
                ToolManager.Instance.RemoveTool(tool);
            }
        }
        _testTools.Clear();
        
        Debug.Log("✓ Test resources cleaned up");
    }
    #endregion
    
    #region 断言辅助类
    /// <summary>
    /// 断言辅助类，提供更友好的断言方法
    /// </summary>
    public static class Assert
    {
        public static void IsTrue(bool condition, string message = "Assertion failed")
        {
            if (!condition)
            {
                Debug.LogError($"✗ Assertion failed: {message}");
                throw new System.Exception(message);
            }
            else
            {
                Debug.Log($"✓ Assertion passed: {message}");
            }
        }
        
        public static void IsFalse(bool condition, string message = "Assertion failed")
        {
            IsTrue(!condition, message);
        }
        
        public static void AreEqual(object expected, object actual, string message = "Assertion failed")
        {
            IsTrue(expected.Equals(actual), $"{message} (Expected: {expected}, Actual: {actual})");
        }
        
        public static void AreNotEqual(object expected, object actual, string message = "Assertion failed")
        {
            IsTrue(!expected.Equals(actual), $"{message} (Expected different values, Got: {expected})");
        }
        
        public static void IsNotNull(object obj, string message = "Assertion failed")
        {
            IsTrue(obj != null, message);
        }
        
        public static void IsNull(object obj, string message = "Assertion failed")
        {
            IsTrue(obj == null, message);
        }
    }
    #endregion
}