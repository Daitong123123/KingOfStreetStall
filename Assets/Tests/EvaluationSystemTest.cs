using UnityEngine;
using Systems.EvaluationSystem;
using Core;

/// <summary>
/// 评价系统测试脚本
/// 用于测试EvaluationSystem的功能
/// </summary>
public class EvaluationSystemTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Evaluation System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 测试评价管理器
        TestEvaluationManager();
        
        // 测试菜品评价器
        TestDishEvaluator();
        
        // 测试评价影响系统
        TestEvaluationEffectSystem();
        
        Debug.Log("=== Evaluation System Test Completed ===");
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
        
        // 初始化评价管理器
        Debug.Log("✓ EvaluationManager initialized");
    }
    
    /// <summary>
    /// 测试评价管理器
    /// </summary>
    private void TestEvaluationManager()
    {
        Debug.Log("\n--- Testing Evaluation Manager ---");
        
        EvaluationManager evaluationManager = EvaluationManager.Instance;
        
        // 测试初始状态
        Debug.Log($"Initial total evaluations: {evaluationManager.TotalEvaluations}");
        Debug.Log($"Initial average rating: {evaluationManager.AverageRating:F2}");
        
        // 创建测试菜品
        GameObject testDish = new GameObject("TestDish");
        
        // 测试评价菜品
        for (int i = 0; i < 5; i++)
        {
            DishEvaluation evaluation = evaluationManager.EvaluateDish(testDish);
            if (evaluation != null)
            {
                Debug.Log($"Evaluation {i+1}: Overall Rating {evaluation.OverallRating}/5");
            }
        }
        
        // 测试评价结果
        EvaluationResult result = evaluationManager.GetEvaluationResult();
        Debug.Log($"Final total evaluations: {result.TotalEvaluations}");
        Debug.Log($"Final average rating: {result.AverageRating:F2}");
        Debug.Log($"Final rating level: {result.RatingLevel}");
        
        // 清理测试菜品
        Destroy(testDish);
        
        Debug.Log("✓ Evaluation Manager Test Completed");
    }
    
    /// <summary>
    /// 测试菜品评价器
    /// </summary>
    private void TestDishEvaluator()
    {
        Debug.Log("\n--- Testing Dish Evaluator ---");
        
        DishEvaluator dishEvaluator = new DishEvaluator();
        
        // 创建测试菜品
        GameObject testDish = new GameObject("TestDish");
        
        // 测试评价方法
        DishEvaluation evaluation = dishEvaluator.Evaluate(testDish);
        if (evaluation != null)
        {
            Debug.Log($"Dish Evaluator Result:");
            Debug.Log($"  Overall Rating: {evaluation.OverallRating}/5");
            Debug.Log($"  Taste: {evaluation.TasteScore}/10 - {evaluation.TasteComment}");
            Debug.Log($"  Appearance: {evaluation.AppearanceScore}/10 - {evaluation.AppearanceComment}");
            Debug.Log($"  Temperature: {evaluation.TemperatureScore}/10 - {evaluation.TemperatureComment}");
            Debug.Log($"  Creativity: {evaluation.CreativityScore}/10 - {evaluation.CreativityComment}");
            Debug.Log($"  Comment: {evaluation.OverallComment}");
        }
        
        // 测试单独的评价维度方法
        evaluation = new DishEvaluation();
        dishEvaluator.EvaluateTaste(testDish, ref evaluation);
        dishEvaluator.EvaluateAppearance(testDish, ref evaluation);
        dishEvaluator.EvaluateTemperature(testDish, ref evaluation);
        dishEvaluator.EvaluateCreativity(testDish, ref evaluation);
        
        Debug.Log($"Separate Evaluation Results:");
        Debug.Log($"  Taste: {evaluation.TasteScore}/10");
        Debug.Log($"  Appearance: {evaluation.AppearanceScore}/10");
        Debug.Log($"  Temperature: {evaluation.TemperatureScore}/10");
        Debug.Log($"  Creativity: {evaluation.CreativityScore}/10");
        
        // 清理测试菜品
        Destroy(testDish);
        
        Debug.Log("✓ Dish Evaluator Test Completed");
    }
    
    /// <summary>
    /// 测试评价影响系统
    /// </summary>
    private void TestEvaluationEffectSystem()
    {
        Debug.Log("\n--- Testing Evaluation Effect System ---");
        
        // 获取评价影响系统实例
        EvaluationEffectSystem effectSystem = EvaluationEffectSystem.Instance;
        
        // 记录初始状态
        float initialReputation = effectSystem.Reputation;
        float initialCustomerQuality = effectSystem.CustomerQualityFactor;
        int initialExpectedCustomers = effectSystem.ExpectedCustomerCount;
        
        Debug.Log($"Initial State:");
        Debug.Log($"  Reputation: {initialReputation:F2} ({effectSystem.GetReputationLevel()})");
        Debug.Log($"  Customer Quality: {initialCustomerQuality:F2}");
        Debug.Log($"  Expected Customers: {initialExpectedCustomers}");
        
        // 获取评价管理器
        EvaluationManager evaluationManager = EvaluationManager.Instance;
        
        // 创建测试菜品
        GameObject testDish = new GameObject("TestDishForEffect");
        
        // 测试高评价影响（连续5次5星评价）
        Debug.Log("\n--- Testing High Rating Effects ---");
        for (int i = 0; i < 5; i++)
        {
            evaluationManager.EvaluateDish(testDish);
        }
        
        Debug.Log($"After High Ratings:");
        Debug.Log($"  Reputation: {effectSystem.Reputation:F2} ({effectSystem.GetReputationLevel()})");
        Debug.Log($"  Customer Quality: {effectSystem.CustomerQualityFactor:F2}");
        Debug.Log($"  Expected Customers: {effectSystem.ExpectedCustomerCount}");
        
        // 模拟低评价影响（连续5次1星评价）
        Debug.Log("\n--- Testing Low Rating Effects ---");
        // 手动设置评价结果为1星，测试低评价影响
        for (int i = 0; i < 5; i++)
        {
            // 直接触发低评价事件
            EventManager.Instance.TriggerEvent(new DishEvaluatedEvent
            {
                Dish = testDish,
                OverallRating = 1,
                Evaluation = new DishEvaluation { OverallRating = 1 }
            });
        }
        
        Debug.Log($"After Low Ratings:");
        Debug.Log($"  Reputation: {effectSystem.Reputation:F2} ({effectSystem.GetReputationLevel()})");
        Debug.Log($"  Customer Quality: {effectSystem.CustomerQualityFactor:F2}");
        Debug.Log($"  Expected Customers: {effectSystem.ExpectedCustomerCount}");
        
        // 清理测试菜品
        Destroy(testDish);
        
        Debug.Log("✓ Evaluation Effect System Test Completed");
    }
}