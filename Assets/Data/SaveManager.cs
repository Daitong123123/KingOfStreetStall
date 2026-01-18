using System;
using System.IO;
using UnityEngine;
using Core;

namespace Data
{
    /// <summary>
    /// 保存数据管理器
    /// 负责玩家数据的持久化存储和加载
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        #region 单例模式
        private static SaveManager _instance;
        public static SaveManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject saveManagerObj = new GameObject("SaveManager");
                    _instance = saveManagerObj.AddComponent<SaveManager>();
                    DontDestroyOnLoad(saveManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 常量定义
        /// <summary>
        /// 保存文件名称
        /// </summary>
        private const string SAVE_FILE_NAME = "player_data.json";
        
        /// <summary>
        /// 保存文件目录
        /// </summary>
        private string SaveDirectory
        {
            get { return Application.persistentDataPath + "/Saves/"; }
        }
        
        /// <summary>
        /// 完整保存文件路径
        /// </summary>
        private string SaveFilePath
        {
            get { return SaveDirectory + SAVE_FILE_NAME; }
        }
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
        }
        #endregion

        #region 保存数据结构
        /// <summary>
        /// 保存数据结构
        /// </summary>
        [Serializable]
        private class SaveData
        {
            /// <summary>
            /// 玩家金币
            /// </summary>
            public int Gold;
            
            /// <summary>
            /// 玩家等级
            /// </summary>
            public int Level;
            
            /// <summary>
            /// 玩家当前经验
            /// </summary>
            public int CurrentExperience;
            
            /// <summary>
            /// 玩家物品数据
            /// </summary>
            public PlayerItemData[] Inventory;
            
            /// <summary>
            /// 保存时间戳
            /// </summary>
            public long SaveTimestamp;
        }
        
        /// <summary>
        /// 玩家物品数据
        /// </summary>
        [Serializable]
        private class PlayerItemData
        {
            /// <summary>
            /// 物品ID
            /// </summary>
            public string ItemId;
            
            /// <summary>
            /// 物品数量
            /// </summary>
            public int Quantity;
            
            /// <summary>
            /// 物品品质
            /// </summary>
            public int Quality;
        }
        #endregion

        #region 保存和加载方法
        /// <summary>
        /// 保存玩家数据
        /// </summary>
        public void SavePlayerData()
        {
            try
            {
                // 创建保存目录
                if (!Directory.Exists(SaveDirectory))
                {
                    Directory.CreateDirectory(SaveDirectory);
                }
                
                // 构建保存数据
                SaveData saveData = new SaveData
                {
                    Gold = PlayerDataManager.Instance.Gold,
                    Level = PlayerDataManager.Instance.Level,
                    CurrentExperience = PlayerDataManager.Instance.CurrentExperience,
                    SaveTimestamp = DateTime.Now.Ticks
                };
                
                // 将数据序列化为JSON
                string jsonData = JsonUtility.ToJson(saveData, true);
                
                // 写入文件
                File.WriteAllText(SaveFilePath, jsonData);
                
                Debug.Log("Player data saved successfully: " + SaveFilePath);
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to save player data: " + e.Message);
            }
        }
        
        /// <summary>
        /// 加载玩家数据
        /// </summary>
        public void LoadPlayerData()
        {
            try
            {
                // 检查文件是否存在
                if (!File.Exists(SaveFilePath))
                {
                    Debug.Log("Save file not found, initializing with default data");
                    PlayerDataManager.Instance.InitializeDefaultData();
                    return;
                }
                
                // 读取文件内容
                string jsonData = File.ReadAllText(SaveFilePath);
                
                // 反序列化为SaveData对象
                SaveData saveData = JsonUtility.FromJson<SaveData>(jsonData);
                
                // 更新PlayerDataManager数据
                PlayerDataManager.Instance.Gold = saveData.Gold;
                PlayerDataManager.Instance.SetLevel(saveData.Level);
                PlayerDataManager.Instance.SetExperience(saveData.CurrentExperience);
                
                Debug.Log("Player data loaded successfully: " + SaveFilePath);
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to load player data: " + e.Message);
                PlayerDataManager.Instance.InitializeDefaultData();
            }
        }
        
        /// <summary>
        /// 删除保存文件
        /// </summary>
        public void DeleteSaveFile()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                    Debug.Log("Save file deleted: " + SaveFilePath);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to delete save file: " + e.Message);
            }
        }
        
        /// <summary>
        /// 检查保存文件是否存在
        /// </summary>
        /// <returns>是否存在保存文件</returns>
        public bool SaveFileExists()
        {
            return File.Exists(SaveFilePath);
        }
        
        /// <summary>
        /// 获取保存文件的最后修改时间
        /// </summary>
        /// <returns>最后修改时间</returns>
        public DateTime GetLastSaveTime()
        {
            if (File.Exists(SaveFilePath))
            {
                return File.GetLastWriteTime(SaveFilePath);
            }
            
            return DateTime.MinValue;
        }
        #endregion
    }
}