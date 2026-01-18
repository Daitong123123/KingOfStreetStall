using UnityEngine;
using Animation;
using Core;

/// <summary>
/// 动画系统测试脚本
/// 测试动画管理器和精灵动画的功能
/// </summary>
public class AnimationSystemTest : MonoBehaviour
{
    #region 测试字段
    private GameObject _testObj;
    private SpriteAnimation _testAnimation;
    private Sprite[] _testSprites;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "动画系统测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("开始测试动画系统...");
        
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
        // 创建测试对象
        _testObj = new GameObject("TestObj");
        _testObj.AddComponent<SpriteRenderer>();
        _testAnimation = _testObj.AddComponent<SpriteAnimation>();
        
        // 创建测试精灵
        _testSprites = new Sprite[2];
        // 创建两个简单的测试精灵
        for (int i = 0; i < _testSprites.Length; i++)
        {
            Texture2D texture = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int j = 0; j < colors.Length; j++)
            {
                colors[j] = i == 0 ? Color.red : Color.blue;
            }
            texture.SetPixels(colors);
            texture.Apply();
            
            _testSprites[i] = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
        }
        
        // 设置动画属性
        _testAnimation.SetSpriteFrames(_testSprites);
        _testAnimation.SetFrameRate(12f);
        _testAnimation.SetLoop(true);
        
        // 确保动画管理器已初始化
        if (AnimationManager.Instance == null)
        {
            GameObject animationManagerObj = new GameObject("AnimationManager");
            animationManagerObj.AddComponent<AnimationManager>();
        }
        
        // 确保事件管理器已初始化
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
    }

    private void TearDown()
    {
        // 销毁测试对象
        if (_testObj != null)
            Object.DestroyImmediate(_testObj);
        
        // 销毁测试精灵
        if (_testSprites != null)
        {
            foreach (Sprite sprite in _testSprites)
            {
                if (sprite != null)
                {
                    Object.DestroyImmediate(sprite.texture);
                    Object.DestroyImmediate(sprite);
                }
            }
        }
        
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
        TestAnimationManagerInitialization();
        TestSpriteAnimationInitialization();
        TestSpriteAnimationPlayStop();
        TestSpriteAnimationPauseResume();
        TestAnimationManagerControl();
        TestSpriteAnimationSettings();
    }
    
    /// <summary>
    /// 测试动画管理器是否正确初始化
    /// </summary>
    private void TestAnimationManagerInitialization()
    {
        try
        {
            // 验证动画管理器实例是否存在
            if (AnimationManager.Instance != null)
            {
                _testResult += "✓ 动画管理器初始化成功\n";
            }
            else
            {
                _testResult += "✗ 动画管理器初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 动画管理器初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试精灵动画是否正确初始化
    /// </summary>
    private void TestSpriteAnimationInitialization()
    {
        try
        {
            // 初始化动画
            _testAnimation.Initialize();
            
            // 验证动画是否已初始化
            bool isInitialized = _testAnimation.IsInitialized;
            bool isStopped = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Stopped;
            
            if (isInitialized && isStopped)
            {
                _testResult += "✓ 精灵动画初始化正常\n";
            }
            else
            {
                _testResult += "✗ 精灵动画初始化异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 精灵动画初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试精灵动画播放和停止功能
    /// </summary>
    private void TestSpriteAnimationPlayStop()
    {
        try
        {
            // 初始化动画
            _testAnimation.Initialize();
            
            // 测试播放动画
            _testAnimation.Play();
            bool isPlaying = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Playing;
            
            // 测试停止动画
            _testAnimation.Stop();
            bool isStopped = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Stopped;
            bool isFrameZero = _testAnimation.CurrentFrameIndex == 0;
            
            if (isPlaying && isStopped && isFrameZero)
            {
                _testResult += "✓ 精灵动画播放和停止功能正常\n";
            }
            else
            {
                _testResult += "✗ 精灵动画播放和停止功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 精灵动画播放和停止测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试精灵动画暂停和恢复功能
    /// </summary>
    private void TestSpriteAnimationPauseResume()
    {
        try
        {
            // 初始化动画
            _testAnimation.Initialize();
            
            // 测试暂停和恢复
            _testAnimation.Play();
            _testAnimation.Pause();
            bool isPaused = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Paused;
            
            _testAnimation.Resume();
            bool isResumed = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Playing;
            
            if (isPaused && isResumed)
            {
                _testResult += "✓ 精灵动画暂停和恢复功能正常\n";
            }
            else
            {
                _testResult += "✗ 精灵动画暂停和恢复功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 精灵动画暂停和恢复测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试动画管理器控制功能
    /// </summary>
    private void TestAnimationManagerControl()
    {
        try
        {
            // 初始化动画
            _testAnimation.Initialize();
            
            // 确保动画已注册
            AnimationManager.Instance.RegisterAnimation(_testObj, _testAnimation.AnimationName, _testAnimation);
            
            // 测试通过动画管理器播放动画
            AnimationManager.Instance.PlayAnimation(_testObj, _testAnimation.AnimationName);
            bool playSuccess = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Playing;
            
            // 测试通过动画管理器暂停动画
            AnimationManager.Instance.PauseAnimation(_testObj, _testAnimation.AnimationName);
            bool pauseSuccess = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Paused;
            
            // 测试通过动画管理器停止动画
            AnimationManager.Instance.StopAnimation(_testObj, _testAnimation.AnimationName);
            bool stopSuccess = _testAnimation.CurrentState == SpriteAnimation.AnimationState.Stopped;
            
            if (playSuccess && pauseSuccess && stopSuccess)
            {
                _testResult += "✓ 动画管理器控制功能正常\n";
            }
            else
            {
                _testResult += "✗ 动画管理器控制功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 动画管理器控制测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试精灵动画设置功能
    /// </summary>
    private void TestSpriteAnimationSettings()
    {
        try
        {
            // 测试帧速率设置
            float newFrameRate = 24f;
            _testAnimation.SetFrameRate(newFrameRate);
            bool frameRateSuccess = _testAnimation.FrameRate == newFrameRate;
            
            // 测试循环设置
            _testAnimation.SetLoop(false);
            bool loopFalseSuccess = !_testAnimation.Loop;
            _testAnimation.SetLoop(true);
            bool loopTrueSuccess = _testAnimation.Loop;
            
            // 测试帧序列设置
            Sprite[] newSprites = new Sprite[3];
            for (int i = 0; i < newSprites.Length; i++)
            {
                Texture2D texture = new Texture2D(32, 32);
                Color[] colors = new Color[32 * 32];
                for (int j = 0; j < colors.Length; j++)
                {
                    colors[j] = i == 0 ? Color.green : i == 1 ? Color.yellow : Color.red;
                }
                texture.SetPixels(colors);
                texture.Apply();
                
                newSprites[i] = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
            }
            
            _testAnimation.SetSpriteFrames(newSprites);
            bool spriteFramesSuccess = _testAnimation.SpriteFrames.Length == newSprites.Length;
            
            // 销毁新创建的精灵
            foreach (Sprite sprite in newSprites)
            {
                if (sprite != null)
                {
                    Object.DestroyImmediate(sprite.texture);
                    Object.DestroyImmediate(sprite);
                }
            }
            
            if (frameRateSuccess && loopFalseSuccess && loopTrueSuccess && spriteFramesSuccess)
            {
                _testResult += "✓ 精灵动画设置功能正常\n";
            }
            else
            {
                _testResult += "✗ 精灵动画设置功能异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 精灵动画设置测试失败 - {e.Message}\n";
        }
    }
    #endregion
}
