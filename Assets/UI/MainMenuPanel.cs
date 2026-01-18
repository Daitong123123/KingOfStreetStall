using UnityEngine;
using Core;

namespace UI
{
    /// <summary>
    /// 主菜单面板
    /// 处理主菜单的显示和交互
    /// </summary>
    public class MainMenuPanel : UIPanel
    {
        #region 生命周期方法
        protected override void Awake()
        {
            // 设置面板名称
            _panelName = "MainMenuPanel";
            base.Awake();
        }
        #endregion

        #region 事件处理方法
        /// <summary>
        /// 开始新游戏
        /// </summary>
        public void OnStartGame()
        {
            Debug.Log("MainMenuPanel: OnStartGame clicked");
            
            // 设置游戏状态为游戏中
            GameManager.Instance.SetGameState(GameState.GamePlaying);
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        public void OnLoadGame()
        {
            Debug.Log("MainMenuPanel: OnLoadGame clicked");
            
            // 触发加载游戏事件
            EventManager.Instance.TriggerEvent(new LoadGameEvent());
            
            // 设置游戏状态为游戏中
            GameManager.Instance.SetGameState(GameState.GamePlaying);
        }

        /// <summary>
        /// 打开设置面板
        /// </summary>
        public void OnSettings()
        {
            Debug.Log("MainMenuPanel: OnSettings clicked");
            
            // 打开设置面板
            UIManager.Instance.OpenPanel("SettingsPanel");
        }
        #endregion
    }
}