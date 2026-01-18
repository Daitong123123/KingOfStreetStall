using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Core
{
    /// <summary>
    /// 资源加载完成事件
    /// </summary>
    public class ResourceLoadedEvent<T> : IEvent where T : UnityEngine.Object
    {
        public string ResourceName { get; set; }
        public T Resource { get; set; }
    }

    /// <summary>
    /// 资源管理器
    /// 统一管理游戏资源的加载、缓存和释放
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        #region 单例模式
        private static ResourceManager _instance;
        public static ResourceManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject resourceManagerObj = new GameObject("ResourceManager");
                    _instance = resourceManagerObj.AddComponent<ResourceManager>();
                    DontDestroyOnLoad(resourceManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 内部类
        /// <summary>
        /// 资源缓存项
        /// </summary>
        private class ResourceCacheItem
        {
            public UnityEngine.Object Resource { get; set; }
            public int LastAccessTime { get; set; }
            public int AccessCount { get; set; }
        }

        /// <summary>
        /// 资源加载请求
        /// </summary>
        private class ResourceLoadRequest
        {
            public string ResourceName { get; set; }
            public string FullPath { get; set; }
            public Type ResourceType { get; set; }
            public UnityAction<UnityEngine.Object> OnLoaded { get; set; }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 资源缓存字典
        /// Key: 资源名称
        /// Value: 资源缓存项
        /// </summary>
        private Dictionary<string, ResourceCacheItem> _resourceCache = new Dictionary<string, ResourceCacheItem>();

        /// <summary>
        /// 资源加载队列
        /// </summary>
        private Queue<ResourceLoadRequest> _loadQueue = new Queue<ResourceLoadRequest>();

        /// <summary>
        /// 当前是否正在加载资源
        /// </summary>
        private bool _isLoading = false;

        /// <summary>
        /// 缓存访问时间计数器
        /// </summary>
        private int _cacheTimeCounter = 0;

        /// <summary>
        /// 最大缓存资源数量
        /// </summary>
        public int MaxCacheSize { get; set; } = 100;

        /// <summary>
        /// 资源根路径
        /// </summary>
        public string ResourceRootPath { get; set; } = "";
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

        #region 资源预加载
        /// <summary>
        /// 预加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceNames">资源名称列表</param>
        public void PreloadResources<T>(params string[] resourceNames) where T : UnityEngine.Object
        {
            Debug.Log("Preloading resources...");
            foreach (string resourceName in resourceNames)
            {
                LoadResource<T>(resourceName);
            }
            Debug.Log($"Preloaded {resourceNames.Length} resources");
        }

        /// <summary>
        /// 预加载资源（异步）
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceNames">资源名称列表</param>
        public void PreloadResourcesAsync<T>(params string[] resourceNames) where T : UnityEngine.Object
        {
            Debug.Log("Preloading resources asynchronously...");
            foreach (string resourceName in resourceNames)
            {
                LoadResourceAsync<T>(resourceName);
            }
            Debug.Log($"Queued {resourceNames.Length} resources for asynchronous preloading");
        }
        #endregion

        #region 资源加载
        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceName">资源名称</param>
        /// <returns>加载的资源</returns>
        public T LoadResource<T>(string resourceName) where T : UnityEngine.Object
        {
            string fullPath = GetFullResourcePath(resourceName);
            
            // 检查缓存
            if (_resourceCache.ContainsKey(fullPath))
            {
                ResourceCacheItem cacheItem = _resourceCache[fullPath];
                cacheItem.LastAccessTime = ++_cacheTimeCounter;
                cacheItem.AccessCount++;
                
                T resource = cacheItem.Resource as T;
                Debug.Log($"Loaded resource from cache: {fullPath}");
                return resource;
            }

            // 从Resources加载
            T resourceObj = Resources.Load<T>(fullPath);
            if (resourceObj != null)
            {
                // 添加到缓存
                AddToCache(fullPath, resourceObj);
                Debug.Log($"Loaded resource: {fullPath}");
            }
            else
            {
                Debug.LogError($"Failed to load resource: {fullPath}");
            }

            return resourceObj;
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceName">资源名称</param>
        public void LoadResourceAsync<T>(string resourceName) where T : UnityEngine.Object
        {
            string fullPath = GetFullResourcePath(resourceName);
            
            // 检查缓存
            if (_resourceCache.ContainsKey(fullPath))
            {
                ResourceCacheItem cacheItem = _resourceCache[fullPath];
                cacheItem.LastAccessTime = ++_cacheTimeCounter;
                cacheItem.AccessCount++;
                
                T resource = cacheItem.Resource as T;
                Debug.Log($"Loaded resource from cache: {fullPath}");
                
                // 触发资源加载完成事件
                EventManager.Instance.TriggerEvent(new ResourceLoadedEvent<T>
                {
                    ResourceName = resourceName,
                    Resource = resource
                });
                return;
            }

            // 添加到加载队列
            var request = new ResourceLoadRequest
            {
                ResourceName = resourceName,
                FullPath = fullPath,
                ResourceType = typeof(T),
                OnLoaded = null
            };
            
            _loadQueue.Enqueue(request);
            
            // 开始加载队列
            if (!_isLoading)
            {
                StartCoroutine(ProcessLoadQueue());
            }
        }

        /// <summary>
        /// 异步加载资源并回调
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceName">资源名称</param>
        /// <param name="onLoaded">加载完成回调</param>
        public void LoadResourceAsync<T>(string resourceName, UnityAction<T> onLoaded) where T : UnityEngine.Object
        {
            string fullPath = GetFullResourcePath(resourceName);
            
            // 检查缓存
            if (_resourceCache.ContainsKey(fullPath))
            {
                ResourceCacheItem cacheItem = _resourceCache[fullPath];
                cacheItem.LastAccessTime = ++_cacheTimeCounter;
                cacheItem.AccessCount++;
                
                T resource = cacheItem.Resource as T;
                Debug.Log($"Loaded resource from cache: {fullPath}");
                
                onLoaded?.Invoke(resource);
                return;
            }

            // 添加到加载队列
            var request = new ResourceLoadRequest
            {
                ResourceName = resourceName,
                FullPath = fullPath,
                ResourceType = typeof(T),
                OnLoaded = (resource) => onLoaded?.Invoke(resource as T)
            };
            
            _loadQueue.Enqueue(request);
            
            // 开始加载队列
            if (!_isLoading)
            {
                StartCoroutine(ProcessLoadQueue());
            }
        }
        #endregion

        #region 资源获取
        /// <summary>
        /// 从缓存获取资源，如果不存在则返回null
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="resourceName">资源名称</param>
        /// <returns>资源对象</returns>
        public T GetResource<T>(string resourceName) where T : UnityEngine.Object
        {
            string fullPath = GetFullResourcePath(resourceName);
            
            if (_resourceCache.ContainsKey(fullPath))
            {
                ResourceCacheItem cacheItem = _resourceCache[fullPath];
                cacheItem.LastAccessTime = ++_cacheTimeCounter;
                cacheItem.AccessCount++;
                
                return cacheItem.Resource as T;
            }
            
            return null;
        }
        #endregion

        #region 资源释放
        /// <summary>
        /// 释放指定资源
        /// </summary>
        /// <param name="resourceName">资源名称</param>
        public void ReleaseResource(string resourceName)
        {
            string fullPath = GetFullResourcePath(resourceName);
            
            if (_resourceCache.ContainsKey(fullPath))
            {
                ResourceCacheItem cacheItem = _resourceCache[fullPath];
                
                // 如果是GameObject类型，需要特殊处理
                GameObject go = cacheItem.Resource as GameObject;
                if (go != null)
                {
                    // 资源由Resources管理，不需要Destroy，只需要从缓存中移除
                }
                
                _resourceCache.Remove(fullPath);
                Debug.Log($"Released resource: {fullPath}");
            }
        }

        /// <summary>
        /// 清空资源缓存
        /// </summary>
        public void ClearCache()
        {
            _resourceCache.Clear();
            Debug.Log("Cleared all resource cache");
        }

        /// <summary>
        /// 释放未使用的资源（超过最大缓存大小）
        /// </summary>
        public void ReleaseUnusedResources()
        {
            if (_resourceCache.Count <= MaxCacheSize)
                return;

            // 按访问时间排序，释放最久未使用的资源
            List<KeyValuePair<string, ResourceCacheItem>> sortedCache = new List<KeyValuePair<string, ResourceCacheItem>>(_resourceCache);
            sortedCache.Sort((a, b) => a.Value.LastAccessTime.CompareTo(b.Value.LastAccessTime));

            // 计算需要释放的资源数量
            int resourcesToRelease = _resourceCache.Count - MaxCacheSize;
            
            for (int i = 0; i < resourcesToRelease; i++)
            {
                string resourceName = sortedCache[i].Key;
                _resourceCache.Remove(resourceName);
                Debug.Log($"Released unused resource: {resourceName}");
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 获取资源的完整路径
        /// </summary>
        /// <param name="resourceName">资源名称</param>
        /// <returns>完整资源路径</returns>
        private string GetFullResourcePath(string resourceName)
        {
            if (string.IsNullOrEmpty(ResourceRootPath))
            {
                return resourceName;
            }
            
            return $"{ResourceRootPath}/{resourceName}";
        }

        /// <summary>
        /// 将资源添加到缓存
        /// </summary>
        /// <param name="resourcePath">资源路径</param>
        /// <param name="resource">资源对象</param>
        private void AddToCache(string resourcePath, UnityEngine.Object resource)
        {
            // 检查缓存大小
            if (_resourceCache.Count >= MaxCacheSize)
            {
                ReleaseUnusedResources();
            }

            // 添加到缓存
            _resourceCache[resourcePath] = new ResourceCacheItem
            {
                Resource = resource,
                LastAccessTime = ++_cacheTimeCounter,
                AccessCount = 1
            };
        }

        /// <summary>
        /// 处理资源加载队列
        /// </summary>
        /// <returns></returns>
        private IEnumerator ProcessLoadQueue()
        {
            _isLoading = true;
            
            while (_loadQueue.Count > 0)
            {
                ResourceLoadRequest request = _loadQueue.Dequeue();
                
                // 异步加载资源
                ResourceRequest resourceRequest = Resources.LoadAsync(request.FullPath, request.ResourceType);
                
                yield return resourceRequest;
                
                if (resourceRequest.asset != null)
                {
                    // 添加到缓存
                    AddToCache(request.FullPath, resourceRequest.asset);
                    
                    // 触发回调
                    request.OnLoaded?.Invoke(resourceRequest.asset);
                    
                    // 触发事件
                    Type eventType = typeof(ResourceLoadedEvent<>).MakeGenericType(request.ResourceType);
                    IEvent loadedEvent = Activator.CreateInstance(eventType) as IEvent;
                    
                    if (loadedEvent != null)
                    {
                        // 设置事件属性
                        eventType.GetProperty("ResourceName").SetValue(loadedEvent, request.ResourceName);
                        eventType.GetProperty("Resource").SetValue(loadedEvent, resourceRequest.asset);
                        
                        // 触发事件
                        EventManager.Instance.TriggerEvent(loadedEvent);
                    }
                    
                    Debug.Log($"Asynchronously loaded resource: {request.FullPath}");
                }
                else
                {
                    Debug.LogError($"Failed to asynchronously load resource: {request.FullPath}");
                }
            }
            
            _isLoading = false;
        }
        #endregion
    }
}