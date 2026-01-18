using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Core;

namespace UI
{
    /// <summary>
    /// 操作选择UI
    /// 用于玩家选择烹饪操作方式
    /// </summary>
    public class ActionSelectionUI : MonoBehaviour
    {
        #region 字段和属性
        [Header("操作选择UI设置")]
        [SerializeField] private Transform _actionButtonParent;
        [SerializeField] private GameObject _actionButtonPrefab;
        [SerializeField] private Vector3 _offset = new Vector3(0, 50, 0);
        
        private List<GameObject> _actionButtons = new List<GameObject>();
        private System.Action<string> _onActionSelected;
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 初始隐藏UI
            gameObject.SetActive(false);
        }
        
        private void OnDestroy()
        {
            // 清理资源
            ClearActionButtons();
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 显示操作选择UI
        /// </summary>
        /// <param name="position">UI显示位置</param>
        /// <param name="availableActions">可用的操作列表</param>
        /// <param name="onActionSelected">操作选择回调</param>
        public void ShowActionSelection(Vector3 position, List<string> availableActions, System.Action<string> onActionSelected)
        {
            // 设置UI位置
            transform.position = position + _offset;
            
            // 保存回调
            _onActionSelected = onActionSelected;
            
            // 创建操作按钮
            CreateActionButtons(availableActions);
            
            // 显示UI
            gameObject.SetActive(true);
        }
        
        /// <summary>
        /// 隐藏操作选择UI
        /// </summary>
        public void HideActionSelection()
        {
            // 清理操作按钮
            ClearActionButtons();
            
            // 隐藏UI
            gameObject.SetActive(false);
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 创建操作按钮
        /// </summary>
        /// <param name="actions">操作列表</param>
        private void CreateActionButtons(List<string> actions)
        {
            // 清空现有按钮
            ClearActionButtons();
            
            if (actions == null || actions.Count == 0 || _actionButtonPrefab == null || _actionButtonParent == null)
            {
                Debug.LogWarning("无法创建操作按钮，参数不完整");
                return;
            }
            
            // 创建新按钮
            foreach (string action in actions)
            {
                GameObject buttonObj = Instantiate(_actionButtonPrefab, _actionButtonParent);
                Button button = buttonObj.GetComponent<Button>();
                Text buttonText = buttonObj.GetComponentInChildren<Text>();
                
                if (button != null && buttonText != null)
                {
                    // 设置按钮文本
                    buttonText.text = GetActionDisplayName(action);
                    
                    // 设置按钮事件
                    string actionCopy = action;
                    button.onClick.AddListener(() => OnActionButtonClicked(actionCopy));
                    
                    // 添加到列表
                    _actionButtons.Add(buttonObj);
                }
            }
        }
        
        /// <summary>
        /// 清空操作按钮
        /// </summary>
        private void ClearActionButtons()
        {
            foreach (GameObject buttonObj in _actionButtons)
            {
                if (buttonObj != null)
                {
                    Destroy(buttonObj);
                }
            }
            _actionButtons.Clear();
        }
        
        /// <summary>
        /// 获取操作显示名称
        /// </summary>
        /// <param name="action">操作类型</param>
        /// <returns>操作显示名称</returns>
        private string GetActionDisplayName(string action)
        {
            // 根据操作类型返回显示名称
            switch (action.ToLower())
            {
                case "cut":
                    return "切割";
                case "fry":
                    return "油炸";
                case "stirfry":
                    return "翻炒";
                case "boil":
                    return "煮制";
                case "mix":
                    return "搅拌";
                case "grill":
                    return "烤制";
                default:
                    return action;
            }
        }
        
        /// <summary>
        /// 操作按钮点击事件
        /// </summary>
        /// <param name="action">选择的操作</param>
        private void OnActionButtonClicked(string action)
        {
            Debug.Log($"选择了操作: {action}");
            
            // 调用回调
            if (_onActionSelected != null)
            {
                _onActionSelected(action);
            }
            
            // 隐藏UI
            HideActionSelection();
        }
        #endregion
    }
}
