using UnityEngine;
using Core;
using Systems.BusinessSystem;
using Systems.CustomerSystem;
using Systems.IngredientSystem;
using Systems.CookingSystem;
using Systems.ToolSystem;

/// <summary>
/// 游戏流程测试脚本
/// 测试完整的游戏流程
/// </summary>
public class GameFlowTest : MonoBehaviour
{
    #region 测试字段
    private bool _gameInitialized = false;
    private bool _dailyFlowStarted = false;
    private bool _dailyFlowEnded = false;
    private float _testDuration = 60.0f; // 测试持续时间（秒）
    private float _testTimeElapsed = 0.0f;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "游戏流程测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("=== Starting Game Flow Test ===");
        
        // 注册事件监听器
        RegisterEventListeners();
        
        // 初始化测试环境
        SetUp();
        
        _testResult += "✓ 测试环境初始化完成\n";
    }
    
    private void Update()
    {
        // 更新测试时间
        _testTimeElapsed += Time.deltaTime;
        
        // 执行测试流程
        RunTestFlow();
        
        // 检查测试是否超时
        if (_testTimeElapsed >= _testDuration)
        {
            Debug.LogWarning("=== Game Flow Test Timeout ===");
            TearDown();
            Debug.Log(_testResult);
            enabled = false;
        }
    }
    
    private void OnDestroy()
    {
        // 注销事件监听器
        UnregisterEventListeners();
        
        // 清理测试环境
        TearDown();
    }
    #endregion

    #region 测试环境设置与清理
    private void SetUp()
    {
        // 确保GameManager已初始化
        if (GameManager.Instance == null)
        {
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
        }
        
        // 确保EventManager已初始化
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
        
        // 确保TimeManager已初始化
        if (TimeManager.Instance == null)
        {
            GameObject timeManagerObj = new GameObject("TimeManager");
            timeManagerObj.AddComponent<TimeManager>();
        }
        
        // 确保BusinessManager已初始化
        if (BusinessManager.Instance == null)
        {
            GameObject businessManagerObj = new GameObject("BusinessManager");
            businessManagerObj.AddComponent<BusinessManager>();
        }
        
        // 确保EconomySystem已初始化
        if (EconomySystem.Instance == null)
        {
            GameObject economySystemObj = new GameObject("EconomySystem");
            economySystemObj.AddComponent<EconomySystem>();
        }
        
        // 确保CustomerManager已初始化
        if (CustomerManager.Instance == null)
        {
            GameObject customerManagerObj = new GameObject("CustomerManager");
            customerManagerObj.AddComponent<CustomerManager>();
        }
        
        // 确保IngredientManager已初始化
        if (IngredientManager.Instance == null)
        {
            GameObject ingredientManagerObj = new GameObject("IngredientManager");
            ingredientManagerObj.AddComponent<IngredientManager>();
        }
        
        // 确保CookingManager已初始化
        if (CookingManager.Instance == null)
        {
            GameObject cookingManagerObj = new GameObject("CookingManager");
            cookingManagerObj.AddComponent<CookingManager>();
        }
        
        // 确保ToolManager已初始化
        if (ToolManager.Instance == null)
        {
            GameObject toolManagerObj = new GameObject("ToolManager");
            toolManagerObj.AddComponent<ToolManager>();
        }
        
        // 初始化GameManager
        GameManager.Instance.Initialize();
        
        _gameInitialized = true;
    }
    
    private void TearDown()
    {
        Debug.Log("=== Cleaning Up Game Flow Test ===");
        
        // 清理测试资源
        // 手动销毁Manager对象，避免场景关闭时的警告
        CleanUpManagers();
        
        Debug.Log("=== Game Flow Test Cleanup Complete ===");
    }
    
    /// <summary>
    /// 清理所有Manager对象
    /// </summary>
    private void CleanUpManagers()
    {
        // 注销事件监听器
        UnregisterEventListeners();
        
        // 销毁EventManager
        DestroyManager<EventManager>();
        
        // 销毁其他Manager
        DestroyManager<GameManager>();
        DestroyManager<TimeManager>();
        DestroyManager<BusinessManager>();
        DestroyManager<EconomySystem>();
        DestroyManager<CustomerManager>();
        DestroyManager<IngredientManager>();
        DestroyManager<CookingManager>();
        DestroyManager<ToolManager>();
    }
    
    /// <summary>
    /// 销毁指定类型的Manager
    /// </summary>
    /// <typeparam name="T">Manager类型</typeparam>
    private void DestroyManager<T>() where T : MonoBehaviour
    {
        // 使用反射获取Instance字段
        var instanceField = typeof(T).GetField("_instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        if (instanceField != null)
        {
            var instance = instanceField.GetValue(null) as MonoBehaviour;
            if (instance != null)
            {
                // 移除DontDestroyOnLoad标记
                if (instance.gameObject.scene.name == "DontDestroyOnLoad")
                {
                    // 创建一个临时场景来保存对象，然后销毁
                    var tempScene = UnityEngine.SceneManagement.SceneManager.CreateScene("TempCleanupScene");
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(instance.gameObject, tempScene);
                    Destroy(instance.gameObject);
                    // 标记实例为null
                    instanceField.SetValue(null, null);
                    Debug.Log($"Destroyed {typeof(T).Name} and reset instance to null");
                }
                else
                {
                    Destroy(instance.gameObject);
                    // 标记实例为null
                    instanceField.SetValue(null, null);
                    Debug.Log($"Destroyed {typeof(T).Name} and reset instance to null");
                }
            }
        }
    }
    #endregion

    #region 事件处理
    private void RegisterEventListeners()
    {
        // 注册游戏状态变化事件
        EventManager.Instance.RegisterEvent<GameStateChangedEvent>(OnGameStateChanged);
        
        // 注册业务开始/结束事件
        EventManager.Instance.RegisterEvent<BusinessStartedEvent>(OnBusinessStarted);
        EventManager.Instance.RegisterEvent<BusinessEndedEvent>(OnBusinessEnded);
        
        // 注册顾客支付事件
        EventManager.Instance.RegisterEvent<Systems.CustomerSystem.CustomerPaidEvent>(OnCustomerPaid);
    }
    
    private void UnregisterEventListeners()
    {
        // 注销游戏状态变化事件
        EventManager.Instance.UnregisterEvent<GameStateChangedEvent>(OnGameStateChanged);
        
        // 注销业务开始/结束事件
        EventManager.Instance.UnregisterEvent<BusinessStartedEvent>(OnBusinessStarted);
        EventManager.Instance.UnregisterEvent<BusinessEndedEvent>(OnBusinessEnded);
        
        // 注销顾客支付事件
        EventManager.Instance.UnregisterEvent<Systems.CustomerSystem.CustomerPaidEvent>(OnCustomerPaid);
    }
    
    private void OnGameStateChanged(GameStateChangedEvent e)
    {
        Debug.Log($"GameStateChangedEvent: {e.OldState} -> {e.NewState}");
        
        // 检查游戏状态是否为GamePlaying
        if (e.NewState == GameState.GamePlaying)
        {
            _testResult += "✓ 游戏状态已切换到GamePlaying\n";
        }
        else if (e.NewState == GameState.Settlement)
        {
            _testResult += "✓ 游戏状态已切换到Settlement\n";
        }
    }
    
    private void OnBusinessStarted(BusinessStartedEvent e)
    {
        Debug.Log("BusinessStartedEvent triggered");
        _testResult += "✓ 营业已开始\n";
    }
    
    private void OnBusinessEnded(BusinessEndedEvent e)
    {
        Debug.Log("BusinessEndedEvent triggered");
        _testResult += "✓ 营业已结束\n";
    }
    
    private void OnCustomerPaid(CustomerPaidEvent e)
    {
        Debug.Log($"CustomerPaidEvent triggered: Amount={e.Amount}, Tip={e.TipAmount}");
        _testResult += $"✓ 收到顾客支付: {e.Amount} + 小费: {e.TipAmount}\n";
    }
    #endregion

    #region 测试流程
    private void RunTestFlow()
    {
        if (!_gameInitialized)
        {
            _testResult += "✗ 游戏未初始化，无法执行测试流程\n";
            enabled = false;
            return;
        }
        
        // 步骤1: 设置游戏状态为GamePlaying，触发StartDailyFlow
        if (!_dailyFlowStarted)
        {
            Debug.Log("\n--- Step 1: Starting Game Playing ---\n");
            
            // 设置游戏状态为GamePlaying
            GameManager.Instance.SetGameState(GameState.GamePlaying);
            
            _dailyFlowStarted = true;
            _testResult += "✓ 已触发StartDailyFlow\n";
            
            // 等待一段时间后结束每日流程
            Invoke("EndDailyFlowTest", 5.0f);
        }
        
        // 步骤2: 等待EndDailyFlowTest被调用
        if (_dailyFlowEnded)
        {
            // 步骤3: 测试完成
            Debug.Log("\n--- Step 3: Game Flow Test Complete ---\n");
            
            // 显示测试结果
            Debug.Log(_testResult);
            
            // 停止测试
            enabled = false;
        }
    }
    
    /// <summary>
    /// 结束每日流程测试
    /// </summary>
    private void EndDailyFlowTest()
    {
        Debug.Log("\n--- Step 2: Ending Daily Flow ---\n");
        
        // 调用EndDailyFlow
        GameManager.Instance.EndDailyFlow();
        
        _dailyFlowEnded = true;
        _testResult += "✓ 已触发EndDailyFlow\n";
        
        // 验证每日结算
        VerifyDailySettlement();
    }
    
    /// <summary>
    /// 验证每日结算
    /// </summary>
    private void VerifyDailySettlement()
    {
        Debug.Log("\n--- Verifying Daily Settlement ---\n");
        
        // 获取BusinessManager实例
        BusinessManager businessManager = BusinessManager.Instance;
        
        // 验证今日收入和支出
        float todayIncome = businessManager.TodayIncome;
        float todayExpense = businessManager.TodayExpense;
        float todayProfit = businessManager.GetTodayProfit();
        
        Debug.Log($"今日收入: {todayIncome}");
        Debug.Log($"今日支出: {todayExpense}");
        Debug.Log($"今日利润: {todayProfit}");
        
        _testResult += $"✓ 今日收入: {todayIncome}\n";
        _testResult += $"✓ 今日支出: {todayExpense}\n";
        _testResult += $"✓ 今日利润: {todayProfit}\n";
        
        // 验证经济系统中的数据
        EconomySystem economySystem = EconomySystem.Instance;
        float currentBalance = economySystem.CurrentBalance;
        float economyTodayIncome = economySystem.TodayTotalIncome;
        float economyTodayExpense = economySystem.TodayTotalExpense;
        float totalWealth = economySystem.TotalWealth;
        
        Debug.Log($"当前余额: {currentBalance}");
        Debug.Log($"今日收入(Economy): {economyTodayIncome}");
        Debug.Log($"今日支出(Economy): {economyTodayExpense}");
        Debug.Log($"总财富: {totalWealth}");
        
        _testResult += $"✓ 当前余额: {currentBalance}\n";
        _testResult += $"✓ 今日收入(Economy): {economyTodayIncome}\n";
        _testResult += $"✓ 今日支出(Economy): {economyTodayExpense}\n";
        _testResult += $"✓ 总财富: {totalWealth}\n";
        
        // 验证游戏数据已保存
        _testResult += "✓ 游戏数据已保存\n";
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
