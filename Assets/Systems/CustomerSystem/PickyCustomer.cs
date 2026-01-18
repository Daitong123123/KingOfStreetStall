using UnityEngine;
using Core;
using System.Collections.Generic;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 挑剔顾客
    /// 严格要求，高奖励，耐心值较低
    /// </summary>
    public class PickyCustomer : Customer
    {
        public override void Initialize(string customerId, CustomerType customerType)
        {
            base.Initialize(customerId, customerType);
            
            // 挑剔顾客的特殊初始化
            Patience = 60f; // 挑剔顾客耐心值较低
        }
        
        /// <summary>
        /// 生成订单
        /// </summary>
        protected override void GenerateOrder()
        {
            // 挑剔顾客订单较为复杂，随机选择2-3道菜，且可能有特殊要求
            int orderCount = Random.Range(2, 4);
            OrderItems.Clear();
            
            // 临时使用硬编码的菜品列表，避免依赖MenuManager
            List<string> availableDishes = new List<string> { "noodle", "rice", "dumpling", "soup", "vegetable" };
            for (int i = 0; i < orderCount; i++)
            {
                if (availableDishes.Count > 0)
                {
                    int randomIndex = Random.Range(0, availableDishes.Count);
                    OrderItems.Add(availableDishes[randomIndex]);
                    availableDishes.RemoveAt(randomIndex);
                }
            }
            
            HasOrdered = true;
        }
        
        /// <summary>
        /// 评价食物
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        protected override void EvaluateFood(float foodQuality)
        {
            // 挑剔顾客评价较为严格
            if (foodQuality >= 90f)
            {
                SatisfactionRating = 5;
            }
            else if (foodQuality >= 80f)
            {
                SatisfactionRating = 4;
            }
            else if (foodQuality >= 70f)
            {
                SatisfactionRating = 3;
            }
            else if (foodQuality >= 60f)
            {
                SatisfactionRating = 2;
            }
            else
            {
                SatisfactionRating = 1;
            }
            
            // 计算小费（基础金额的0-30%）
            float baseAmount = OrderItems.Count * 15f; // 每道菜15元基础价格
            TipAmount = baseAmount * (SatisfactionRating / 5f) * 0.15f;
            PaymentAmount = baseAmount + TipAmount;
        }
    }
}