using UnityEngine;
using Core;
using Data;
using Systems.BusinessSystem;
using Systems.ToolSystem;
using Systems.CustomerSystem;

/// <summary>
/// 业务系统测试脚本
/// 用于测试BusinessSystem的功能
/// </summary>
public class BusinessSystemTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Business System Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 测试经济系统
        TestEconomySystem();
        
        // 测试每日流程
        TestDailyFlow();
        
        // 测试升级系统
        TestUpgradeSystem();
        
        Debug.Log("=== Business System Test Completed ===");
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
        
        // 初始化ResourceManager
        if (ResourceManager.Instance == null)
        {
            GameObject resourceManagerObj = new GameObject("ResourceManager");
            resourceManagerObj.AddComponent<ResourceManager>();
        }
        Debug.Log("✓ ResourceManager initialized");
        
        // 初始化TimeManager
        if (TimeManager.Instance == null)
        {
            GameObject timeManagerObj = new GameObject("TimeManager");
            timeManagerObj.AddComponent<TimeManager>();
        }
        Debug.Log("✓ TimeManager initialized");
        
        // 初始化GameManager
        if (GameManager.Instance == null)
        {
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
        }
        Debug.Log("✓ GameManager initialized");
        
        // 初始化经济系统
        if (EconomySystem.Instance == null)
        {
            GameObject economySystemObj = new GameObject("EconomySystem");
            economySystemObj.AddComponent<EconomySystem>();
        }
        Debug.Log("✓ EconomySystem initialized");
        
        // 初始化业务管理器
        if (BusinessManager.Instance == null)
        {
            GameObject businessManagerObj = new GameObject("BusinessManager");
            businessManagerObj.AddComponent<BusinessManager>();
        }
        Debug.Log("✓ BusinessManager initialized");
        
        // 初始化摊位管理器
        if (StallManager.Instance == null)
        {
            GameObject stallManagerObj = new GameObject("StallManager");
            stallManagerObj.AddComponent<StallManager>();
        }
        Debug.Log("✓ StallManager initialized");
        
        // 初始化工具管理器
        if (ToolManager.Instance == null)
        {
            GameObject toolManagerObj = new GameObject("ToolManager");
            toolManagerObj.AddComponent<ToolManager>();
        }
        Debug.Log("✓ ToolManager initialized");
    }
    
    /// <summary>
    /// 测试经济系统
    /// </summary>
    private void TestEconomySystem()
    {
        Debug.Log("\n--- Testing Economy System ---");
        
        // 重置经济系统
        EconomySystem.Instance.ResetEconomy();
        
        // 测试初始余额
        float initialBalance = EconomySystem.Instance.CurrentBalance;
        Debug.Log($"✓ Initial balance: {initialBalance}");
        
        // 测试添加收入
        EconomySystem.Instance.AddIncome(500f, "Test Income", EconomySystem.IncomeType.Bonus);
        float afterIncomeBalance = EconomySystem.Instance.CurrentBalance;
        bool incomeAdded = afterIncomeBalance > initialBalance;
        Debug.Log($"✓ Add income test: {incomeAdded}, Balance after income: {afterIncomeBalance}");
        
        // 测试添加支出
        EconomySystem.Instance.AddExpense(200f, "Test Expense", EconomySystem.ExpenseType.Other);
        float afterExpenseBalance = EconomySystem.Instance.CurrentBalance;
        bool expenseDeducted = afterExpenseBalance < afterIncomeBalance;
        Debug.Log($"✓ Add expense test: {expenseDeducted}, Balance after expense: {afterExpenseBalance}");
        
        // 测试每日重置
        EconomySystem.Instance.StartNewDay();
        float dailyIncome = EconomySystem.Instance.TodayTotalIncome;
        float dailyExpense = EconomySystem.Instance.TodayTotalExpense;
        bool dailyReset = dailyIncome == 0f && dailyExpense == 0f;
        Debug.Log($"✓ Daily reset test: {dailyReset}");
        
        // 测试支付每日维护成本
        bool maintenancePaid = EconomySystem.Instance.PayDailyMaintenance();
        Debug.Log($"✓ Pay daily maintenance test: {maintenancePaid}");
    }
    
    /// <summary>
    /// 测试每日流程
    /// </summary>
    private void TestDailyFlow()
    {
        Debug.Log("\n--- Testing Daily Flow ---");
        
        // 重置经济系统
        EconomySystem.Instance.ResetEconomy();
        
        // 开始每日流程
        GameManager.Instance.SetGameState(GameState.GamePlaying);
        
        // 模拟顾客支付
        float initialBalance = EconomySystem.Instance.CurrentBalance;
        Debug.Log($"✓ Initial balance before customer payment: {initialBalance}");
        
        // 模拟生成一个顾客并支付
        Customer customer = new GameObject("TestCustomer").AddComponent<CommonCustomer>();
        customer.Initialize("test_customer", CustomerType.Common);
        customer.StartOrdering();
        
        // 模拟顾客支付事件
        EventManager.Instance.TriggerEvent(new CustomerPaidEvent
        {
            Customer = customer,
            Amount = 150f,
            TipAmount = 20f
        });
        
        float afterPaymentBalance = EconomySystem.Instance.CurrentBalance;
        bool paymentReceived = afterPaymentBalance > initialBalance;
        Debug.Log($"✓ Customer payment test: {paymentReceived}, Balance after payment: {afterPaymentBalance}");
        
        // 结束每日流程
        GameManager.Instance.EndDailyFlow();
        
        // 检查业务管理器的每日收入
        float dailyIncome = BusinessManager.Instance.TodayIncome;
        bool dailyIncomeRecorded = dailyIncome > 0f;
        Debug.Log($"✓ Daily income recorded: {dailyIncomeRecorded}, Daily income: {dailyIncome}");
        
        // 清理
        Destroy(customer.gameObject);
    }
    
    /// <summary>
        /// 测试升级系统
        /// </summary>
        private void TestUpgradeSystem()
        {
            Debug.Log("\n--- Testing Upgrade System ---");
            
            // 重置经济系统，确保有足够的金币用于测试
            EconomySystem.Instance.ResetEconomy();
            EconomySystem.Instance.AddIncome(5000f, "Test Funding");
            
            // 测试摊位升级
            TestStallUpgrade();
            
            // 测试工具升级系统逻辑（不依赖实际工具创建）
            TestToolUpgradeLogic();
        }
        
        /// <summary>
        /// 测试摊位升级
        /// </summary>
        private void TestStallUpgrade()
        {
            Debug.Log("\n--- Testing Stall Upgrade ---");
            
            // 检查初始等级
            int initialLevel = StallManager.Instance.StallLevel;
            Debug.Log($"✓ Initial stall level: {initialLevel}");
            
            // 检查是否可以升级
            bool canUpgrade = StallManager.Instance.CanUpgrade();
            Debug.Log($"✓ Can upgrade stall test: {canUpgrade}");
            
            // 执行升级
            bool upgradeSuccess = StallManager.Instance.UpgradeStall();
            Debug.Log($"✓ Upgrade stall test: {upgradeSuccess}");
            
            // 检查升级后的等级
            int afterUpgradeLevel = StallManager.Instance.StallLevel;
            bool levelIncreased = afterUpgradeLevel > initialLevel;
            Debug.Log($"✓ Stall level increase test: {levelIncreased}, New level: {afterUpgradeLevel}");
        }
        
        /// <summary>
        /// 测试工具升级系统逻辑
        /// </summary>
        private void TestToolUpgradeLogic()
        {
            Debug.Log("\n--- Testing Tool Upgrade Logic ---");
            
            // 测试升级成本计算
            ToolLevelSystem levelSystem = new ToolLevelSystem();
            
            // 创建一个临时工具对象用于测试
            GameObject tempToolObj = new GameObject("TempTool");
            Tool tempTool = tempToolObj.AddComponent<Tool>();
            
            // 测试升级成本计算
            ToolUpgradeCost upgradeCost = levelSystem.GetUpgradeCost(tempTool);
            Debug.Log($"✓ Upgrade cost calculation test: {upgradeCost.GoldCost} gold");
            
            // 测试是否可以升级
            bool canUpgrade = levelSystem.CanUpgradeTool(tempTool);
            Debug.Log($"✓ Can upgrade tool logic test: {canUpgrade}");
            
            // 清理
            Destroy(tempToolObj);
        }
    
    private void OnDestroy()
    {
        // 清理资源
        Debug.Log("\n--- Cleaning Up Resources ---");
        EconomySystem.Instance.ResetEconomy();
        Debug.Log("✓ Economy system reset");
    }
}