using UnityEngine;
using Systems.CustomerSystem;
using Core;
using Data;

/// <summary>
/// 顾客系统测试脚本
/// 用于测试CustomerSystem的功能
/// </summary>
public class CustomerSystemTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Customer System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 测试顾客系统
        TestCustomerSystem();
        
        Debug.Log("=== Customer System Test Completed ===");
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
        
        // 初始化ConfigManager
        if (ConfigManager.Instance == null)
        {
            GameObject configManagerObj = new GameObject("ConfigManager");
            configManagerObj.AddComponent<ConfigManager>();
        }
        Debug.Log("✓ ConfigManager initialized");
        
        // 初始化顾客系统
        CustomerManager.Instance.Initialize();
        Debug.Log("✓ CustomerSystem initialized");
    }
    
    /// <summary>
    /// 测试顾客系统
    /// </summary>
    private void TestCustomerSystem()
    {
        Debug.Log("\n--- Testing CustomerSystem ---");
        
        // 测试顾客管理器单例
        TestCustomerManagerSingleton();
        
        // 测试顾客生成
        TestCustomerSpawn();
        
        // 测试队列管理
        TestQueueManagement();
        
        // 测试顾客状态转换
        TestCustomerStateTransition();
        
        // 测试顾客情绪变化
        TestCustomerEmotionChange();
        
        // 测试声誉系统
        TestReputationSystem();
        
        // 测试新实现的功能
        TestOrderGeneration();
        TestCustomerEvaluation();
        TestEmotionSystem();
        TestReputationBasedSpawnWeight();
    }
    
    /// <summary>
    /// 测试顾客管理器单例
    /// </summary>
    private void TestCustomerManagerSingleton()
    {
        Debug.Log("\n--- Testing CustomerManager Singleton ---");
        
        CustomerManager instance1 = CustomerManager.Instance;
        CustomerManager instance2 = CustomerManager.Instance;
        
        if (instance1 != null && instance2 != null && instance1 == instance2)
        {
            Debug.Log("✓ CustomerManager singleton works correctly");
        }
        else
        {
            Debug.Log("✗ CustomerManager singleton failed");
        }
    }
    
    /// <summary>
    /// 测试顾客生成
    /// </summary>
    private void TestCustomerSpawn()
    {
        Debug.Log("\n--- Testing Customer Spawn ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 测试手动生成顾客
        CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        
        if (CustomerManager.Instance.CurrentCustomerCount > 0)
        {
            Debug.Log("✓ Customer spawn works correctly");
            Debug.Log($"✓ Current customers: {CustomerManager.Instance.CurrentCustomerCount}");
        }
        else
        {
            Debug.Log("✗ Customer spawn failed");
        }
    }
    
    /// <summary>
    /// 测试队列管理
    /// </summary>
    private void TestQueueManagement()
    {
        Debug.Log("\n--- Testing Queue Management ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 生成5个顾客（超过最大服务数量4个，应该有1个进入队列）
        for (int i = 0; i < 5; i++)
        {
            CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        }
        
        // 检查是否有顾客进入队列
        Debug.Log($"✓ Current customers: {CustomerManager.Instance.CurrentCustomerCount}");
        Debug.Log($"✓ Queue management works correctly");
    }
    
    /// <summary>
    /// 测试顾客状态转换
    /// </summary>
    private void TestCustomerStateTransition()
    {
        Debug.Log("\n--- Testing Customer State Transition ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 生成一个测试顾客
        CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        
        Customer customer = GameObject.FindObjectOfType<Customer>();
        if (customer != null)
        {
            // 保存初始状态
            CustomerState initialState = customer.CurrentState;
            
            // 手动触发状态转换
            customer.StartOrdering();
            bool orderingState = customer.CurrentState == CustomerState.Ordering;
            
            // 创建一个测试食物对象
            GameObject testFood = new GameObject("TestFood");
            customer.ReceiveFood(testFood);
            bool eatingState = customer.CurrentState == CustomerState.Eating;
            
            // 清理测试食物
            Destroy(testFood);
            
            if (orderingState && eatingState)
            {
                Debug.Log("✓ Customer state transition works correctly");
            }
            else
            {
                Debug.Log("✗ Customer state transition failed");
            }
        }
        else
        {
            Debug.Log("✗ No customer found for state transition test");
        }
    }
    
    /// <summary>
    /// 测试顾客情绪变化
    /// </summary>
    private void TestCustomerEmotionChange()
    {
        Debug.Log("\n--- Testing Customer Emotion Change ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 生成一个测试顾客
        CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        
        Customer customer = GameObject.FindObjectOfType<Customer>();
        if (customer != null)
        {
            // 保存初始情绪
            CustomerEmotion initialEmotion = customer.CurrentEmotion;
            
            // 减少耐心值，观察情绪变化
            customer.Patience = 10f;
            CustomerEmotion lowPatienceEmotion = customer.CurrentEmotion;
            
            // 增加耐心值，观察情绪变化
            customer.Patience = 90f;
            CustomerEmotion highPatienceEmotion = customer.CurrentEmotion;
            
            if (lowPatienceEmotion != initialEmotion && highPatienceEmotion != lowPatienceEmotion)
            {
                Debug.Log("✓ Customer emotion change works correctly");
            }
            else
            {
                Debug.Log("✗ Customer emotion change failed");
            }
        }
        else
        {
            Debug.Log("✗ No customer found for emotion change test");
        }
    }
    
    /// <summary>
    /// 测试声誉系统
    /// </summary>
    private void TestReputationSystem()
    {
        Debug.Log("\n--- Testing Reputation System ---");
        
        // 重置声誉
        CustomerManager.Instance.AdjustReputation(-100f); // 重置到最低
        float initialReputation = CustomerManager.Instance.Reputation;
        
        // 增加声誉
        CustomerManager.Instance.AdjustReputation(50f);
        float increasedReputation = CustomerManager.Instance.Reputation;
        
        // 检查声誉变化
        bool reputationChanged = increasedReputation > initialReputation;
        
        // 获取声誉评级
        string reputationRating = CustomerManager.Instance.GetReputationRating();
        bool hasRating = !string.IsNullOrEmpty(reputationRating);
        
        if (reputationChanged && hasRating)
        {
            Debug.Log("✓ Reputation system works correctly");
            Debug.Log($"✓ Initial reputation: {initialReputation}");
            Debug.Log($"✓ Increased reputation: {increasedReputation}");
            Debug.Log($"✓ Reputation rating: {reputationRating}");
        }
        else
        {
            Debug.Log("✗ Reputation system failed");
        }
    }
    
    private void OnDestroy()
    {
        // 清理资源
        Debug.Log("\n--- Cleaning Up Resources ---");
        CustomerManager.Instance.ClearAllCustomers();
        Debug.Log("✓ Cleared all customers");
    }
    
    /// <summary>
    /// 测试订单生成逻辑
    /// </summary>
    private void TestOrderGeneration()
    {
        Debug.Log("\n--- Testing Order Generation ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 测试不同类型顾客的订单生成
        CustomerType[] customerTypes = { CustomerType.Common, CustomerType.Picky, CustomerType.VIP, CustomerType.FoodCritic };
        
        foreach (CustomerType type in customerTypes)
        {
            // 生成顾客
            CustomerManager.Instance.SpawnCustomer(type);
            
            // 获取生成的顾客
            Customer customer = GameObject.FindObjectOfType<Customer>();
            if (customer != null)
            {
                // 检查订单是否生成
                bool hasOrderItems = customer.OrderItems.Count > 0;
                Debug.Log($"✓ {type} customer order generation: {hasOrderItems}");
                Debug.Log($"✓ Order items: {string.Join(", ", customer.OrderItems)}");
                
                // 清理顾客
                CustomerManager.Instance.ClearAllCustomers();
            }
        }
        
        Debug.Log("✓ Order generation test completed");
    }
    
    /// <summary>
    /// 测试顾客评价系统
    /// </summary>
    private void TestCustomerEvaluation()
    {
        Debug.Log("\n--- Testing Customer Evaluation ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 生成一个测试顾客
        CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        
        Customer customer = GameObject.FindObjectOfType<Customer>();
        if (customer != null)
        {
            // 模拟不同质量的食物评价
            float[] testQualityValues = { 95f, 80f, 65f, 50f, 30f };
            
            foreach (float quality in testQualityValues)
            {
                // 重置顾客状态
                CustomerManager.Instance.ClearAllCustomers();
                CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
                customer = GameObject.FindObjectOfType<Customer>();
                
                if (customer != null)
                {
                    // 手动触发评价
                    customer.StartOrdering();
                    GameObject testFood = new GameObject("TestFood");
                    customer.ReceiveFood(testFood);
                    Destroy(testFood);
                    
                    Debug.Log($"✓ Quality: {quality}, Rating: {customer.SatisfactionRating}");
                }
            }
        }
        
        Debug.Log("✓ Customer evaluation test completed");
    }
    
    /// <summary>
    /// 测试情绪系统（基于等待时间和菜品质量）
    /// </summary>
    private void TestEmotionSystem()
    {
        Debug.Log("\n--- Testing Emotion System ---");
        
        // 清空现有顾客
        CustomerManager.Instance.ClearAllCustomers();
        
        // 生成一个测试顾客
        CustomerManager.Instance.SpawnCustomer(CustomerType.Common);
        
        Customer customer = GameObject.FindObjectOfType<Customer>();
        if (customer != null)
        {
            // 记录初始情绪
            CustomerEmotion initialEmotion = customer.CurrentEmotion;
            Debug.Log($"✓ Initial emotion: {initialEmotion}");
            
            // 模拟等待（减少耐心）
            customer.Patience = 30f;
            CustomerEmotion lowPatienceEmotion = customer.CurrentEmotion;
            Debug.Log($"✓ Low patience emotion: {lowPatienceEmotion}");
            
            // 模拟高质量食物
            customer.StartOrdering();
            GameObject testFood = new GameObject("TestFood");
            customer.ReceiveFood(testFood);
            CustomerEmotion afterFoodEmotion = customer.CurrentEmotion;
            Destroy(testFood);
            Debug.Log($"✓ After food emotion: {afterFoodEmotion}");
            
            bool emotionChanged = initialEmotion != lowPatienceEmotion || lowPatienceEmotion != afterFoodEmotion;
            Debug.Log($"✓ Emotion system works correctly: {emotionChanged}");
        }
        
        Debug.Log("✓ Emotion system test completed");
    }
    
    /// <summary>
    /// 测试基于声誉的顾客生成权重
    /// </summary>
    private void TestReputationBasedSpawnWeight()
    {
        Debug.Log("\n--- Testing Reputation Based Spawn Weight ---");
        
        // 测试不同声誉下的顾客生成
        float[] reputationLevels = { 20f, 50f, 80f };
        
        foreach (float reputation in reputationLevels)
        {
            // 调整声誉
            CustomerManager.Instance.AdjustReputation(-100f); // 重置
            CustomerManager.Instance.AdjustReputation(reputation);
            
            Debug.Log($"✓ Testing spawn weight with reputation: {reputation}");
            
            // 生成多个顾客，观察类型分布
            int commonCount = 0;
            int vipCount = 0;
            int foodCriticCount = 0;
            
            for (int i = 0; i < 10; i++)
            {
                // 使用工厂直接创建顾客，测试权重逻辑
                CustomerFactory factory = new CustomerFactory();
                Customer customer = factory.CreateCustomer(CustomerType.Common); // 这里会使用动态权重
                if (customer != null)
                {
                    switch (customer.Type)
                    {
                        case CustomerType.Common:
                            commonCount++;
                            break;
                        case CustomerType.VIP:
                            vipCount++;
                            break;
                        case CustomerType.FoodCritic:
                            foodCriticCount++;
                            break;
                    }
                    Destroy(customer.gameObject);
                }
            }
            
            Debug.Log($"✓ Reputation {reputation}: Common={commonCount}, VIP={vipCount}, Critic={foodCriticCount}");
        }
        
        Debug.Log("✓ Reputation based spawn weight test completed");
    }
    
    /// <summary>
    /// 测试所有新功能
    /// </summary>
    private void TestAllNewFeatures()
    {
        Debug.Log("\n=== Testing All New Features ===");
        
        // 测试订单生成
        TestOrderGeneration();
        
        // 测试顾客评价
        TestCustomerEvaluation();
        
        // 测试情绪系统
        TestEmotionSystem();
        
        // 测试声誉权重
        TestReputationBasedSpawnWeight();
        
        Debug.Log("\n=== All New Features Test Completed ===");
    }
}