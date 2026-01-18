using Systems.DragControlSystem;
using UnityEngine;

namespace Core
{


    /// <summary>
    /// 游戏管理器
    /// 负责游戏初始化、状态管理、流程控制和数据持久化
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        #region 单例模式
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject gameManagerObj = new GameObject("GameManager");
                    _instance = gameManagerObj.AddComponent<GameManager>();
                    DontDestroyOnLoad(gameManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 事件定义
        public delegate void GameStateChangedEventHandler(GameState newState);
        public event GameStateChangedEventHandler OnGameStateChanged;
        #endregion

        #region 字段和属性
        private GameState _currentState = GameState.MainMenu;
        public GameState CurrentState => _currentState;

        private bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 确保单例唯一性
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // 延迟初始化，确保所有Manager都已创建
            Initialize();
        }

        private void Update()
        {
            // 根据当前游戏状态执行不同的逻辑
            switch (_currentState)
            {
                case GameState.GamePlaying:
                    // 游戏进行中逻辑
                    break;
                case GameState.Paused:
                    // 暂停状态逻辑
                    break;
                case GameState.Settlement:
                    // 结算状态逻辑
                    break;
            }
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化游戏管理器
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                Debug.LogWarning("GameManager is already initialized.");
                return;
            }

            Debug.Log("Initializing GameManager...");

            // 初始化其他核心系统
            InitializeCoreSystems();

            // 延迟一帧设置初始游戏状态，确保所有UIPanel都已注册
            StartCoroutine(SetInitialGameStateAfterFrame());

            _isInitialized = true;
            Debug.Log("GameManager initialized successfully.");
        }
        
        /// <summary>
        /// 延迟一帧设置初始游戏状态，确保所有UIPanel都已注册
        /// </summary>
        private System.Collections.IEnumerator SetInitialGameStateAfterFrame()
        {
            yield return null; // 等待一帧
            SetGameState(GameState.MainMenu);
        }

        /// <summary>
        /// 初始化核心系统
        /// </summary>
        private void InitializeCoreSystems()
        {
            // 初始化事件系统
            if (EventManager.Instance == null)
            {
                GameObject eventManagerObj = new GameObject("EventManager");
                eventManagerObj.AddComponent<EventManager>();
            }

            // 初始化资源管理器
            if (ResourceManager.Instance == null)
            {
                GameObject resourceManagerObj = new GameObject("ResourceManager");
                resourceManagerObj.AddComponent<ResourceManager>();
            }

            // 初始化时间系统
            if (TimeManager.Instance == null)
            {
                GameObject timeManagerObj = new GameObject("TimeManager");
                timeManagerObj.AddComponent<TimeManager>();
            }
        }
        #endregion

        #region 游戏状态管理
        /// <summary>
        /// 设置游戏状态
        /// </summary>
        /// <param name="newState">新的游戏状态</param>
        public void SetGameState(GameState newState)
        {
            if (_currentState == newState)
                return;

            // 保存旧状态
            GameState oldState = _currentState;
            
            Debug.Log($"Game state changed from {oldState} to {newState}");

            // 退出当前状态
            ExitState(oldState);

            // 更新状态
            _currentState = newState;

            // 进入新状态
            EnterState(_currentState);

            // 触发状态变化事件
            OnGameStateChanged?.Invoke(newState);
            
            // 通过EventManager触发事件，供其他系统使用
            EventManager.Instance.TriggerEvent(new GameStateChangedEvent { OldState = oldState, NewState = newState });
        }

        /// <summary>
        /// 进入状态时执行的逻辑
        /// </summary>
        /// <param name="state">要进入的状态</param>
        private void EnterState(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    // 主菜单逻辑
                    break;
                case GameState.GamePlaying:
                    // 游戏开始逻辑
                    StartDailyFlow();
                    break;
                case GameState.Paused:
                    // 暂停游戏逻辑
                    Time.timeScale = 0f;
                    break;
                case GameState.Settlement:
                    // 结算逻辑
                    break;
                case GameState.Loading:
                    // 加载逻辑
                    break;
            }
        }

        /// <summary>
        /// 退出状态时执行的逻辑
        /// </summary>
        /// <param name="state">要退出的状态</param>
        private void ExitState(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    // 退出主菜单逻辑
                    break;
                case GameState.GamePlaying:
                    // 退出游戏逻辑
                    break;
                case GameState.Paused:
                    // 恢复游戏逻辑
                    Time.timeScale = 1f;
                    break;
                case GameState.Settlement:
                    // 退出结算逻辑
                    break;
                case GameState.Loading:
                    // 退出加载逻辑
                    break;
            }
        }
        #endregion

        #region 游戏流程控制
        /// <summary>
        /// 开始每日流程
        /// </summary>
        public void StartDailyFlow()
        {
            Debug.Log("Starting daily flow...");
            
            // 1. 初始化每日数据
            InitializeDailyData();
            
            // 2. 支付每日维护成本
            PayDailyCosts();
            
            // 3. 开始营业
            StartBusiness();
            
            Debug.Log("Daily flow started successfully.");
        }

        /// <summary>
        /// 结束每日流程
        /// </summary>
        public void EndDailyFlow()
        {
            Debug.Log("Ending daily flow...");
            
            // 1. 结束营业
            EndBusiness();
            
            // 2. 结算每日收入和支出
            SettleDailyAccounts();
            
            // 3. 结算存款利息
            SettleInterest();
            
            // 4. 保存游戏数据
            SaveGame();
            
            Debug.Log("Daily flow ended successfully.");
        }
        
        /// <summary>
        /// 初始化每日数据
        /// </summary>
        private void InitializeDailyData()
        {
            // 重置业务管理器的每日数据
            Systems.BusinessSystem.BusinessManager.Instance.ResetDailyAccount();
            
            // 重置经济系统的每日数据
            Systems.BusinessSystem.EconomySystem.Instance.StartNewDay();
        }
        
        /// <summary>
        /// 支付每日维护成本
        /// </summary>
        private void PayDailyCosts()
        {
            // 支付摊位维护成本
            Systems.BusinessSystem.EconomySystem.Instance.PayDailyMaintenance();
            
            // 可以添加其他每日成本
        }
        
        /// <summary>
        /// 开始营业
        /// </summary>
        private void StartBusiness()
        {
            // 通知业务管理器开始营业
            Systems.BusinessSystem.BusinessManager.Instance.StartBusiness();
            
            // 设置时间流速为正常速度
            TimeManager.Instance.SetTimeScale(1.0f);
        }
        
        /// <summary>
        /// 结束营业
        /// </summary>
        private void EndBusiness()
        {
            // 通知业务管理器结束营业
            Systems.BusinessSystem.BusinessManager.Instance.EndBusiness();
            
            // 设置时间流速为慢速
            TimeManager.Instance.SetTimeScale(0.5f);
        }
        
        /// <summary>
        /// 结算每日收入和支出
        /// </summary>
        private void SettleDailyAccounts()
        {
            // 获取今日收入和支出
            float todayIncome = Systems.BusinessSystem.BusinessManager.Instance.TodayIncome;
            float todayExpense = Systems.BusinessSystem.BusinessManager.Instance.TodayExpense;
            
            // 计算利润
            float profit = todayIncome - todayExpense;
            
            // 更新经济系统
            if (todayIncome > 0)
            {
                Systems.BusinessSystem.EconomySystem.Instance.AddIncome(todayIncome, "今日营业收入");
            }
            
            // 记录每日利润
            Debug.Log(string.Format("今日结算: 收入 {0:C2}, 支出 {1:C2}, 利润 {2:C2}", todayIncome, todayExpense, profit));
        }
        
        /// <summary>
        /// 结算存款利息
        /// </summary>
        private void SettleInterest()
        {
            // 结算存款利息
            Systems.BusinessSystem.EconomySystem.Instance.SettleInterest();
        }
        #endregion

        #region 数据持久化
        /// <summary>
        /// 保存游戏数据
        /// </summary>
        public void SaveGame()
        {
            Debug.Log("Saving game...");
            // 调用SaveManager保存玩家数据
            Data.SaveManager.Instance.SavePlayerData();
        }

        /// <summary>
        /// 加载游戏数据
        /// </summary>
        public void LoadGame()
        {
            Debug.Log("Loading game...");
            // 调用SaveManager加载玩家数据
            Data.SaveManager.Instance.LoadPlayerData();
        }
        #endregion
    }
}