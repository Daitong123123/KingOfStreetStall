using Core;
using System;
using UnityEngine;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 顾客AI系统
    /// 管理顾客的行为决策和状态转换
    /// </summary>
    public class CustomerAI
    {
        private Customer _customer;
        private float _timeSinceLastAction = 0f;
        private float _decisionInterval = 1f;
        
        public CustomerAI(Customer customer)
        {
            _customer = customer;
        }
        
        public void Initialize()
        {
            Debug.Log($"CustomerAI initialized for: {_customer.CustomerId}");
        }
        
        public void Update()
        {
            _timeSinceLastAction += Time.deltaTime;
            
            if (_timeSinceLastAction >= _decisionInterval)
            {
                MakeDecision();
                _timeSinceLastAction = 0f;
            }
        }
        
        private void MakeDecision()
        {
            switch (_customer.CurrentState)
            {
                case CustomerState.Waiting:
                    HandleWaitingState();
                    break;
                case CustomerState.Ordering:
                    HandleOrderingState();
                    break;
                case CustomerState.Eating:
                    HandleEatingState();
                    break;
                case CustomerState.Paying:
                    HandlePayingState();
                    break;
                case CustomerState.Leaving:
                    HandleLeavingState();
                    break;
            }
        }
        
        private void HandleWaitingState()
        {
            // 等待状态下减少耐心
            _customer.Patience -= Time.deltaTime * 0.5f;
            
            // 如果耐心耗尽，离开
            if (_customer.Patience <= 0f)
            {
                _customer.Leave();
            }
        }
        
        private void HandleOrderingState()
        {
            // 自动进入点餐流程
            if (!_customer.HasOrdered)
            {
                _customer.StartOrdering();
            }
        }
        
        private void HandleEatingState()
        {
            // 用餐状态下自动减少耐心（较慢）
            _customer.Patience -= Time.deltaTime * 0.2f;
        }
        
        private void HandlePayingState()
        {
            // 支付状态下自动完成支付
            if (_customer.HasReceivedFood)
            {
                _customer.StartPaying();
            }
        }
        
        private void HandleLeavingState()
        {
            // 离开状态下自动完成离开
            _customer.Leave();
        }
    }
}