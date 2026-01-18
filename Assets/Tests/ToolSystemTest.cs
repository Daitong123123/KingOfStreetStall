using System.Collections.Generic;
using UnityEngine;
using Core;
using Systems.IngredientSystem;
using Systems.CookingSystem;
using Systems.ToolSystem;
using Systems.BusinessSystem;

/// <summary>
/// 厨具系统测试
/// 测试耐久度系统、升级系统和效率系统功能
/// </summary>
public class ToolSystemTest : MonoBehaviour
{
    #region 测试配置
    // 测试食材列表
    private List<Ingredient> _testIngredients = new List<Ingredient>();
    
    // 测试厨具列表
    private List<Tool> _testTools = new List<Tool>();
    
    // 事件监听器计数
    private int _toolLevelChangedEventCount = 0;
    private int _toolDurabilityChangedEventCount = 0;
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("=== Starting Tool System Test ===");
        
        // 初始化经济系统
        if (EconomySystem.Instance == null)
        {
            new GameObject("EconomySystem").AddComponent<EconomySystem>();
        }
        
        // 注册事件监听器
        RegisterEventListeners();
        
        // 初始化系统
        InitializeSystems();
        
        // 重置经济系统，确保有足够的金币用于测试
        EconomySystem.Instance.ResetEconomy();
        EconomySystem.Instance.AddIncome(10000f, "Test Income");
        
        // 运行测试
        TestDurabilitySystem();
        TestUpgradeSystem();
        TestEfficiencySystem();
        
        // 清理资源
        Cleanup();
        
        Debug.Log("=== Tool System Test Completed ===");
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
        
        // 确保EconomySystem已初始化
        if (EconomySystem.Instance == null)
        {
            new GameObject("EconomySystem").AddComponent<EconomySystem>();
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
        EventManager.Instance.RegisterEvent<ToolLevelChangedEvent>(OnToolLevelChanged);
        EventManager.Instance.RegisterEvent<ToolDurabilityChangedEvent>(OnToolDurabilityChanged);
        Debug.Log("Registered listener for event: ToolLevelChangedEvent");
        Debug.Log("Registered listener for event: ToolDurabilityChangedEvent");
    }
    
    /// <summary>
    /// 注销事件监听器
    /// </summary>
    private void UnregisterEventListeners()
    {
        EventManager.Instance.UnregisterEvent<ToolLevelChangedEvent>(OnToolLevelChanged);
        EventManager.Instance.UnregisterEvent<ToolDurabilityChangedEvent>(OnToolDurabilityChanged);
        Debug.Log("Unregistered listener for event: ToolLevelChangedEvent");
        Debug.Log("Unregistered listener for event: ToolDurabilityChangedEvent");
    }
    
    /// <summary>
    /// 工具等级变化事件处理
    /// </summary>
    private void OnToolLevelChanged(ToolLevelChangedEvent e)
    {
        _toolLevelChangedEventCount++;
        Debug.Log($"✓ ToolLevelChangedEvent triggered: {e.Tool.ToolId} from level {e.OldLevel} to {e.NewLevel}");
    }
    
    /// <summary>
    /// 工具耐久度变化事件处理
    /// </summary>
    private void OnToolDurabilityChanged(ToolDurabilityChangedEvent e)
    {
        _toolDurabilityChangedEventCount++;
        Debug.Log($"✓ ToolDurabilityChangedEvent triggered: {e.Tool.ToolId} from {e.OldValue} to {e.NewValue}");
    }
    #endregion

    #region 测试辅助方法
    /// <summary>
    /// 创建测试食材
    /// </summary>
    private Ingredient CreateTestIngredient(string ingredientId, int quality = 3)
    {
        // 创建模拟食材
        GameObject mockObj = new GameObject($"Mock_{ingredientId}");
        Ingredient ingredient = mockObj.AddComponent<Ingredient>();
        
        // 直接调用Initialize方法初始化
        ingredient.Initialize(ingredientId, quality);
        
        _testIngredients.Add(ingredient);
        
        return ingredient;
    }
    
    /// <summary>
    /// 创建测试厨具
    /// </summary>
    private Tool CreateTestTool(string toolId, int level = 1)
    {
        // 创建模拟厨具
        GameObject mockObj = new GameObject($"Mock_{toolId}");
        Tool tool = mockObj.AddComponent<Tool>();
        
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
            case "cuttingboard":
                // 砧板支持切割方法
                tool.AvailableCookingMethods.Add("Cut");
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
                tool.AvailableCookingMethods.Add("Cut");
                tool.CompatibleIngredientTypes.Add("All");
                break;
        }
        
        _testTools.Add(tool);
        
        return tool;
    }
    #endregion

    #region 测试用例
    /// <summary>
    /// 测试耐久度系统
    /// </summary>
    private void TestDurabilitySystem()
    {
        Debug.Log("\n--- Testing Durability System ---");
        
        // 创建测试厨具和食材
        Tool pan = CreateTestTool("Pan", 2);
        Ingredient tomato = CreateTestIngredient("Tomato", 3);
        
        // 记录初始耐久度
        float initialDurability = pan.Durability;
        Debug.Log($"✓ Initial pan durability: {initialDurability}");
        
        // 测试1: 处理食材消耗耐久度
        Debug.Log("\n1. Testing Durability Consumption:");
        
        float durabilityBefore = pan.Durability;
        pan.ProcessIngredient(tomato, "Fry");
        float durabilityAfter = pan.Durability;
        
        Debug.Log($"✓ Durability before: {durabilityBefore}");
        Debug.Log($"✓ Durability after: {durabilityAfter}");
        Assert.IsTrue(durabilityAfter < durabilityBefore, "Processing ingredient should consume durability");
        
        // 测试2: 不同烹饪方式的耐久度消耗
        Debug.Log("\n2. Testing Different Cooking Methods Consumption:");
        
        // 重置耐久度
        System.Reflection.FieldInfo durabilityField = typeof(Tool).GetField("_durability", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (durabilityField != null)
        {
            durabilityField.SetValue(pan, pan.MaxDurability);
        }
        
        float durabilityBeforeFry = pan.Durability;
        pan.ProcessIngredient(tomato, "Fry");
        float durabilityAfterFry = pan.Durability;
        float fryCost = durabilityBeforeFry - durabilityAfterFry;
        
        // 重置耐久度
        if (durabilityField != null)
        {
            durabilityField.SetValue(pan, pan.MaxDurability);
        }
        
        float durabilityBeforeCut = pan.Durability;
        pan.ProcessIngredient(tomato, "Cut");
        float durabilityAfterCut = pan.Durability;
        float cutCost = durabilityBeforeCut - durabilityAfterCut;
        
        Debug.Log($"✓ Fry durability cost: {fryCost}");
        Debug.Log($"✓ Cut durability cost: {cutCost}");
        Assert.IsTrue(fryCost > cutCost, "Frying should consume more durability than cutting");
        
        // 测试3: 耐久度对效率的影响
        Debug.Log("\n3. Testing Durability Impact on Efficiency:");
        
        // 重置耐久度
        if (durabilityField != null)
        {
            durabilityField.SetValue(pan, pan.MaxDurability);
        }
        
        float efficiencyWithFullDurability = pan.CurrentEfficiency;
        Debug.Log($"✓ Efficiency with full durability: {efficiencyWithFullDurability}");
        
        // 降低耐久度到20%
        if (durabilityField != null)
        {
            durabilityField.SetValue(pan, pan.MaxDurability * 0.2f);
        }
        
        float efficiencyWithLowDurability = pan.CurrentEfficiency;
        Debug.Log($"✓ Efficiency with low durability: {efficiencyWithLowDurability}");
        Assert.IsTrue(efficiencyWithLowDurability < efficiencyWithFullDurability, "Low durability should reduce efficiency");
        
        // 测试4: 清洁恢复耐久度
        Debug.Log("\n4. Testing Cleaning Restores Durability:");
        
        float durabilityBeforeClean = pan.Durability;
        pan.Clean();
        
        // 等待清洁完成（使用协程或延迟测试）
        // 由于清洁是异步的，我们使用Invoke来测试
        Invoke(nameof(CheckCleaningResult), 3.5f);
    }
    
    /// <summary>
    /// 检查清洁结果
    /// </summary>
    private void CheckCleaningResult()
    {
        if (_testTools.Count > 0)
        {
            Tool pan = _testTools[0];
            Debug.Log($"✓ Durability after cleaning: {pan.Durability}");
            Assert.IsTrue(Mathf.Approximately(pan.Durability, pan.MaxDurability), "Cleaning should restore full durability");
        }
    }
    
    /// <summary>
    /// 测试升级系统
    /// </summary>
    private void TestUpgradeSystem()
    {
        Debug.Log("\n--- Testing Upgrade System ---");
        
        // 创建测试厨具
        Tool grill = CreateTestTool("Grill", 1);
        
        // 记录初始状态
        int initialLevel = grill.CurrentLevel;
        float initialMaxDurability = grill.MaxDurability;
        float initialEfficiency = grill.CurrentEfficiency;
        
        Debug.Log($"✓ Initial grill level: {initialLevel}");
        Debug.Log($"✓ Initial grill max durability: {initialMaxDurability}");
        Debug.Log($"✓ Initial grill efficiency: {initialEfficiency}");
        
        // 测试1: 升级成功
        Debug.Log("\n1. Testing Upgrade Success:");
        
        bool upgradeResult = grill.Upgrade();
        Assert.IsTrue(upgradeResult, "Grill should be upgraded successfully");
        
        // 等待升级完成
        StartCoroutine(CheckUpgradeResultAfterDelay(grill, initialLevel, initialMaxDurability, 3.5f));
    }
    
    /// <summary>
    /// 延迟检查升级结果
    /// </summary>
    private System.Collections.IEnumerator CheckUpgradeResultAfterDelay(Tool tool, int initialLevel, float initialMaxDurability, float delay)
    {
        yield return new WaitForSeconds(delay);
        CheckUpgradeResult(tool, initialLevel, initialMaxDurability);
    }
    
    /// <summary>
    /// 检查升级结果
    /// </summary>
    private void CheckUpgradeResult(Tool tool, int initialLevel, float initialMaxDurability)
    {
        // 检查等级提升
        Assert.IsTrue(tool.CurrentLevel > initialLevel, "Upgrade should increase tool level");
        Debug.Log($"✓ Grill upgraded to level: {tool.CurrentLevel}");
        
        // 检查耐久度上限提升
        Assert.IsTrue(tool.MaxDurability > initialMaxDurability, "Upgrade should increase max durability");
        Debug.Log($"✓ Grill max durability increased to: {tool.MaxDurability}");
        
        // 检查效率提升
        Assert.IsTrue(tool.CurrentEfficiency > 100f, "Upgrade should increase efficiency");
        Debug.Log($"✓ Grill efficiency increased to: {tool.CurrentEfficiency}");
        
        // 检查耐久度是否恢复满
        Assert.IsTrue(Mathf.Approximately(tool.Durability, tool.MaxDurability), "Upgrade should restore full durability");
        Debug.Log($"✓ Grill durability restored to: {tool.Durability}");
    }
    
    /// <summary>
    /// 测试效率系统
    /// </summary>
    private void TestEfficiencySystem()
    {
        Debug.Log("\n--- Testing Efficiency System ---");
        
        // 创建测试厨具和食材
        Tool highLevelGrill = CreateTestTool("Grill", 5); // 高级烤架
        Tool lowLevelGrill = CreateTestTool("Grill", 1); // 低级烤架
        Ingredient beef = CreateTestIngredient("Beef", 4);
        
        // 测试1: 不同等级工具的效率差异
        Debug.Log("\n1. Testing Efficiency Difference Between Levels:");
        
        float highLevelEfficiency = highLevelGrill.CurrentEfficiency;
        float lowLevelEfficiency = lowLevelGrill.CurrentEfficiency;
        
        Debug.Log($"✓ High level grill efficiency: {highLevelEfficiency}");
        Debug.Log($"✓ Low level grill efficiency: {lowLevelEfficiency}");
        Assert.IsTrue(highLevelEfficiency > lowLevelEfficiency, "High level tool should have higher efficiency");
        
        // 测试2: 效率对烹饪时间的影响
        Debug.Log("\n2. Testing Efficiency Impact on Cooking Time:");
        
        float highLevelCookTime = CookingManager.Instance.GetCookingTime(beef, highLevelGrill, "Grill");
        float lowLevelCookTime = CookingManager.Instance.GetCookingTime(beef, lowLevelGrill, "Grill");
        
        Debug.Log($"✓ High level grill cooking time: {highLevelCookTime} seconds");
        Debug.Log($"✓ Low level grill cooking time: {lowLevelCookTime} seconds");
        Assert.IsTrue(highLevelCookTime < lowLevelCookTime, "High efficiency should reduce cooking time");
        
        // 测试3: 效率对烹饪质量的影响
        Debug.Log("\n3. Testing Efficiency Impact on Cooking Quality:");
        
        float optimalTime = CookingManager.Instance.GetCookingTime(beef, highLevelGrill, "Grill");
        float highLevelQuality = CookingManager.Instance.GetCookingQuality(beef, highLevelGrill, optimalTime, "Grill");
        float lowLevelQuality = CookingManager.Instance.GetCookingQuality(beef, lowLevelGrill, optimalTime, "Grill");
        
        Debug.Log($"✓ High level grill cooking quality: {highLevelQuality}");
        Debug.Log($"✓ Low level grill cooking quality: {lowLevelQuality}");
        Assert.IsTrue(highLevelQuality > lowLevelQuality, "High efficiency should improve cooking quality");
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
                Destroy(ingredient.gameObject);
            }
        }
        _testIngredients.Clear();
        
        // 清理测试厨具
        foreach (Tool tool in _testTools)
        {
            if (tool != null)
            {
                Destroy(tool.gameObject);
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