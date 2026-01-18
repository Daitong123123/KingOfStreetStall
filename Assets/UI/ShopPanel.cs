using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace UI
{
    /// <summary>
    /// 商店面板
    /// 用于玩家购买食材和厨具
    /// </summary>
    public class ShopPanel : UIPanel
    {
        #region 字段和属性
        [Header("商店面板设置")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Transform _ingredientListParent;
        [SerializeField] private Transform _toolListParent;
        [SerializeField] private Text _goldText;
        
        private List<GameObject> _ingredientItems = new List<GameObject>();
        private List<GameObject> _toolItems = new List<GameObject>();
        #endregion

        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "ShopPanel";
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            
            // 设置关闭按钮事件
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(OnCloseButtonClicked);
            }
            
            // 初始化UI显示
            UpdateGold(0);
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
        /// 显示食材列表
        /// </summary>
        /// <param name="ingredients">食材数据列表</param>
        public void DisplayIngredients(List<object> ingredients)
        {
            // 清空现有列表
            ClearIngredientList();
            
            // TODO: 根据食材数据创建列表项
            Debug.Log($"显示食材列表，共 {ingredients.Count} 种食材");
        }
        
        /// <summary>
        /// 显示厨具列表
        /// </summary>
        /// <param name="tools">厨具数据列表</param>
        public void DisplayTools(List<object> tools)
        {
            // 清空现有列表
            ClearToolList();
            
            // TODO: 根据厨具数据创建列表项
            Debug.Log($"显示厨具列表，共 {tools.Count} 种厨具");
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 清空食材列表
        /// </summary>
        private void ClearIngredientList()
        {
            foreach (GameObject item in _ingredientItems)
            {
                Destroy(item);
            }
            _ingredientItems.Clear();
        }
        
        /// <summary>
        /// 清空厨具列表
        /// </summary>
        private void ClearToolList()
        {
            foreach (GameObject item in _toolItems)
            {
                Destroy(item);
            }
            _toolItems.Clear();
        }
        
        /// <summary>
        /// 关闭按钮点击事件
        /// </summary>
        private void OnCloseButtonClicked()
        {
            UIManager.Instance.ClosePanel(_panelName);
        }
        #endregion
    }
}
