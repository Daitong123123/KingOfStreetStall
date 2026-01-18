using UnityEngine;
using GameInput;
using Core;

/// <summary>
/// 输入系统测试脚本
/// 测试输入管理器和输入映射器的功能
/// </summary>
public class InputSystemTest : MonoBehaviour
{
    #region 测试字段
    private InputManager _inputManager;
    private InputMapper _inputMapper;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "输入系统测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("开始测试输入系统...");
        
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
        // 确保事件管理器已初始化
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
        
        // 获取或创建输入管理器
        _inputManager = InputManager.Instance;
        
        // 创建输入映射器实例用于测试
        _inputMapper = new InputMapper();
    }

    private void TearDown()
    {
        // 销毁测试对象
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
        TestInputManagerInitialization();
        TestInputMapperInitialization();
        TestInputMapperMapping();
        TestInputManagerMethods();
    }
    
    /// <summary>
    /// 测试输入管理器初始化
    /// </summary>
    private void TestInputManagerInitialization()
    {
        try
        {
            // 验证输入管理器实例是否存在
            if (_inputManager != null)
            {
                // 手动调用Initialize方法，确保初始化完成
                _inputManager.Initialize();
                
                if (_inputManager.IsInitialized)
                {
                    _testResult += "✓ 输入管理器初始化成功\n";
                }
                else
                {
                    _testResult += "✗ 输入管理器初始化失败\n";
                }
            }
            else
            {
                _testResult += "✗ 输入管理器初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 输入管理器初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试输入映射器初始化
    /// </summary>
    private void TestInputMapperInitialization()
    {
        try
        {
            // 验证输入映射器实例是否存在
            if (_inputMapper != null)
            {
                _testResult += "✓ 输入映射器初始化成功\n";
            }
            else
            {
                _testResult += "✗ 输入映射器初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 输入映射器初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试输入映射器映射功能
    /// </summary>
    private void TestInputMapperMapping()
    {
        try
        {
            // 测试键盘输入映射
            _inputMapper.MapInput(KeyCode.Space, "Jump");
            string jumpAction = _inputMapper.GetActionName(KeyCode.Space);
            bool keyboardMappingSuccess = jumpAction == "Jump";
            
            // 测试鼠标输入映射
            _inputMapper.MapInput(MouseButton.Left, "PrimaryAction");
            string primaryAction = _inputMapper.GetActionName(MouseButton.Left);
            bool mouseMappingSuccess = primaryAction == "PrimaryAction";
            
            // 测试触摸输入映射
            _inputMapper.MapInput(0, "TouchAction");
            string touchAction = _inputMapper.GetActionName(0);
            bool touchMappingSuccess = touchAction == "TouchAction";
            
            // 测试移除映射
            _inputMapper.RemoveMapping(KeyCode.Space);
            string removedAction = _inputMapper.GetActionName(KeyCode.Space);
            bool removeMappingSuccess = removedAction == string.Empty;
            
            if (keyboardMappingSuccess && mouseMappingSuccess && touchMappingSuccess && removeMappingSuccess)
            {
                _testResult += "✓ 输入映射器映射功能正常\n";
            }
            else
            {
                _testResult += "✗ 输入映射器映射功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 输入映射器映射功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试输入管理器方法
    /// </summary>
    private void TestInputManagerMethods()
    {
        try
        {
            // 测试输入设置
            _inputManager.EnableMouseInput = false;
            bool mouseInputDisabled = !_inputManager.EnableMouseInput;
            
            _inputManager.EnableMouseInput = true;
            bool mouseInputEnabled = _inputManager.EnableMouseInput;
            
            if (mouseInputDisabled && mouseInputEnabled)
            {
                _testResult += "✓ 输入管理器方法正常\n";
            }
            else
            {
                _testResult += "✗ 输入管理器方法异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 输入管理器方法测试失败 - {e.Message}\n";
        }
    }
    #endregion
}
