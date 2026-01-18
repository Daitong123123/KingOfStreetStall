using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Core;

namespace Systems.DragControlSystem
{
    /// <summary>
    /// 拖拽控制系统管理器
    /// 负责处理所有拖拽相关的逻辑和交互
    /// </summary>
    public class DragController : MonoBehaviour
    {
        #region 单例模式
        private static DragController _instance;
        public static DragController Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerObj = new GameObject("DragController");
                    _instance = managerObj.AddComponent<DragController>();
                    DontDestroyOnLoad(managerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 当前正在拖拽的对象
        /// </summary>
        private IDraggable _currentDraggable;
        
        /// <summary>
        /// 当前鼠标悬停的拖拽目标
        /// </summary>
        private IDragTarget _currentDragTarget;
        
        /// <summary>
        /// 鼠标点击的起始位置
        /// </summary>
        private Vector3 _startMousePosition;
        
        /// <summary>
        /// 拖拽对象的起始位置
        /// </summary>
        private Vector3 _startDragPosition;
        
        /// <summary>
        /// 拖拽的阈值（像素）
        /// </summary>
        public float DragThreshold = 10f;
        
        /// <summary>
        /// 是否正在拖拽
        /// </summary>
        public bool IsDragging { get { return _currentDraggable != null; } }
        
        /// <summary>
        /// 当前正在拖拽的对象
        /// </summary>
        public IDraggable CurrentDraggable { get { return _currentDraggable; } }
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
            
            Debug.Log("DragController initialized");
        }
        
        private void Update()
        {
            HandleMouseInput();
            HandleTouchInput();
        }
        #endregion

        #region 输入处理
        /// <summary>
        /// 处理鼠标输入
        /// </summary>
        private void HandleMouseInput()
        {
            // 鼠标按下
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                HandleBeginDrag(UnityEngine.Input.mousePosition);
            }
            
            // 鼠标拖拽
            if (UnityEngine.Input.GetMouseButton(0) && _currentDraggable != null)
            {
                HandleDrag(UnityEngine.Input.mousePosition);
            }
            
            // 鼠标释放
            if (UnityEngine.Input.GetMouseButtonUp(0) && _currentDraggable != null)
            {
                HandleEndDrag(UnityEngine.Input.mousePosition);
            }
        }
        
        /// <summary>
        /// 处理触摸输入
        /// </summary>
        private void HandleTouchInput()
        {
            if (UnityEngine.Input.touchCount == 1)
            {
                Touch touch = UnityEngine.Input.GetTouch(0);
                
                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        HandleBeginDrag(touch.position);
                        break;
                    case TouchPhase.Moved:
                        if (_currentDraggable != null)
                        {
                            HandleDrag(touch.position);
                        }
                        break;
                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        if (_currentDraggable != null)
                        {
                            HandleEndDrag(touch.position);
                        }
                        break;
                }
            }
        }
        #endregion

        #region 拖拽处理
        /// <summary>
        /// 处理开始拖拽
        /// </summary>
        /// <param name="position">输入位置</param>
        private void HandleBeginDrag(Vector2 position)
        {
            // 检查是否点击了UI元素
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            
            // 射线检测获取点击的对象
            Ray ray = Camera.main.ScreenPointToRay(position);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
            
            if (hit.collider != null)
            {
                IDraggable draggable = hit.collider.GetComponent<IDraggable>();
                if (draggable != null && draggable.CanDrag)
                {
                    _currentDraggable = draggable;
                    _startMousePosition = position;
                    _startDragPosition = draggable.Transform.position;
                    
                    // 触发拖拽开始事件
                    _currentDraggable.OnBeginDrag(_startMousePosition);
                    EventManager.Instance.TriggerEvent(new DragStartedEvent
                    {
                        Draggable = draggable,
                        StartPosition = _startDragPosition,
                        StartInputPosition = _startMousePosition
                    });
                    
                    Debug.Log($"Started dragging: {draggable.Transform.name}");
                }
            }
        }
        
        /// <summary>
        /// 处理拖拽中
        /// </summary>
        /// <param name="position">输入位置</param>
        private void HandleDrag(Vector2 position)
        {
            if (_currentDraggable == null)
                return;
            
            // 计算拖拽偏移
            Vector3 dragOffset = (Vector3)position - _startMousePosition;
            
            // 应用拖拽位置
            Vector3 newPosition = _startDragPosition + dragOffset;
            _currentDraggable.OnDrag(position, newPosition, dragOffset);
            
            // 更新悬停的拖拽目标
            UpdateHoveringTarget(position);
            
            // 触发拖拽中事件
            EventManager.Instance.TriggerEvent(new DragUpdatedEvent
            {
                Draggable = _currentDraggable,
                CurrentPosition = _currentDraggable.Transform.position,
                CurrentInputPosition = position,
                DragOffset = dragOffset
            });
        }
        
        /// <summary>
        /// 处理结束拖拽
        /// </summary>
        /// <param name="position">输入位置</param>
        private void HandleEndDrag(Vector2 position)
        {
            if (_currentDraggable == null)
                return;
            
            // 获取拖拽结束位置
            Vector3 endPosition = _currentDraggable.Transform.position;
            
            // 检查是否拖拽了足够的距离
            float dragDistance = Vector3.Distance(_startMousePosition, position);
            bool dragCompleted = dragDistance >= DragThreshold;
            
            // 触发拖拽结束事件
            _currentDraggable.OnEndDrag(position, endPosition, dragCompleted);
            
            // 处理放置
            HandleDrop(_currentDraggable, position);
            
            // 触发全局拖拽结束事件
            EventManager.Instance.TriggerEvent(new DragEndedEvent
            {
                Draggable = _currentDraggable,
                StartPosition = _startDragPosition,
                EndPosition = endPosition,
                EndInputPosition = position,
                DragDistance = dragDistance,
                WasSuccessful = dragCompleted
            });
            
            Debug.Log($"Ended dragging: {_currentDraggable.Transform.name}, Distance: {dragDistance}, Successful: {dragCompleted}");
            
            // 重置状态
            _currentDraggable = null;
            _currentDragTarget = null;
        }
        
        /// <summary>
        /// 更新悬停的拖拽目标
        /// </summary>
        /// <param name="position">输入位置</param>
        private void UpdateHoveringTarget(Vector2 position)
        {
            // 射线检测获取当前悬停的对象
            Ray ray = Camera.main.ScreenPointToRay(position);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
            
            IDragTarget newTarget = null;
            if (hit.collider != null)
            {
                newTarget = hit.collider.GetComponent<IDragTarget>();
            }
            
            // 如果目标变化，触发相应事件
            if (newTarget != _currentDragTarget)
            {
                // 离开旧目标
                if (_currentDragTarget != null)
                {
                    _currentDragTarget.OnDragExit(_currentDraggable);
                    EventManager.Instance.TriggerEvent(new DragExitTargetEvent
                    {
                        Draggable = _currentDraggable,
                        Target = _currentDragTarget
                    });
                }
                
                // 进入新目标
                if (newTarget != null)
                {
                    newTarget.OnDragEnter(_currentDraggable);
                    EventManager.Instance.TriggerEvent(new DragEnterTargetEvent
                    {
                        Draggable = _currentDraggable,
                        Target = newTarget
                    });
                }
                
                _currentDragTarget = newTarget;
            }
        }
        
        /// <summary>
        /// 处理放置
        /// </summary>
        /// <param name="draggable">拖拽对象</param>
        /// <param name="position">放置位置</param>
        private void HandleDrop(IDraggable draggable, Vector2 position)
        {
            // 检查是否有有效的放置目标
            if (_currentDragTarget != null)
            {
                bool canDrop = _currentDragTarget.CanDrop(draggable);
                if (canDrop)
                {
                    bool dropSuccess = _currentDragTarget.OnDrop(draggable);
                    if (dropSuccess)
                    {
                        EventManager.Instance.TriggerEvent(new DragDroppedEvent
                        {
                            Draggable = draggable,
                            Target = _currentDragTarget,
                            DropPosition = position,
                            WasSuccessful = true
                        });
                        
                        Debug.Log($"Successfully dropped {draggable.Transform.name} on {_currentDragTarget.Transform.name}");
                    }
                    else
                    {
                        EventManager.Instance.TriggerEvent(new DragDroppedEvent
                        {
                            Draggable = draggable,
                            Target = _currentDragTarget,
                            DropPosition = position,
                            WasSuccessful = false
                        });
                        
                        Debug.Log($"Failed to drop {draggable.Transform.name} on {_currentDragTarget.Transform.name}");
                    }
                }
                else
                {
                    EventManager.Instance.TriggerEvent(new DragDroppedEvent
                    {
                        Draggable = draggable,
                        Target = _currentDragTarget,
                        DropPosition = position,
                        WasSuccessful = false
                    });
                    
                    Debug.Log($"Cannot drop {draggable.Transform.name} on {_currentDragTarget.Transform.name}");
                }
            }
        }
        #endregion
    }
}
