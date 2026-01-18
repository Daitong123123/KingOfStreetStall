using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Core;
using Systems.CustomerSystem;

/// <summary>
/// 顾客系统事件测试脚本
/// 用于测试CustomerSystem的事件功能
/// </summary>
public class CustomerSystemEventTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== Starting Customer System Event Test ===");
        
        // 初始化系统
        InitializeSystems();
        
        // 执行测试
        GameStateChangedEventTest();
        CustomerManagerEventSubscriptionTest();
        
        Debug.Log("=== Customer System Event Test Completed ===");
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
        
        // 初始化CustomerManager
        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.Initialize();
            Debug.Log("✓ CustomerManager initialized");
        }
        else
        {
            Debug.Log("✗ CustomerManager initialization failed");
        }
    }
    
    /// <summary>
    /// 测试GameStateChangedEvent事件
    /// </summary>
    private void GameStateChangedEventTest()
    {
        Debug.Log("\n--- Testing GameStateChangedEvent ---");
        
        // 确保EventManager已经初始化
        EventManager eventManager = EventManager.Instance;
        if (eventManager == null)
        {
            Debug.Log("✗ EventManager is null");
            return;
        }
        
        // 确保CustomerManager已经初始化
        CustomerManager customerManager = CustomerManager.Instance;
        if (customerManager == null)
        {
            Debug.Log("✗ CustomerManager is null");
            return;
        }
        
        // 测试GameState枚举是否可以访问
        GameState oldState = GameState.MainMenu;
        GameState newState = GameState.InGame;
        
        // 测试GameStateChangedEvent是否可以创建
        GameStateChangedEvent gameStateEvent = new GameStateChangedEvent
        {
            OldState = oldState,
            NewState = newState
        };
        
        if (gameStateEvent != null && 
            gameStateEvent.OldState == oldState && 
            gameStateEvent.NewState == newState)
        {
            Debug.Log("✓ GameStateChangedEvent creation works correctly");
            Debug.Log($"✓ Event data: {oldState} -> {newState}");
        }
        else
        {
            Debug.Log("✗ GameStateChangedEvent creation failed");
        }
    }
    
    /// <summary>
    /// 测试CustomerManager事件订阅
    /// </summary>
    private void CustomerManagerEventSubscriptionTest()
    {
        Debug.Log("\n--- Testing CustomerManager Event Subscription ---");
        
        // 确保EventManager已经初始化
        EventManager eventManager = EventManager.Instance;
        if (eventManager == null)
        {
            Debug.Log("✗ EventManager is null");
            return;
        }
        
        // 检查CustomerManager是否已经订阅了GameStateChangedEvent
        int listenerCount = eventManager.GetListenerCount<GameStateChangedEvent>();
        if (listenerCount > 0)
        {
            Debug.Log($"✓ CustomerManager is subscribed to GameStateChangedEvent");
            Debug.Log($"✓ Listener count: {listenerCount}");
        }
        else
        {
            Debug.Log("✗ CustomerManager is not subscribed to GameStateChangedEvent");
        }
        
        // 测试手动触发事件
        Debug.Log("\n--- Testing Event Trigger ---");
        GameStateChangedEvent testEvent = new GameStateChangedEvent
        {
            OldState = GameState.MainMenu,
            NewState = GameState.InGame
        };
        
        eventManager.TriggerEvent(testEvent);
        Debug.Log("✓ GameStateChangedEvent triggered successfully");
    }
}