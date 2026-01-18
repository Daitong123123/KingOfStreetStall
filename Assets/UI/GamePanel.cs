using UnityEngine;
using UnityEngine.UI;
using Core;

namespace UI
{
    /// <summary>
    /// 游戏面板
    /// 显示游戏中的各种信息，如金币、时间、顾客队列等
    /// </summary>
    public class GamePanel : UIPanel
    {
        #region 字段和属性
        [Header("金币显示")]
        [SerializeField] protected Text _goldText;
        private int _currentGold = 0;
        
        [Header("时间显示")]
        [SerializeField] protected Text _timeText;
        private string _currentTime = "00:00";
        
        [Header("顾客队列显示")]
        [SerializeField] protected Text _customerQueueText;
        private int _currentCustomerQueue = 0;
        
        [Header("暂停按钮")]
        [SerializeField] protected Button _pauseButton;
        #endregion

        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "GamePanel";
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            
            // 注册事件监听器
            EventManager.Instance.RegisterEvent<GoldChangedEvent>(OnGoldChanged);
            EventManager.Instance.RegisterEvent<Core.GameTimeChangedEvent>(OnGameTimeChanged);
            EventManager.Instance.RegisterEvent<CustomerQueueChangedEvent>(OnCustomerQueueChanged);
            
            // 初始化UI显示
            UpdateGold(0);
            UpdateTime("00:00");
            UpdateCustomerQueue(0);
            
            // 设置暂停按钮事件
            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(OnPauseButtonClicked);
            }
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 更新金币显示
        /// </summary>
        /// <param name="gold">当前金币数量</param>
        public void UpdateGold(int gold)
        {
            _currentGold = gold;
            if (_goldText != null)
            {
                _goldText.text = $"金币: {_currentGold}";
            }
        }

        /// <summary>
        /// 更新时间显示
        /// </summary>
        /// <param name="time">当前游戏时间</param>
        public void UpdateTime(string time)
        {
            _currentTime = time;
            if (_timeText != null)
            {
                _timeText.text = $"时间: {_currentTime}";
            }
        }

        /// <summary>
        /// 更新顾客队列显示
        /// </summary>
        /// <param name="queueLength">当前顾客队列长度</param>
        public void UpdateCustomerQueue(int queueLength)
        {
            _currentCustomerQueue = queueLength;
            if (_customerQueueText != null)
            {
                _customerQueueText.text = $"顾客队列: {_currentCustomerQueue}";
            }
        }

        /// <summary>
        /// 更新面板UI
        /// </summary>
        /// <param name="data">更新数据</param>
        public override void UpdateUI(object data)
        {
            base.UpdateUI(data);
            
            // 根据数据类型更新不同的UI元素
            if (data is int goldData)
            {
                UpdateGold(goldData);
            }
            else if (data is string timeData)
            {
                UpdateTime(timeData);
            }
            else if (data is CustomerQueueData queueData)
            {
                UpdateCustomerQueue(queueData.QueueLength);
            }
        }
        #endregion

        #region 事件处理方法
        /// <summary>
        /// 处理金币变化事件
        /// </summary>
        /// <param name="goldChangedEvent">金币变化事件</param>
        private void OnGoldChanged(GoldChangedEvent goldChangedEvent)
        {
            UpdateGold(goldChangedEvent.NewGold);
        }

        /// <summary>
        /// 处理游戏时间变化事件
        /// </summary>
        /// <param name="timeChangedEvent">游戏时间变化事件</param>
        private void OnGameTimeChanged(Core.GameTimeChangedEvent timeChangedEvent)
        {
            // 将GameTimeChangedEvent转换为格式化的时间字符串
            string formattedTime = $"{timeChangedEvent.Hour:00}:{timeChangedEvent.Minute:00}";
            UpdateTime(formattedTime);
        }

        /// <summary>
        /// 处理顾客队列变化事件
        /// </summary>
        /// <param name="customerQueueChangedEvent">顾客队列变化事件</param>
        private void OnCustomerQueueChanged(CustomerQueueChangedEvent customerQueueChangedEvent)
        {
            UpdateCustomerQueue(customerQueueChangedEvent.QueueLength);
        }

        /// <summary>
        /// 暂停按钮点击事件
        /// </summary>
        private void OnPauseButtonClicked()
        {
            Debug.Log("GamePanel: OnPauseButtonClicked");
            
            // 切换游戏暂停状态
            GameManager.Instance.SetGameState(GameState.Paused);
        }
        #endregion

        #region 清理方法
        protected override void OnDestroy()
        {
            // 调用父类的OnDestroy方法
            base.OnDestroy();
            
            // 移除事件监听器
            EventManager.Instance.UnregisterEvent<GoldChangedEvent>(OnGoldChanged);
            EventManager.Instance.UnregisterEvent<Core.GameTimeChangedEvent>(OnGameTimeChanged);
            EventManager.Instance.UnregisterEvent<CustomerQueueChangedEvent>(OnCustomerQueueChanged);
        }
        #endregion

        #region 内部类
        /// <summary>
        /// 顾客队列数据
        /// </summary>
        public class CustomerQueueData
        {
            public int QueueLength { get; set; }
            
            public CustomerQueueData(int queueLength)
            {
                QueueLength = queueLength;
            }
        }
        #endregion
    }
}