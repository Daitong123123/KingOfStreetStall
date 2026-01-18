using UnityEngine;
using UI;
using Core;

/// <summary>
/// UI系统测试脚本
/// 测试UI管理器和面板的功能
/// </summary>
public class UISystemTest : MonoBehaviour
{
    #region 测试字段
    private GameObject _testPanelObj;
    private UIPanel _testPanel;
    private GameObject _testMenuPanelObj;
    private MainMenuPanel _testMenuPanel;
    private GameObject _testGamePanelObj;
    private GamePanel _testGamePanel;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "UI系统测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("开始测试UI系统...");
        
        // 初始化测试环境
        SetUp();
        
        // 执行测试
        RunTests();
        
        // 清理测试环境
        TearDown();
        
        // 显示测试结果
        Debug.Log(_testResult);
    }
    #endregion

    #region 测试环境设置与清理
    private void SetUp()
    {
        // 创建测试面板
        _testPanelObj = new GameObject("TestPanel");
        _testPanel = _testPanelObj.AddComponent<UIPanel>();
        
        // 创建测试主菜单面板
        _testMenuPanelObj = new GameObject("TestMainMenuPanel");
        _testMenuPanel = _testMenuPanelObj.AddComponent<MainMenuPanel>();
        
        // 创建测试游戏面板
        _testGamePanelObj = new GameObject("TestGamePanel");
        _testGamePanel = _testGamePanelObj.AddComponent<GamePanel>();
        
        // 确保UI管理器已初始化
        if (UIManager.Instance == null)
        {
            GameObject uiManagerObj = new GameObject("UIManager");
            uiManagerObj.AddComponent<UIManager>();
        }
        
        // 确保事件管理器已初始化
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
        
        // 确保游戏管理器已初始化
        if (GameManager.Instance == null)
        {
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
        }
    }

    private void TearDown()
    {
        // 销毁测试对象
        if (_testPanelObj != null)
            Object.DestroyImmediate(_testPanelObj);
        if (_testMenuPanelObj != null)
            Object.DestroyImmediate(_testMenuPanelObj);
        if (_testGamePanelObj != null)
            Object.DestroyImmediate(_testGamePanelObj);
        
        // 销毁管理器对象
        GameObject[] managers = GameObject.FindGameObjectsWithTag("Manager");
        foreach (GameObject manager in managers)
        {
            Object.DestroyImmediate(manager);
        }
    }
    #endregion

    #region 测试方法
    private void RunTests()
    {
        // 执行所有测试
        TestUIManagerInitialization();
        TestUIPanelShowHide();
        TestUIManagerPanelControl();
        TestMainMenuPanel();
        TestGamePanelUpdates();
    }
    
    /// <summary>
    /// 测试UI管理器是否正确初始化
    /// </summary>
    private void TestUIManagerInitialization()
    {
        try
        {
            // 验证UI管理器实例是否存在
            if (UIManager.Instance != null)
            {
                _testResult += "✓ UI管理器初始化成功\n";
            }
            else
            {
                _testResult += "✗ UI管理器初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ UI管理器初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试面板显示和隐藏功能
    /// </summary>
    private void TestUIPanelShowHide()
    {
        try
        {
            // 测试面板显示功能
            _testPanel.Hide();
            bool isHidden = !_testPanel.IsShowing;
            _testPanel.Show();
            bool isShown = _testPanel.IsShowing;
            
            if (isHidden && isShown)
            {
                _testResult += "✓ 面板显示和隐藏功能正常\n";
            }
            else
            {
                _testResult += "✗ 面板显示和隐藏功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 面板显示和隐藏测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试UI管理器面板控制功能
    /// </summary>
    private void TestUIManagerPanelControl()
    {
        try
        {
            // 确保面板已注册
            UIManager.Instance.RegisterPanel("TestPanel", _testPanel);
            
            // 测试打开面板
            _testPanel.Hide();
            UIManager.Instance.OpenPanel("TestPanel");
            bool openSuccess = _testPanel.IsShowing;
            
            // 测试关闭面板
            UIManager.Instance.ClosePanel("TestPanel");
            bool closeSuccess = !_testPanel.IsShowing;
            
            if (openSuccess && closeSuccess)
            {
                _testResult += "✓ UI管理器面板控制功能正常\n";
            }
            else
            {
                _testResult += "✗ UI管理器面板控制功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ UI管理器面板控制测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试主菜单面板功能
    /// </summary>
    private void TestMainMenuPanel()
    {
        try
        {
            // 确保主菜单面板已注册
            UIManager.Instance.RegisterPanel("MainMenuPanel", _testMenuPanel);
            
            // 调用开始游戏方法
            _testMenuPanel.OnStartGame();
            
            // 验证游戏状态是否已改变
            bool gameStateChanged = GameManager.Instance.CurrentState == GameState.GamePlaying;
            
            if (gameStateChanged)
            {
                _testResult += "✓ 主菜单面板开始游戏功能正常\n";
            }
            else
            {
                _testResult += "✗ 主菜单面板开始游戏功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 主菜单面板测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试游戏面板更新功能
    /// </summary>
    private void TestGamePanelUpdates()
    {
        try
        {
            // 测试更新金币显示
            int testGold = 100;
            _testGamePanel.UpdateGold(testGold);
            
            // 测试更新时间显示
            string testTime = "12:30";
            _testGamePanel.UpdateTime(testTime);
            
            // 测试更新顾客队列显示
            int testQueueLength = 5;
            _testGamePanel.UpdateCustomerQueue(testQueueLength);
            
            _testResult += "✓ 游戏面板更新功能正常\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 游戏面板更新测试失败 - {e.Message}\n";
        }
    }
    #endregion
}

/// <summary>
/// 测试用的金币变化事件
/// </summary>
public class GoldChangedEvent : IEvent
{
    public int NewGold { get; private set; }
    
    public GoldChangedEvent(int newGold)
    {
        NewGold = newGold;
    }
}

/// <summary>
/// 测试用的时间变化事件
/// </summary>
public class TimeChangedEvent : IEvent
{
    public string NewTime { get; private set; }
    
    public TimeChangedEvent(string newTime)
    {
        NewTime = newTime;
    }
}

/// <summary>
/// 测试用的顾客队列变化事件
/// </summary>
public class CustomerQueueChangedEvent : IEvent
{
    public int QueueLength { get; private set; }
    
    public CustomerQueueChangedEvent(int queueLength)
    {
        QueueLength = queueLength;
    }
}

/// <summary>
/// 测试用的加载游戏事件
/// </summary>
public class LoadGameEvent : IEvent
{
    // 加载游戏事件
}