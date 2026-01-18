using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// 设置面板
    /// 用于游戏设置，如音效、音乐音量调节等
    /// </summary>
    public class SettingsPanel : UIPanel
    {
        #region 字段和属性
        [Header("设置面板设置")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _soundEffectVolumeSlider;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private Toggle _soundEffectToggle;
        
        private float _musicVolume = 1.0f;
        private float _soundEffectVolume = 1.0f;
        private bool _isMusicEnabled = true;
        private bool _isSoundEffectEnabled = true;
        #endregion

        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "SettingsPanel";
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
            
            // 设置滑块事件
            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }
            
            if (_soundEffectVolumeSlider != null)
            {
                _soundEffectVolumeSlider.onValueChanged.AddListener(OnSoundEffectVolumeChanged);
            }
            
            // 设置开关事件
            if (_musicToggle != null)
            {
                _musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
            }
            
            if (_soundEffectToggle != null)
            {
                _soundEffectToggle.onValueChanged.AddListener(OnSoundEffectToggleChanged);
            }
            
            // 初始化UI显示
            InitializeSettings();
        }
        #endregion

        #region 公共方法
        /// <summary>
        /// 初始化设置
        /// </summary>
        public void InitializeSettings()
        {
            // 设置UI控件值
            if (_musicVolumeSlider != null)
            {
                _musicVolumeSlider.value = _musicVolume;
            }
            
            if (_soundEffectVolumeSlider != null)
            {
                _soundEffectVolumeSlider.value = _soundEffectVolume;
            }
            
            if (_musicToggle != null)
            {
                _musicToggle.isOn = _isMusicEnabled;
            }
            
            if (_soundEffectToggle != null)
            {
                _soundEffectToggle.isOn = _isSoundEffectEnabled;
            }
        }
        
        /// <summary>
        /// 获取当前设置
        /// </summary>
        public void GetCurrentSettings(out float musicVolume, out float soundEffectVolume, out bool isMusicEnabled, out bool isSoundEffectEnabled)
        {
            musicVolume = _musicVolume;
            soundEffectVolume = _soundEffectVolume;
            isMusicEnabled = _isMusicEnabled;
            isSoundEffectEnabled = _isSoundEffectEnabled;
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 关闭按钮点击事件
        /// </summary>
        private void OnCloseButtonClicked()
        {
            UIManager.Instance.ClosePanel(_panelName);
        }
        
        /// <summary>
        /// 音乐音量滑块变化事件
        /// </summary>
        /// <param name="value">新的音量值</param>
        private void OnMusicVolumeChanged(float value)
        {
            _musicVolume = value;
            Debug.Log($"音乐音量设置为: {_musicVolume}");
            // TODO: 应用音乐音量设置
        }
        
        /// <summary>
        /// 音效音量滑块变化事件
        /// </summary>
        /// <param name="value">新的音量值</param>
        private void OnSoundEffectVolumeChanged(float value)
        {
            _soundEffectVolume = value;
            Debug.Log($"音效音量设置为: {_soundEffectVolume}");
            // TODO: 应用音效音量设置
        }
        
        /// <summary>
        /// 音乐开关变化事件
        /// </summary>
        /// <param name="isOn">开关状态</param>
        private void OnMusicToggleChanged(bool isOn)
        {
            _isMusicEnabled = isOn;
            Debug.Log($"音乐开关设置为: {_isMusicEnabled}");
            // TODO: 应用音乐开关设置
        }
        
        /// <summary>
        /// 音效开关变化事件
        /// </summary>
        /// <param name="isOn">开关状态</param>
        private void OnSoundEffectToggleChanged(bool isOn)
        {
            _isSoundEffectEnabled = isOn;
            Debug.Log($"音效开关设置为: {_isSoundEffectEnabled}");
            // TODO: 应用音效开关设置
        }
        #endregion
    }
}
