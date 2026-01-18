using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace UI
{
    /// <summary>
    /// 升级面板
    /// 用于玩家升级摊位和厨具
    /// </summary>
    public class UpgradePanel : UIPanel
    {
        #region 字段和属性
        [Header("升级面板设置")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _stallUpgradeButton;
        [SerializeField] private Button _toolUpgradeButton;
        [SerializeField] private Transform _upgradeItemListParent;
        [SerializeField] private Text _goldText;
        [SerializeField] private Text _upgradeInfoText;
        
        private List<GameObject> _upgradeItems = new List<GameObject>();
        #endregion

        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "UpgradePanel";
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            
            // 设置按钮事件
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(OnCloseButtonClicked);
            }
            
            if (_stallUpgradeButton != null)
            {
                _stallUpgradeButton.onClick.AddListener(OnStallUpgradeButtonClicked);
            }
            
            if (_toolUpgradeButton != null)
            {
                _toolUpgradeButton.onClick.AddListener(OnToolUpgradeButtonClicked);
            }
            
            // 初始化UI显示
            UpdateGold(0);
            UpdateUpgradeInfo("选择要升级的项目");
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 更新金币显示
        /// </summary>
        /// <param name="gold">当前金币数量</param>
        public void UpdateGold(int gold)
        {
            if (_goldText != null)
            {
                _goldText.text = $"金币: {gold}";
            }
        }
        
        /// <summary>
        /// 更新升级信息
        /// </summary>
        /// <param name="info">升级信息文本</param>
        public void UpdateUpgradeInfo(string info)
        {
            if (_upgradeInfoText != null)
            {
                _upgradeInfoText.text = info;
            }
        }
        
        /// <summary>
        /// 显示升级列表
        /// </summary>
        /// <param name="upgradeItems">升级项目数据列表</param>
        public void DisplayUpgradeItems(List<object> upgradeItems)
        {
            // 清空现有列表
            ClearUpgradeList();
            
            // TODO: 根据升级项目数据创建列表项
            Debug.Log($"显示升级列表，共 {upgradeItems.Count} 个升级项目");
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 清空升级列表
        /// </summary>
        private void ClearUpgradeList()
        {
            foreach (GameObject item in _upgradeItems)
            {
                Destroy(item);
            }
            _upgradeItems.Clear();
        }
        
        /// <summary>
        /// 关闭按钮点击事件
        /// </summary>
        private void OnCloseButtonClicked()
        {
            UIManager.Instance.ClosePanel(_panelName);
        }
        
        /// <summary>
        /// 摊位升级按钮点击事件
        /// </summary>
        private void OnStallUpgradeButtonClicked()
        {
            Debug.Log("点击了摊位升级按钮");
            // TODO: 处理摊位升级逻辑
        }
        
        /// <summary>
        /// 厨具升级按钮点击事件
        /// </summary>
        private void OnToolUpgradeButtonClicked()
        {
            Debug.Log("点击了厨具升级按钮");
            // TODO: 处理厨具升级逻辑
        }
        #endregion
    }
}
