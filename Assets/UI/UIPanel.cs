using UnityEngine;

namespace UI
{
    /// <summary>
    /// UI面板基类
    /// 为所有UI面板提供统一的接口和功能
    /// </summary>
    public class UIPanel : MonoBehaviour
    {
        #region 字段和属性
        [Header("UI面板设置")]
        [SerializeField] protected string _panelName = "DefaultPanel";
        public string PanelName => _panelName;
        
        [SerializeField] protected bool _isActiveByDefault = false;
        public bool IsActiveByDefault => _isActiveByDefault;
        
        protected bool _isShowing = false;
        public bool IsShowing => _isShowing;
        #endregion

        #region 生命周期方法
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
        }
        
        /// <summary>
        /// 延迟注册面板，直到UIManager初始化完成
        /// </summary>
        private System.Collections.IEnumerator RegisterPanelAfterUIManagerInitialized()
        {
            // 等待UIManager初始化
            while (UIManager.Instance == null)
            {
                yield return null;
            }
            
            // 注册面板到UIManager
            UIManager.Instance.RegisterPanel(_panelName, this);
            Debug.Log($"Delayed registered panel: {_panelName}");
        }

        protected virtual void Start()
        {
            // 初始化_isShowing字段，使其与gameObject.activeSelf一致
            _isShowing = gameObject.activeSelf;
            
            // 根据默认设置显示或隐藏面板
            if (_isActiveByDefault)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 显示面板
        /// </summary>
        public virtual void Show()
        {
            // 检查当前对象是否已被销毁
            if (this == null || gameObject == null)
            {
                Debug.LogWarning($"Cannot show destroyed panel: {_panelName}");
                return;
            }
            
            if (!_isShowing)
            {
                gameObject.SetActive(true);
                _isShowing = true;
                OnPanelShown();
                Debug.Log($"Panel shown: {_panelName}");
            }
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        public virtual void Hide()
        {
            // 检查当前对象是否已被销毁
            if (this == null || gameObject == null)
            {
                Debug.LogWarning($"Cannot hide destroyed panel: {_panelName}");
                return;
            }
            
            if (_isShowing)
            {
                gameObject.SetActive(false);
                _isShowing = false;
                OnPanelHidden();
                Debug.Log($"Panel hidden: {_panelName}");
            }
        }

        /// <summary>
        /// 更新面板UI
        /// </summary>
        /// <param name="data">更新数据</param>
        public virtual void UpdateUI(object data)
        {
            // 检查当前对象是否已被销毁
            if (this == null || gameObject == null)
            {
                Debug.LogWarning($"Cannot update destroyed panel: {_panelName}");
                return;
            }
            
            // 基类实现为空，由子类重写
            Debug.Log($"Updating UI for panel: {_panelName}");
        }
        #endregion

        #region 事件方法
        /// <summary>
        /// 面板显示时调用
        /// </summary>
        protected virtual void OnPanelShown()
        {
            // 基类实现为空，由子类重写
        }

        /// <summary>
        /// 面板隐藏时调用
        /// </summary>
        protected virtual void OnPanelHidden()
        {
            // 基类实现为空，由子类重写
        }
        #endregion

        #region 清理方法
        protected virtual void OnDestroy()
        {
            // 不要在OnDestroy时注销面板，因为UIManager可能还在使用这些面板
            // 只有当UIManager被销毁时，才会自动清理面板
            // 这样可以避免场景切换时面板被意外注销
            // 仅在调试模式下输出日志
            Debug.Log($"UIPanel {_panelName} OnDestroy called, panel will not be unregistered");
        }
        #endregion
    }
}