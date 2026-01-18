using UnityEngine;
using Core;

namespace Systems.EvaluationSystem
{
    public class EvaluationEffectSystem : MonoBehaviour
    {
        private static EvaluationEffectSystem _instance;
        public static EvaluationEffectSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject effectSystemObj = new GameObject("EvaluationEffectSystem");
                    _instance = effectSystemObj.AddComponent<EvaluationEffectSystem>();
                    DontDestroyOnLoad(effectSystemObj);
                }
                return _instance;
            }
        }

        private float _reputation = 50f;
        public float Reputation => _reputation;

        private int _baseCustomerCount = 10;

        private float _customerQualityFactor = 1f;
        public float CustomerQualityFactor => _customerQualityFactor;

        public int ExpectedCustomerCount => CalculateExpectedCustomers();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            EventManager.Instance.RegisterEvent<DishEvaluatedEvent>(OnDishEvaluated);
            Debug.Log("EvaluationEffectSystem initialized");
        }

        private void OnDestroy()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.UnregisterEvent<DishEvaluatedEvent>(OnDishEvaluated);
            }
        }

        private void OnDishEvaluated(DishEvaluatedEvent dishEvaluatedEvent)
        {
            if (dishEvaluatedEvent == null)
                return;

            float reputationChange = CalculateReputationChange(dishEvaluatedEvent.OverallRating);
            float customerQualityChange = CalculateCustomerQualityChange(dishEvaluatedEvent.OverallRating);

            UpdateReputation(reputationChange);
            UpdateCustomerQuality(customerQualityChange);

            Debug.Log("Evaluation Effect: Reputation " + _reputation.ToString("F2") + " (" + reputationChange.ToString("+0.00;-0.00") + "), Customer Quality " + _customerQualityFactor.ToString("F2") + " (" + customerQualityChange.ToString("+0.00;-0.00") + ")");
        }

        private float CalculateReputationChange(int rating)
        {
            float baseChange = (rating - 3f) * 2f;
            float randomFactor = 0.9f + UnityEngine.Random.value * 0.2f;
            return baseChange * randomFactor;
        }

        private float CalculateCustomerQualityChange(int rating)
        {
            float baseChange = (rating - 3f) * 0.05f;
            float randomFactor = 0.8f + UnityEngine.Random.value * 0.4f;
            return baseChange * randomFactor;
        }

        private void UpdateReputation(float change)
        {
            _reputation += change;
            _reputation = Mathf.Clamp(_reputation, 0f, 100f);
        }

        private void UpdateCustomerQuality(float change)
        {
            _customerQualityFactor += change;
            _customerQualityFactor = Mathf.Clamp(_customerQualityFactor, 0f, 2f);
        }

        private int CalculateExpectedCustomers()
        {
            float reputationFactor = _reputation / 100f * 2f;
            int expectedCustomers = Mathf.RoundToInt(_baseCustomerCount * reputationFactor);
            float randomFactor = 0.85f + UnityEngine.Random.value * 0.3f;
            expectedCustomers = Mathf.RoundToInt(expectedCustomers * randomFactor);
            return Mathf.Max(1, expectedCustomers);
        }

        public string GetReputationLevel()
        {
            if (_reputation >= 90f)
                return "传奇";
            else if (_reputation >= 80f)
                return "卓越";
            else if (_reputation >= 70f)
                return "优秀";
            else if (_reputation >= 60f)
                return "良好";
            else if (_reputation >= 50f)
                return "普通";
            else if (_reputation >= 40f)
                return "一般";
            else if (_reputation >= 30f)
                return "较差";
            else if (_reputation >= 20f)
                return "糟糕";
            else if (_reputation >= 10f)
                return "恶劣";
            else
                return "灾难性";
        }
    }
}