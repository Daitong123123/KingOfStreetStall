# 街头美食王 - 游戏验证面板注销问题分析报告

## 1. 问题描述

根据日志信息，游戏验证场景中出现了以下问题：
- GameManager和UIManager都被正确初始化
- 所有面板都被成功注册（SettingsPanel、GamePanel、MainMenuPanel）
- MainMenuPanel被手动显示
- 但随后UIManager被销毁，导致所有面板被注销

日志关键信息：
```
Manually showing MainMenuPanel
UnityEngine.Debug:Log (object)
UI.UIManager:Initialize () (at Assets/UI/UIManager.cs:75)
UI.UIManager:Start () (at Assets/UI/UIManager.cs:54)

Opened panel: MainMenuPanel
UnityEngine.Debug:Log (object)
UI.UIManager:OpenPanel (string) (at Assets/UI/UIManager.cs:176)
UI.UIManager:Initialize () (at Assets/UI/UIManager.cs:76)
UI.UIManager:Start () (at Assets/UI/UIManager.cs:54)

Unregistered listener for event: GameStateChangedEvent
UnityEngine.Debug:Log (object)
Core.EventManager:UnregisterEvent<Core.GameStateChangedEvent> (System.Action`1<Core.GameStateChangedEvent>) (at Assets/Core/EventManager.cs:120)
UI.UIManager:OnDestroy () (at Assets/UI/UIManager.cs:315)

Unregistered panel: MainMenuPanel
UnityEngine.Debug:Log (object)
UI.UIManager:UnregisterPanel (string) (at Assets/UI/UIManager.cs:147)
UI.UIPanel:OnDestroy () (at Assets/UI/UIPanel.cs:155)
```

## 2. 原因分析

### 2.1 UIManager被意外销毁

从日志可以看出，UIManager的OnDestroy方法被调用了，导致：
1. 移除了GameStateChangedEvent事件监听器
2. 所有UIPanel的OnDestroy方法被调用
3. 所有面板从UIManager中注销

### 2.2 单例模式冲突

UIManager实现了单例模式并设置了DontDestroyOnLoad，但仍然被销毁了。可能的原因：

1. **场景中已有UIManager对象**：
   - 场景中已经存在一个UIManager对象
   - 当单例模式的Instance属性被访问时，创建了一个新的UIManager对象
   - 旧的UIManager对象被销毁，导致OnDestroy被调用

2. **场景切换**：
   - 游戏状态变化可能导致场景切换
   - 虽然设置了DontDestroyOnLoad，但某些特殊情况下UIManager可能仍然被销毁

3. **UIPanel是场景对象**：
   - UIPanel是场景中的对象，不是DontDestroyOnLoad
   - 当场景卸载或重新加载时，UIPanel会被销毁
   - 导致UIPanel的OnDestroy方法被调用，面板被注销

4. **游戏状态变化导致UI重置**：
   - 游戏状态变化可能触发了UI的重置逻辑
   - 导致UIManager被重置或销毁

### 2.3 场景初始化冲突

从日志可以看出，UIManager的Start方法被调用了，这意味着UIManager是通过场景对象创建的，而不是通过单例模式的Instance属性创建的。这可能导致：

1. 场景中的UIManager对象和单例模式创建的UIManager对象冲突
2. 当单例模式的Instance属性被访问时，销毁了场景中的UIManager对象
3. 导致OnDestroy方法被调用，面板被注销

## 3. 解决方案

### 3.1 优化单例模式实现

修改UIManager和GameManager的单例模式实现，确保它们不会被意外销毁：

```csharp
// 在UIManager.cs和GameManager.cs中修改单例模式实现
private static UIManager _instance;
public static UIManager Instance
{
    get
    {
        if (_instance == null)
        {
            // 先尝试查找场景中是否已有UIManager对象
            UIManager existingManager = GameObject.FindObjectOfType<UIManager>();
            if (existingManager != null)
            {
                _instance = existingManager;
                // 设置为DontDestroyOnLoad
                DontDestroyOnLoad(existingManager.gameObject);
                Debug.Log("Found existing UIManager, setting as singleton instance");
            }
            else
            {
                // 如果没有找到，创建新的UIManager对象
                GameObject uiManagerObj = new GameObject("UIManager");
                _instance = uiManagerObj.AddComponent<UIManager>();
                DontDestroyOnLoad(uiManagerObj);
                Debug.Log("Created new UIManager singleton instance");
            }
        }
        return _instance;
    }
}
```

### 3.2 优化Awake方法，避免重复创建

修改UIManager和GameManager的Awake方法，确保它们不会被重复创建和销毁：

```csharp
// 在UIManager.cs和GameManager.cs中修改Awake方法
private void Awake()
{
    // 确保单例唯一性
    if (_instance != null && _instance != this)
    {
        Debug.LogWarning($"Duplicate {GetType().Name} found, destroying this instance");
        // 如果已有实例，不销毁当前对象，而是将当前对象设置为单例实例
        // 避免OnDestroy被调用，导致面板被注销
        _instance = this;
        DontDestroyOnLoad(gameObject);
        return;
    }
    
    _instance = this;
    DontDestroyOnLoad(gameObject);
    Debug.Log($"{GetType().Name} Awake called, setting as singleton instance");
}
```

### 3.3 避免UIPanel在OnDestroy时注销

修改UIPanel的OnDestroy方法，避免在UIPanel被销毁时注销面板：

```csharp
// 在UIPanel.cs中修改OnDestroy方法
protected virtual void OnDestroy()
{
    // 不要在OnDestroy时注销面板，因为UIManager可能还在使用这些面板
    // 只有当UIManager被销毁时，才会自动清理面板
    // 这样可以避免场景切换时面板被意外注销
    // if (UIManager.Instance != null)
    // {
    //     UIManager.Instance.UnregisterPanel(_panelName);
    // }
}
```

### 3.4 优化场景初始化流程

修改SceneInitializer.cs，确保它不会导致UIManager被重复创建：

```csharp
// 在SceneInitializer.cs中修改Awake方法
private void Awake()
{
    Debug.Log("SceneInitializer Awake called");
    
    // 直接访问Instance属性，让单例模式自己处理创建逻辑
    // 避免手动创建导致的冲突
    var gameManager = Core.GameManager.Instance;
    var uiManager = UI.UIManager.Instance;
    var eventManager = Core.EventManager.Instance;
    
    Debug.Log("All managers initialized through singleton pattern");
}
```

### 3.5 确保面板是DontDestroyOnLoad

如果面板需要在场景切换时保持不变，将它们设置为DontDestroyOnLoad：

```csharp
// 在UIPanel.cs中修改Awake方法
protected virtual void Awake()
{
    // 确保UIManager已经初始化
    if (UIManager.Instance != null)
    {
        // 注册面板到UIManager
        UIManager.Instance.RegisterPanel(_panelName, this);
    }
    else
    {
        // 如果UIManager还没有初始化，延迟注册
        StartCoroutine(RegisterPanelAfterUIManagerInitialized());
    }
    
    // 如果面板需要在场景切换时保持不变，设置为DontDestroyOnLoad
    // 注意：这可能会导致面板在场景切换时仍然可见
    // 只对需要跨场景保持的面板使用
    // if (_isDontDestroyOnLoad)
    // {
    //     DontDestroyOnLoad(gameObject);
    // }
}
```

## 4. 根本原因

根据日志和代码分析，问题的根本原因是：

1. **场景中已有UIManager对象**：日志显示UIManager的Start方法被调用，说明UIManager是通过场景对象创建的
2. **单例模式冲突**：当其他代码访问UIManager.Instance时，创建了一个新的UIManager对象
3. **旧UIManager被销毁**：单例模式的Awake方法销毁了场景中的UIManager对象
4. **OnDestroy方法被调用**：导致事件监听器被移除，面板被注销

## 5. 验证步骤

为了验证修复结果，建议按照以下步骤进行测试：

1. **修改单例模式实现**：按照上述建议修改UIManager和GameManager的单例模式
2. **修改Awake方法**：避免重复创建和销毁
3. **修改UIPanel的OnDestroy方法**：避免在UIPanel被销毁时注销面板
4. **优化SceneInitializer**：避免手动创建Manager对象
5. **测试游戏验证场景**：确保面板不会被意外注销

## 6. 预期结果

修复后，游戏验证场景应该能：

1. **正确初始化所有Manager**：GameManager、UIManager、EventManager
2. **正确注册所有面板**：SettingsPanel、GamePanel、MainMenuPanel
3. **正确显示MainMenuPanel**：面板不会被意外注销
4. **保持UI稳定**：UIManager和面板不会被意外销毁
5. **正确处理场景切换**：面板在场景切换时保持稳定

## 7. 结论

游戏验证场景中面板被注销的根本原因是单例模式冲突导致UIManager被意外销毁。通过优化单例模式实现、修改Awake方法、调整UIPanel的OnDestroy方法和优化SceneInitializer，可以解决这个问题，确保游戏验证场景能正确显示主菜单并保持UI稳定。