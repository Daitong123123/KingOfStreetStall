using System.Collections.Generic;
using UnityEngine;
using Core;

namespace GameInput
{
    /// <summary>
    /// 输入管理器
    /// 处理玩家的输入操作
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        #region 单例模式
        private static InputManager _instance;
        public static InputManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject inputManagerObj = new GameObject("InputManager");
                    _instance = inputManagerObj.AddComponent<InputManager>();
                    DontDestroyOnLoad(inputManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        [Header("输入设置")]
        [SerializeField] protected bool _enableMouseInput = true;
        public bool EnableMouseInput 
        {
            get => _enableMouseInput;
            set => _enableMouseInput = value;
        }
        
        [SerializeField] protected bool _enableKeyboardInput = true;
        public bool EnableKeyboardInput 
        {
            get => _enableKeyboardInput;
            set => _enableKeyboardInput = value;
        }
        
        [SerializeField] protected bool _enableTouchInput = true;
        public bool EnableTouchInput 
        {
            get => _enableTouchInput;
            set => _enableTouchInput = value;
        }
        
        [Header("输入映射")]
        [SerializeField] protected InputMapper _inputMapper;
        
        #region 运行时属性
        protected Dictionary<string, System.Action> _inputActions = new Dictionary<string, System.Action>();
        protected bool _isInitialized = false;
        public bool IsInitialized => _isInitialized;
        #endregion
        #endregion

        #region 生命周期方法
        protected virtual void Awake()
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

        protected virtual void Start()
        {
            Initialize();
        }

        protected virtual void Update()
        {
            // 只有初始化完成后才处理输入
            if (_isInitialized)
            {
                HandleInput();
            }
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化输入管理器
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }
            
            Debug.Log("Initializing InputManager...");
            
            // 初始化输入映射器
            if (_inputMapper == null)
            {
                _inputMapper = new InputMapper();
            }
            
            // 注册默认输入映射
            RegisterDefaultInputMappings();
            
            _isInitialized = true;
        }
        #endregion

        #region 输入处理方法
        /// <summary>
        /// 处理输入
        /// </summary>
        protected virtual void HandleInput()
        {
            // 处理键盘输入
            if (_enableKeyboardInput)
            {
                HandleKeyboardInput();
            }
            
            // 处理鼠标输入
            if (_enableMouseInput)
            {
                HandleMouseInput();
            }
            
            // 处理触摸输入
            if (_enableTouchInput)
            {
                HandleTouchInput();
            }
        }
        
        /// <summary>
        /// 处理键盘输入
        /// </summary>
        protected virtual void HandleKeyboardInput()
        {
            // 获取所有映射的键盘按键
            foreach (var mapping in _inputMapper.KeyboardMappings)
            {
                if (UnityEngine.Input.GetKeyDown(mapping.Key))
                {
                    TriggerInputAction(mapping.Value);
                }
            }
        }
        
        /// <summary>
        /// 处理鼠标输入
        /// </summary>
        protected virtual void HandleMouseInput()
        {
            // 获取所有映射的鼠标按钮
            foreach (var mapping in _inputMapper.MouseMappings)
            {
                if (UnityEngine.Input.GetMouseButtonDown((int)mapping.Key))
                {
                    TriggerInputAction(mapping.Value);
                }
            }
            
            // 处理鼠标移动
            Vector2 mouseDelta = UnityEngine.Input.GetAxis("Mouse X") * Vector2.right + 
                               UnityEngine.Input.GetAxis("Mouse Y") * Vector2.up;
            if (mouseDelta != Vector2.zero)
            {
                EventManager.Instance.TriggerEvent(new MouseMovedEvent(mouseDelta));
            }
        }
        
        /// <summary>
        /// 处理触摸输入
        /// </summary>
        protected virtual void HandleTouchInput()
        {
            // 处理触摸输入
            if (UnityEngine.Input.touchCount > 0)
            {
                for (int i = 0; i < UnityEngine.Input.touchCount; i++)
                {
                    Touch touch = UnityEngine.Input.GetTouch(i);
                    
                    switch (touch.phase)
                    {
                        case TouchPhase.Began:
                            EventManager.Instance.TriggerEvent(new TouchBeganEvent(touch));
                            break;
                        case TouchPhase.Moved:
                            EventManager.Instance.TriggerEvent(new TouchMovedEvent(touch));
                            break;
                        case TouchPhase.Ended:
                            EventManager.Instance.TriggerEvent(new TouchEndedEvent(touch));
                            break;
                    }
                }
            }
        }
        
        /// <summary>
        /// 触发输入动作
        /// </summary>
        /// <param name="actionName">动作名称</param>
        protected virtual void TriggerInputAction(string actionName)
        {
            // 触发输入动作事件
            EventManager.Instance.TriggerEvent(new InputActionEvent(actionName));
            
            // 执行直接绑定的动作
            if (_inputActions.ContainsKey(actionName))
            {
                _inputActions[actionName]?.Invoke();
            }
        }
        #endregion

        #region 输入映射方法
        /// <summary>
        /// 注册默认输入映射
        /// </summary>
        protected virtual void RegisterDefaultInputMappings()
        {
            // 注册键盘输入映射
            _inputMapper.MapInput(KeyCode.Space, "Jump");
            _inputMapper.MapInput(KeyCode.W, "MoveForward");
            _inputMapper.MapInput(KeyCode.A, "MoveLeft");
            _inputMapper.MapInput(KeyCode.S, "MoveBackward");
            _inputMapper.MapInput(KeyCode.D, "MoveRight");
            _inputMapper.MapInput(KeyCode.Escape, "Pause");
            
            // 注册鼠标输入映射
            _inputMapper.MapInput(MouseButton.Left, "PrimaryAction");
            _inputMapper.MapInput(MouseButton.Right, "SecondaryAction");
        }
        
        /// <summary>
        /// 注册输入动作
        /// </summary>
        /// <param name="actionName">动作名称</param>
        /// <param name="action">动作回调</param>
        public void RegisterInputAction(string actionName, System.Action action)
        {
            if (_inputActions.ContainsKey(actionName))
            {
                _inputActions[actionName] += action;
            }
            else
            {
                _inputActions.Add(actionName, action);
            }
        }
        
        /// <summary>
        /// 注销输入动作
        /// </summary>
        /// <param name="actionName">动作名称</param>
        /// <param name="action">动作回调</param>
        public void UnregisterInputAction(string actionName, System.Action action)
        {
            if (_inputActions.ContainsKey(actionName))
            {
                _inputActions[actionName] -= action;
                if (_inputActions[actionName] == null)
                {
                    _inputActions.Remove(actionName);
                }
            }
        }
        #endregion
    }
    
    #region 输入事件定义
    /// <summary>
    /// 输入动作事件
    /// </summary>
    public class InputActionEvent : IEvent
    {
        public string ActionName { get; private set; }
        
        public InputActionEvent(string actionName)
        {
            ActionName = actionName;
        }
    }
    
    /// <summary>
    /// 鼠标移动事件
    /// </summary>
    public class MouseMovedEvent : IEvent
    {
        public Vector2 MouseDelta { get; private set; }
        
        public MouseMovedEvent(Vector2 mouseDelta)
        {
            MouseDelta = mouseDelta;
        }
    }
    
    /// <summary>
    /// 触摸开始事件
    /// </summary>
    public class TouchBeganEvent : IEvent
    {
        public Touch Touch { get; private set; }
        
        public TouchBeganEvent(Touch touch)
        {
            Touch = touch;
        }
    }
    
    /// <summary>
    /// 触摸移动事件
    /// </summary>
    public class TouchMovedEvent : IEvent
    {
        public Touch Touch { get; private set; }
        
        public TouchMovedEvent(Touch touch)
        {
            Touch = touch;
        }
    }
    
    /// <summary>
    /// 触摸结束事件
    /// </summary>
    public class TouchEndedEvent : IEvent
    {
        public Touch Touch { get; private set; }
        
        public TouchEndedEvent(Touch touch)
        {
            Touch = touch;
        }
    }
    #endregion
    
    #region 枚举类型
    /// <summary>
    /// 鼠标按钮
    /// </summary>
    public enum MouseButton
    {
        Left = 0,
        Right = 1,
        Middle = 2
    }
    #endregion
}