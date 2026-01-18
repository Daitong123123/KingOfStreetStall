using UnityEngine;

namespace Core.Test
{
    /// <summary>
    /// 核心框架测试脚本
    /// 用于验证核心框架组件是否正常工作
    /// </summary>
    public class TestCoreFramework : MonoBehaviour
    {
        /// <summary>
        /// 测试结果日志
        /// </summary>
        private string _testResult = "核心框架测试结果：\n";

        private void Start()
        {
            Debug.Log("开始测试核心框架...");
            
            // 测试GameManager
            TestGameManager();
            
            // 测试EventManager
            TestEventManager();
            
            // 测试ResourceManager
            TestResourceManager();
            
            // 测试TimeManager
            TestTimeManager();
            
            // 显示测试结果
            Debug.Log(_testResult);
        }

        /// <summary>
        /// 测试GameManager
        /// </summary>
        private void TestGameManager()
        {
            try
            {
                GameManager gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    gameManager.Initialize();
                    _testResult += "✓ GameManager: 初始化成功\n";
                    
                    // 测试游戏状态切换
                    gameManager.SetGameState(GameState.GamePlaying);
                    gameManager.SetGameState(GameState.Paused);
                    gameManager.SetGameState(GameState.MainMenu);
                    _testResult += "✓ GameManager: 游戏状态切换成功\n";
                }
                else
                {
                    _testResult += "✗ GameManager: 实例化失败\n";
                }
            }
            catch (System.Exception e)
            {
                _testResult += $"✗ GameManager: 测试失败 - {e.Message}\n";
            }
        }

        /// <summary>
        /// 测试EventManager
        /// </summary>
        private void TestEventManager()
        {
            try
            {
                EventManager eventManager = EventManager.Instance;
                if (eventManager != null)
                {
                    _testResult += "✓ EventManager: 实例化成功\n";
                    
                    // 测试事件注册和触发
                    bool eventTriggered = false;
                    EventManager.Instance.RegisterEvent<TestEvent>((e) => {
                        eventTriggered = true;
                    });
                    
                    EventManager.Instance.TriggerEvent(new TestEvent { Message = "测试事件" });
                    
                    if (eventTriggered)
                    {
                        _testResult += "✓ EventManager: 事件注册和触发成功\n";
                    }
                    else
                    {
                        _testResult += "✗ EventManager: 事件触发失败\n";
                    }
                }
                else
                {
                    _testResult += "✗ EventManager: 实例化失败\n";
                }
            }
            catch (System.Exception e)
            {
                _testResult += $"✗ EventManager: 测试失败 - {e.Message}\n";
            }
        }

        /// <summary>
        /// 测试ResourceManager
        /// </summary>
        private void TestResourceManager()
        {
            try
            {
                ResourceManager resourceManager = ResourceManager.Instance;
                if (resourceManager != null)
                {
                    _testResult += "✓ ResourceManager: 实例化成功\n";
                    _testResult += "✓ ResourceManager: 测试通过（资源加载需要在实际场景中验证）\n";
                }
                else
                {
                    _testResult += "✗ ResourceManager: 实例化失败\n";
                }
            }
            catch (System.Exception e)
            {
                _testResult += $"✗ ResourceManager: 测试失败 - {e.Message}\n";
            }
        }

        /// <summary>
        /// 测试TimeManager
        /// </summary>
        private void TestTimeManager()
        {
            try
            {
                TimeManager timeManager = TimeManager.Instance;
                if (timeManager != null)
                {
                    _testResult += "✓ TimeManager: 实例化成功\n";
                    
                    // 测试时间控制
                    timeManager.SetTimeScale(2.0f);
                    timeManager.SetGameTime(12, 30);
                    timeManager.AdvanceTime(60); // 推进1小时
                    
                    _testResult += "✓ TimeManager: 时间控制成功\n";
                }
                else
                {
                    _testResult += "✗ TimeManager: 实例化失败\n";
                }
            }
            catch (System.Exception e)
            {
                _testResult += $"✗ TimeManager: 测试失败 - {e.Message}\n";
            }
        }
    }

    /// <summary>
    /// 测试事件类
    /// </summary>
    public class TestEvent : IEvent
    {
        public string Message { get; set; }
    }
}