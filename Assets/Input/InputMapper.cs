using System.Collections.Generic;
using UnityEngine;

namespace GameInput
{
    /// <summary>
    /// 输入映射器
    /// 管理输入设备的输入映射到游戏中的动作名称
    /// </summary>
    public class InputMapper
    {
        #region 字段和属性
        /// <summary>
        /// 键盘输入映射
        /// </summary>
        protected Dictionary<KeyCode, string> _keyboardMappings = new Dictionary<KeyCode, string>();
        public Dictionary<KeyCode, string> KeyboardMappings => _keyboardMappings;
        
        /// <summary>
        /// 鼠标输入映射
        /// </summary>
        protected Dictionary<MouseButton, string> _mouseMappings = new Dictionary<MouseButton, string>();
        public Dictionary<MouseButton, string> MouseMappings => _mouseMappings;
        
        /// <summary>
        /// 触摸输入映射
        /// </summary>
        protected Dictionary<int, string> _touchMappings = new Dictionary<int, string>();
        public Dictionary<int, string> TouchMappings => _touchMappings;
        #endregion

        #region 构造方法
        /// <summary>
        /// 初始化输入映射器
        /// </summary>
        public InputMapper()
        {
            Initialize();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化输入映射器
        /// </summary>
        public void Initialize()
        {
            // 初始化映射字典
            _keyboardMappings = new Dictionary<KeyCode, string>();
            _mouseMappings = new Dictionary<MouseButton, string>();
            _touchMappings = new Dictionary<int, string>();
        }
        #endregion

        #region 输入映射方法
        /// <summary>
        /// 映射键盘输入到动作名称
        /// </summary>
        /// <param name="keyCode">键码</param>
        /// <param name="actionName">动作名称</param>
        public void MapInput(KeyCode keyCode, string actionName)
        {
            if (_keyboardMappings.ContainsKey(keyCode))
            {
                _keyboardMappings[keyCode] = actionName;
            }
            else
            {
                _keyboardMappings.Add(keyCode, actionName);
            }
        }
        
        /// <summary>
        /// 映射鼠标按钮到动作名称
        /// </summary>
        /// <param name="mouseButton">鼠标按钮</param>
        /// <param name="actionName">动作名称</param>
        public void MapInput(MouseButton mouseButton, string actionName)
        {
            if (_mouseMappings.ContainsKey(mouseButton))
            {
                _mouseMappings[mouseButton] = actionName;
            }
            else
            {
                _mouseMappings.Add(mouseButton, actionName);
            }
        }
        
        /// <summary>
        /// 映射触摸输入到动作名称
        /// </summary>
        /// <param name="touchIndex">触摸索引</param>
        /// <param name="actionName">动作名称</param>
        public void MapInput(int touchIndex, string actionName)
        {
            if (_touchMappings.ContainsKey(touchIndex))
            {
                _touchMappings[touchIndex] = actionName;
            }
            else
            {
                _touchMappings.Add(touchIndex, actionName);
            }
        }
        
        /// <summary>
        /// 获取键盘输入对应的动作名称
        /// </summary>
        /// <param name="keyCode">键码</param>
        /// <returns>动作名称</returns>
        public string GetActionName(KeyCode keyCode)
        {
            if (_keyboardMappings.ContainsKey(keyCode))
            {
                return _keyboardMappings[keyCode];
            }
            return string.Empty;
        }
        
        /// <summary>
        /// 获取鼠标按钮对应的动作名称
        /// </summary>
        /// <param name="mouseButton">鼠标按钮</param>
        /// <returns>动作名称</returns>
        public string GetActionName(MouseButton mouseButton)
        {
            if (_mouseMappings.ContainsKey(mouseButton))
            {
                return _mouseMappings[mouseButton];
            }
            return string.Empty;
        }
        
        /// <summary>
        /// 获取触摸输入对应的动作名称
        /// </summary>
        /// <param name="touchIndex">触摸索引</param>
        /// <returns>动作名称</returns>
        public string GetActionName(int touchIndex)
        {
            if (_touchMappings.ContainsKey(touchIndex))
            {
                return _touchMappings[touchIndex];
            }
            return string.Empty;
        }
        
        /// <summary>
        /// 移除键盘输入映射
        /// </summary>
        /// <param name="keyCode">键码</param>
        public void RemoveMapping(KeyCode keyCode)
        {
            if (_keyboardMappings.ContainsKey(keyCode))
            {
                _keyboardMappings.Remove(keyCode);
            }
        }
        
        /// <summary>
        /// 移除鼠标按钮映射
        /// </summary>
        /// <param name="mouseButton">鼠标按钮</param>
        public void RemoveMapping(MouseButton mouseButton)
        {
            if (_mouseMappings.ContainsKey(mouseButton))
            {
                _mouseMappings.Remove(mouseButton);
            }
        }
        
        /// <summary>
        /// 移除触摸输入映射
        /// </summary>
        /// <param name="touchIndex">触摸索引</param>
        public void RemoveMapping(int touchIndex)
        {
            if (_touchMappings.ContainsKey(touchIndex))
            {
                _touchMappings.Remove(touchIndex);
            }
        }
        
        /// <summary>
        /// 清空所有映射
        /// </summary>
        public void ClearAllMappings()
        {
            _keyboardMappings.Clear();
            _mouseMappings.Clear();
            _touchMappings.Clear();
        }
        #endregion
    }
}