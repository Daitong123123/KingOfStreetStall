using Core;
using System;
using UnityEngine;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 情绪系统
    /// 管理顾客情绪的变化和影响
    /// </summary>
    public class EmotionSystem
    {
        private Customer _customer;
        
        public EmotionSystem(Customer customer)
        {
            _customer = customer;
        }
        
        public void Initialize()
        {
            Debug.Log($"EmotionSystem initialized for: {_customer.CustomerId}");
        }
        
        public void Update()
        {
            // 根据当前状态调整情绪
            AdjustEmotionBasedOnState();
        }
        
        /// <summary>
        /// 根据耐心值更新情绪
        /// </summary>
        public void UpdateEmotionBasedOnPatience()
        {
            float patience = _customer.Patience;
            CustomerEmotion newEmotion;
            
            if (patience >= 80f)
            {
                newEmotion = CustomerEmotion.Happy;
            }
            else if (patience >= 60f)
            {
                newEmotion = CustomerEmotion.Neutral;
            }
            else if (patience >= 40f)
            {
                newEmotion = CustomerEmotion.Impatient;
            }
            else if (patience >= 20f)
            {
                newEmotion = CustomerEmotion.Angry;
            }
            else
            {
                newEmotion = CustomerEmotion.Disappointed;
            }
            
            _customer.CurrentEmotion = newEmotion;
        }
        
        /// <summary>
        /// 根据当前状态调整情绪
        /// </summary>
        private void AdjustEmotionBasedOnState()
        {
            switch (_customer.CurrentState)
            {
                case CustomerState.Eating:
                    // 用餐状态下情绪缓慢恢复
                    _customer.Patience += Time.deltaTime * 0.3f;
                    break;
                case CustomerState.Paying:
                    // 支付状态下情绪恢复
                    _customer.Patience += Time.deltaTime * 0.5f;
                    break;
            }
        }
        
        /// <summary>
        /// 根据收到的食物质量调整情绪
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        public void AdjustEmotionBasedOnFoodQuality(float foodQuality)
        {
            if (foodQuality >= 90f)
            {
                // 非常满意，大幅增加耐心
                _customer.Patience += 30f;
            }
            else if (foodQuality >= 70f)
            {
                // 满意，增加耐心
                _customer.Patience += 15f;
            }
            else if (foodQuality >= 50f)
            {
                // 一般，略微增加耐心
                _customer.Patience += 5f;
            }
            else
            {
                // 不满意，减少耐心
                _customer.Patience -= 10f;
            }
        }
    }
}