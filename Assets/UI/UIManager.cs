using System.Collections.Generic;
using UnityEngine;
using Core;

namespace UI
{
    /// <summary>
    /// UI管理器
    /// 负责管理游戏界面的显示和交互
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        #region 单例模式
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
        #endregion

        #region 字段和属性
        // 存储所有面板
        private Dictionary<string, UIPanel> _panels = new Dictionary<string, UIPanel>();
        // 当前显示的面板
        private HashSet<string> _activePanels = new HashSet<string>();
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 确保单例唯一性
            if (_instance != null && _instance != this)
            {
                Debug.LogWarning($"Duplicate UIManager found, setting this instance as singleton");
                // 如果已有实例，不销毁当前对象，而是将当前对象设置为单例实例
                // 避免OnDestroy被调用，导致面板被注销
                _instance = this;
                DontDestroyOnLoad(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("UIManager Awake called, setting as singleton instance");
        }

        private void Start()
        {
            // 初始化UI管理器
            Initialize();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化UI管理器
        /// </summary>
        public void Initialize()
        {
            Debug.Log("Initializing UIManager...");
            
            // 注册事件监听器
            EventManager.Instance.RegisterEvent<GameStateChangedEvent>(OnGameStateChanged);
            
            // 主动寻找场景中的所有UIPanel
            FindAndRegisterAllPanels();
            
            // 手动显示MainMenuPanel，确保游戏启动时能看到主菜单
            if (_panels.ContainsKey("MainMenuPanel"))
            {
                Debug.Log("Manually showing MainMenuPanel");
                OpenPanel("MainMenuPanel");
            }
        }
        
        /// <summary>
        /// 主动寻找场景中的所有UIPanel并注册
        /// </summary>
        private void FindAndRegisterAllPanels()
        {
            UIPanel[] panels = GameObject.FindObjectsOfType<UIPanel>();
            foreach (UIPanel panel in panels)
            {
                RegisterPanel(panel.PanelName, panel);
                Debug.Log($"Found and registered panel: {panel.PanelName}");
            }
        }
        
        /// <summary>
        /// 寻找并注册指定名称的面板
        /// </summary>
        private void FindAndRegisterPanel(string panelName)
        {
            // 寻找场景中名称匹配的UIPanel
            UIPanel[] panels = GameObject.FindObjectsOfType<UIPanel>();
            foreach (UIPanel panel in panels)
            {
                if (panel.PanelName == panelName)
                {
                    RegisterPanel(panelName, panel);
                    Debug.Log($"Found and registered missing panel: {panelName}");
                    break;
                }
            }
        }
        #endregion

        #region 面板管理方法
        /// <summary>
        /// 注册面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        /// <param name="panel">面板实例</param>
        public void RegisterPanel(string panelName, UIPanel panel)
        {
            if (panel == null)
            {
                Debug.LogWarning($"Cannot register null panel: {panelName}");
                return;
            }
            
            if (!_panels.ContainsKey(panelName))
            {
                _panels.Add(panelName, panel);
            }
            else
            {
                // 如果面板已存在，更新引用
                _panels[panelName] = panel;
            }
        }

        /// <summary>
        /// 注销面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        public void UnregisterPanel(string panelName)
        {
            if (_panels.ContainsKey(panelName))
            {
                _panels.Remove(panelName);
                _activePanels.Remove(panelName);
                Debug.Log($"Unregistered panel: {panelName}");
            }
        }

        /// <summary>
        /// 检查面板是否有效
        /// </summary>
        /// <param name="panel">面板实例</param>
        /// <returns>面板是否有效</returns>
        private bool IsPanelValid(UIPanel panel)
        {
            return panel != null && panel.gameObject != null;
        }

        /// <summary>
        /// 打开面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        public void OpenPanel(string panelName)
        {
            if (_panels.ContainsKey(panelName))
            {
                UIPanel panel = _panels[panelName];
                
                // 检查面板是否有效
                if (IsPanelValid(panel))
                {
                    panel.Show();
                    _activePanels.Add(panelName);
                    Debug.Log($"Opened panel: {panelName}");
                }
                else
                {
                    // 面板无效，从字典中移除
                    Debug.LogWarning($"Panel is invalid, removing from registry: {panelName}");
                    UnregisterPanel(panelName);
                    
                    // 尝试重新寻找并注册该面板
                    FindAndRegisterPanel(panelName);
                    // 再次尝试打开面板
                    OpenPanel(panelName);
                }
            }
            else
            {
                Debug.LogWarning($"Panel not found: {panelName}");
                
                // 尝试寻找并注册该面板
                FindAndRegisterPanel(panelName);
                // 再次尝试打开面板
                if (_panels.ContainsKey(panelName))
                {
                    OpenPanel(panelName);
                }
            }
        }

        /// <summary>
        /// 关闭面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        public void ClosePanel(string panelName)
        {
            if (_panels.ContainsKey(panelName))
            {
                UIPanel panel = _panels[panelName];
                
                // 检查面板是否有效
                if (IsPanelValid(panel))
                {
                    panel.Hide();
                    _activePanels.Remove(panelName);
                    Debug.Log($"Closed panel: {panelName}");
                }
                else
                {
                    // 面板无效，从字典中移除
                    Debug.LogWarning($"Panel is invalid, removing from registry: {panelName}");
                    UnregisterPanel(panelName);
                }
            }
            else
            {
                Debug.LogWarning($"Panel not found: {panelName}");
            }
        }

        /// <summary>
        /// 更新面板
        /// </summary>
        /// <param name="panelName">面板名称</param>
        /// <param name="data">更新数据</param>
        public void UpdatePanel(string panelName, object data)
        {
            if (_panels.ContainsKey(panelName))
            {
                UIPanel panel = _panels[panelName];
                
                // 检查面板是否有效
                if (IsPanelValid(panel))
                {
                    panel.UpdateUI(data);
                    Debug.Log($"Updated panel: {panelName}");
                }
                else
                {
                    // 面板无效，从字典中移除
                    Debug.LogWarning($"Panel is invalid, removing from registry: {panelName}");
                    UnregisterPanel(panelName);
                }
            }
            else
            {
                Debug.LogWarning($"Panel not found: {panelName}");
            }
        }

        /// <summary>
        /// 关闭所有面板
        /// </summary>
        public void CloseAllPanels()
        {
            // 创建一个副本，防止在迭代过程中修改集合
            List<string> panelsToClose = new List<string>(_activePanels);
            
            foreach (string panelName in panelsToClose)
            {
                ClosePanel(panelName);
            }
        }
        #endregion

        #region 事件处理方法
        /// <summary>
        /// 处理游戏状态变化事件
        /// </summary>
        /// <param name="gameStateEvent">游戏状态变化事件</param>
        private void OnGameStateChanged(GameStateChangedEvent gameStateEvent)
        {
            Debug.Log($"UIManager received GameStateChangedEvent: {gameStateEvent.NewState}");
            
            // 根据游戏状态切换UI面板
            switch (gameStateEvent.NewState)
            {
                case GameState.MainMenu:
                    CloseAllPanels();
                    OpenPanel("MainMenuPanel");
                    break;
                case GameState.GamePlaying:
                    CloseAllPanels();
                    OpenPanel("GamePanel");
                    break;
                case GameState.Paused:
                    // 打开暂停面板
                    OpenPanel("PausePanel");
                    break;
                case GameState.Settlement:
                    // 打开结算面板
                    OpenPanel("SettlementPanel");
                    break;
            }
        }
        #endregion

        #region 清理方法
        private void OnDestroy()
        {
            // 移除事件监听器
            EventManager.Instance.UnregisterEvent<GameStateChangedEvent>(OnGameStateChanged);
        }
        #endregion
    }
}