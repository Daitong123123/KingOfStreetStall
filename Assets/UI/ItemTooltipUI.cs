using UnityEngine;
using UnityEngine.UI;
using Core;

namespace UI
{
    /// <summary>
    /// 物品悬浮信息
    /// 用于显示物品的详细信息
    /// </summary>
    public class ItemTooltipUI : MonoBehaviour
    {
        #region 字段和属性
        [Header("物品悬浮信息设置")]
        [SerializeField] private Text _itemNameText;
        [SerializeField] private Text _itemDescriptionText;
        [SerializeField] private Text _itemPropertiesText;
        [SerializeField] private Vector3 _offset = new Vector3(10, 10, 0);
        [SerializeField] private float _fadeInSpeed = 0.3f;
        [SerializeField] private float _fadeOutSpeed = 0.2f;
        
        private CanvasGroup _canvasGroup;
        private bool _isFadingIn = false;
        private bool _isFadingOut = false;
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 获取CanvasGroup组件
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            // 初始隐藏UI
            _canvasGroup.alpha = 0;
            gameObject.SetActive(false);
        }
        
        private void Update()
        {
            // 处理淡入淡出效果
            if (_isFadingIn)
            {
                FadeIn();
            }
            else if (_isFadingOut)
            {
                FadeOut();
            }
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 显示物品悬浮信息
        /// </summary>
        /// <param name="position">显示位置</param>
        /// <param name="itemData">物品数据</param>
        public void ShowItemTooltip(Vector3 position, ItemData itemData)
        {
            if (itemData == null)
            {
                Debug.LogWarning("无法显示空物品数据的悬浮信息");
                return;
            }
            
            // 设置UI位置
            transform.position = position + _offset;
            
            // 更新UI内容
            UpdateTooltipContent(itemData);
            
            // 开始淡入
            StartFadeIn();
        }
        
        /// <summary>
        /// 隐藏物品悬浮信息
        /// </summary>
        public void HideItemTooltip()
        {
            // 开始淡出
            StartFadeOut();
        }
        
        /// <summary>
        /// 更新悬浮信息位置
        /// </summary>
        /// <param name="position">新的显示位置</param>
        public void UpdateTooltipPosition(Vector3 position)
        {
            transform.position = position + _offset;
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 更新悬浮信息内容
        /// </summary>
        /// <param name="itemData">物品数据</param>
        private void UpdateTooltipContent(ItemData itemData)
        {
            // 更新物品名称
            if (_itemNameText != null)
            {
                _itemNameText.text = itemData.Name;
            }
            
            // 更新物品描述
            if (_itemDescriptionText != null)
            {
                _itemDescriptionText.text = itemData.Description;
            }
            
            // 更新物品属性
            if (_itemPropertiesText != null)
            {
                string propertiesText = string.Empty;
                
                // 拼接物品属性
                if (itemData.Properties != null && itemData.Properties.Count > 0)
                {
                    foreach (var property in itemData.Properties)
                    {
                        propertiesText += $"{property.Key}: {property.Value}\n";
                    }
                }
                
                _itemPropertiesText.text = propertiesText;
            }
        }
        
        /// <summary>
        /// 开始淡入效果
        /// </summary>
        private void StartFadeIn()
        {
            // 显示游戏对象
            gameObject.SetActive(true);
            
            // 设置淡入状态
            _isFadingIn = true;
            _isFadingOut = false;
        }
        
        /// <summary>
        /// 执行淡入效果
        /// </summary>
        private void FadeIn()
        {
            _canvasGroup.alpha += Time.deltaTime / _fadeInSpeed;
            
            if (_canvasGroup.alpha >= 1.0f)
            {
                _canvasGroup.alpha = 1.0f;
                _isFadingIn = false;
            }
        }
        
        /// <summary>
        /// 开始淡出效果
        /// </summary>
        private void StartFadeOut()
        {
            // 设置淡出状态
            _isFadingOut = true;
            _isFadingIn = false;
        }
        
        /// <summary>
        /// 执行淡出效果
        /// </summary>
        private void FadeOut()
        {
            _canvasGroup.alpha -= Time.deltaTime / _fadeOutSpeed;
            
            if (_canvasGroup.alpha <= 0.0f)
            {
                _canvasGroup.alpha = 0.0f;
                _isFadingOut = false;
                
                // 隐藏游戏对象
                gameObject.SetActive(false);
            }
        }
        #endregion
    }
    
    /// <summary>
    /// 物品数据类
    /// 用于存储物品的基本信息
    /// </summary>
    [System.Serializable]
    public class ItemData
    {
        #region 字段和属性
        [SerializeField] private string _name = "Item";
        [SerializeField] private string _description = "This is an item";
        [SerializeField] private System.Collections.Generic.Dictionary<string, string> _properties = new System.Collections.Generic.Dictionary<string, string>();
        
        public string Name { get { return _name; } set { _name = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public System.Collections.Generic.Dictionary<string, string> Properties { get { return _properties; } set { _properties = value; } }
        #endregion
        
        #region 构造方法
        public ItemData() {}
        
        public ItemData(string name, string description)
        {
            _name = name;
            _description = description;
        }
        
        public ItemData(string name, string description, System.Collections.Generic.Dictionary<string, string> properties)
        {
            _name = name;
            _description = description;
            _properties = properties;
        }
        #endregion
    }
}
