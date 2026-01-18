using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// 结算面板
    /// 用于显示每日营业结束后的收入、支出、利润等信息
    /// </summary>
    public class SettlementPanel : UIPanel
    {
        #region 字段和属性
        [Header("结算面板设置")]
        [SerializeField] private Button _nextDayButton;
        [SerializeField] private Text _incomeText;
        [SerializeField] private Text _expenseText;
        [SerializeField] private Text _profitText;
        [SerializeField] private Text _reputationText;
        [SerializeField] private Text _dayText;
        
        private float _totalIncome = 0f;
        private float _totalExpense = 0f;
        private float _totalProfit = 0f;
        private int _reputation = 0;
        private int _currentDay = 1;
        #endregion

        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "SettlementPanel";
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            
            // 设置按钮事件
            if (_nextDayButton != null)
            {
                _nextDayButton.onClick.AddListener(OnNextDayButtonClicked);
            }
            
            // 初始化UI显示
            UpdateSettlementInfo(0, 0, 0, 0, 1);
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 更新结算信息
        /// </summary>
        /// <param name="income">总收入</param>
        /// <param name="expense">总支出</param>
        /// <param name="profit">总利润</param>
        /// <param name="reputation">声誉值</param>
        /// <param name="day">当前天数</param>
        public void UpdateSettlementInfo(float income, float expense, float profit, int reputation, int day)
        {
            _totalIncome = income;
            _totalExpense = expense;
            _totalProfit = profit;
            _reputation = reputation;
            _currentDay = day;
            
            // 更新UI显示
            if (_incomeText != null) _incomeText.text = $"收入: {income:F2}";
            if (_expenseText != null) _expenseText.text = $"支出: {expense:F2}";
            if (_profitText != null) _profitText.text = $"利润: {profit:F2}";
            if (_reputationText != null) _reputationText.text = $"声誉: {reputation}";
            if (_dayText != null) _dayText.text = $"第 {day} 天";
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 下一天按钮点击事件
        /// </summary>
        private void OnNextDayButtonClicked()
        {
            Debug.Log("点击了下一天按钮");
            // TODO: 处理进入下一天的逻辑
        }
        #endregion
    }
}
