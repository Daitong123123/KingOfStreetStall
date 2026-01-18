using UnityEngine;
using Core;
using Systems.IngredientSystem;
using Systems.ToolSystem;

/// <summary>
/// 食材和厨具系统测试脚本
/// 用于测试IngredientSystem和ToolSystem的功能
/// </summary>
public class IngredientAndToolTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Ingredient and Tool System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 测试食材系统
        TestIngredientSystem();
        
        // 测试厨具系统
        TestToolSystem();
        
        // 测试系统交互
        TestSystemInteraction();
        
        Debug.Log("=== Ingredient and Tool System Test Completed ===");
    }
    
    /// <summary>
    /// 初始化系统
    /// </summary>
    private void InitializeSystems()
    {
        Debug.Log("\n--- Initializing Systems ---");
        
        // 初始化食材系统
        IngredientManager.Instance.Initialize();
        Debug.Log("IngredientSystem initialized");
        
        // 初始化厨具系统
        ToolManager.Instance.Initialize();
        Debug.Log("ToolSystem initialized");
    }
    
    /// <summary>
    /// 测试食材系统
    /// </summary>
    private void TestIngredientSystem()
    {
        Debug.Log("\n--- Testing IngredientSystem ---");
        
        // 创建食材
        Ingredient tomato = IngredientManager.Instance.CreateIngredient("Tomato", 4);
        if (tomato != null)
        {
            Debug.Log($"✓ Created tomato with quality {tomato.Quality}, state: {tomato.CurrentState}");
            
            // 测试状态转换
            tomato.Cut();
            Debug.Log($"✓ Tomato cut, new state: {tomato.CurrentState}");
            
            // 测试标签系统
            IngredientManager.Instance.AddTagToIngredient(tomato, "Fresh");
            Debug.Log($"✓ Added 'Fresh' tag to tomato");
            
            // 测试新鲜度
            IngredientManager.Instance.SetIngredientFreshness(tomato, 85f);
            Debug.Log($"✓ Set tomato freshness to {tomato.Freshness}");
        }
        
        // 创建多个食材
        IngredientManager.Instance.CreateIngredients("Potato", 3, 3);
        Debug.Log($"✓ Created 3 potatoes");
        
        // 查找食材
        var tomatoes = IngredientManager.Instance.FindIngredientsById("Tomato");
        Debug.Log($"✓ Found {tomatoes.Count} tomatoes");
        
        // 检查食材数量
        Debug.Log($"✓ Total ingredients: {IngredientManager.Instance.CurrentIngredientCount}");
    }
    
    /// <summary>
    /// 测试厨具系统
    /// </summary>
    private void TestToolSystem()
    {
        Debug.Log("\n--- Testing ToolSystem ---");
        
        // 创建厨具
        Tool cuttingBoard = ToolManager.Instance.CreateTool("CuttingBoard");
        if (cuttingBoard != null)
        {
            Debug.Log($"✓ Created cutting board, level: {cuttingBoard.CurrentLevel}, state: {cuttingBoard.CurrentState}");
        }
        
        Tool wok = ToolManager.Instance.CreateTool("Wok");
        if (wok != null)
        {
            Debug.Log($"✓ Created wok, level: {wok.CurrentLevel}, state: {wok.CurrentState}");
        }
        
        // 查找厨具
        Tool foundTool = ToolManager.Instance.FindToolById("CuttingBoard");
        if (foundTool != null)
        {
            Debug.Log($"✓ Found cutting board by ID");
        }
        
        // 查找可用厨具
        var availableTools = ToolManager.Instance.FindAvailableTools();
        Debug.Log($"✓ Found {availableTools.Count} available tools");
        
        // 检查厨具数量
        Debug.Log($"✓ Total tools: {ToolManager.Instance.CurrentToolCount}");
    }
    
    /// <summary>
    /// 测试系统交互
    /// </summary>
    private void TestSystemInteraction()
    {
        Debug.Log("\n--- Testing System Interaction ---");
        
        // 创建食材和厨具
        Ingredient potato = IngredientManager.Instance.CreateIngredient("Potato", 3);
        Tool cuttingBoard = ToolManager.Instance.CreateTool("CuttingBoard");
        
        if (potato != null && cuttingBoard != null)
        {
            // 检查厨具是否可以处理食材
            bool canProcess = ToolManager.Instance.CanProcessIngredient(cuttingBoard, potato);
            Debug.Log($"✓ Cutting board can process potato: {canProcess}");
            
            // 检查厨具是否支持切割
            bool supportsCut = ToolManager.Instance.SupportsCookingMethod(cuttingBoard, "Cut");
            Debug.Log($"✓ Cutting board supports Cut method: {supportsCut}");
            
            // 尝试处理食材
            if (canProcess && supportsCut)
            {
                cuttingBoard.ProcessIngredient(potato, "Cut");
                Debug.Log($"✓ Processed potato with cutting board, new state: {potato.CurrentState}");
            }
        }
        
        // 测试批量创建
        ToolManager.Instance.CreateTools(new System.Collections.Generic.List<string> { "Plate", "Blender" });
        Debug.Log($"✓ Created Plate and Blender");
        
        // 检查最终状态
        Debug.Log($"\n=== Final State ===");
        Debug.Log($"Total ingredients: {IngredientManager.Instance.CurrentIngredientCount}");
        Debug.Log($"Total tools: {ToolManager.Instance.CurrentToolCount}");
    }
    
    private void OnDestroy()
    {
        // 清理资源
        Debug.Log("\n--- Cleaning Up Resources ---");
        IngredientManager.Instance.ClearAllIngredients();
        ToolManager.Instance.ClearAllTools();
        Debug.Log("✓ Cleared all ingredients and tools");
    }
}