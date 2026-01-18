using System.Collections.Generic;
using UnityEngine;
using Audio;
using Core;

/// <summary>
/// 音效系统测试脚本
/// 测试音效管理器和音频池的功能
/// </summary>
public class AudioSystemTest : MonoBehaviour
{
    #region 测试字段
    private SoundManager _soundManager;
    private AudioPool _audioPool;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "音效系统测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("开始测试音效系统...");
        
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
        
        // 确保资源管理器已初始化
        if (ResourceManager.Instance == null)
        {
            GameObject resourceManagerObj = new GameObject("ResourceManager");
            resourceManagerObj.AddComponent<ResourceManager>();
        }
        
        // 获取或创建音效管理器
        _soundManager = SoundManager.Instance;
        
        // 创建音频池实例用于测试
        _audioPool = new AudioPool();
    }

    private void TearDown()
    {
        // 停止所有声音
        _soundManager.StopAllSounds();
        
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
        TestSoundManagerInitialization();
        TestAudioPoolInitialization();
        TestAudioPoolFunctionality();
        TestSoundManagerMethods();
    }
    
    /// <summary>
    /// 测试音效管理器初始化
    /// </summary>
    private void TestSoundManagerInitialization()
    {
        try
        {
            // 验证音效管理器实例是否存在
            if (_soundManager != null)
            {
                // 手动调用Initialize方法，确保初始化完成
                _soundManager.Initialize();
                
                // 添加音频监听器，避免警告
                if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
                {
                    Camera.main.gameObject.AddComponent<AudioListener>();
                }
                
                if (_soundManager.IsInitialized)
                {
                    _testResult += "✓ 音效管理器初始化成功\n";
                }
                else
                {
                    _testResult += "✗ 音效管理器初始化失败\n";
                }
            }
            else
            {
                _testResult += "✗ 音效管理器初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 音效管理器初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试音频池初始化
    /// </summary>
    private void TestAudioPoolInitialization()
    {
        try
        {
            // 验证音频池实例是否存在
            if (_audioPool != null)
            {
                _testResult += "✓ 音频池初始化成功\n";
            }
            else
            {
                _testResult += "✗ 音频池初始化失败\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 音频池初始化测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试音频池功能
    /// </summary>
    private void TestAudioPoolFunctionality()
    {
        try
        {
            // 测试获取多个音频源
            List<AudioSource> audioSources = new List<AudioSource>();
            bool allGetSuccess = true;
            
            // 获取5个音频源
            for (int i = 0; i < 5; i++)
            {
                AudioSource audioSource = _audioPool.GetAudioSource();
                if (audioSource == null)
                {
                    allGetSuccess = false;
                    break;
                }
                audioSources.Add(audioSource);
            }
            
            // 归还所有音频源
            foreach (AudioSource audioSource in audioSources)
            {
                _audioPool.ReturnAudioSource(audioSource);
            }
            
            // 再次获取5个音频源，验证池化功能
            List<AudioSource> audioSources2 = new List<AudioSource>();
            for (int i = 0; i < 5; i++)
            {
                AudioSource audioSource = _audioPool.GetAudioSource();
                if (audioSource == null)
                {
                    allGetSuccess = false;
                    break;
                }
                audioSources2.Add(audioSource);
            }
            
            // 验证所有获取操作都成功
            if (allGetSuccess && audioSources.Count == 5 && audioSources2.Count == 5)
            {
                _testResult += "✓ 音频池功能正常\n";
            }
            else
            {
                _testResult += "✗ 音频池功能异常\n";
            }
            
            // 归还所有音频源
            foreach (AudioSource audioSource in audioSources2)
            {
                _audioPool.ReturnAudioSource(audioSource);
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 音频池功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试音效管理器方法
    /// </summary>
    private void TestSoundManagerMethods()
    {
        try
        {
            // 测试播放音效方法（使用不存在的音效，应该返回警告但不崩溃）
            _soundManager.PlaySoundEffect("NonexistentSound");
            
            // 测试播放背景音乐方法（使用不存在的音乐，应该返回警告但不崩溃）
            _soundManager.PlayMusic("NonexistentMusic");
            
            // 测试停止所有声音方法
            _soundManager.StopAllSounds();
            
            // 测试音量设置
            float testVolume = 0.7f;
            _soundManager.SoundEffectVolume = testVolume;
            _soundManager.MusicVolume = testVolume;
            bool volumeSetSuccess = _soundManager.SoundEffectVolume == testVolume && 
                                  _soundManager.MusicVolume == testVolume;
            
            if (volumeSetSuccess)
            {
                _testResult += "✓ 音效管理器方法正常\n";
            }
            else
            {
                _testResult += "✗ 音效管理器方法异常\n";
            }
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 音效管理器方法测试失败 - {e.Message}\n";
        }
    }
    #endregion
}
