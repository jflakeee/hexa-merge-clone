using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HexaMerge.Monetization
{
    /// <summary>
    /// 인앱 결제 관리자
    /// Unity IAP 연동 처리
    /// </summary>
    public class IAPManager : MonoBehaviour
    {
        #region 싱글톤

        private static IAPManager _instance;
        public static IAPManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<IAPManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("IAPManager");
                        _instance = go.AddComponent<IAPManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region 상수

        // 상품 ID
        public const string PRODUCT_REMOVE_ADS = "com.hexamerge.removeads";
        public const string PRODUCT_STARTER_PACK = "com.hexamerge.starterpack";
        public const string PRODUCT_COIN_SMALL = "com.hexamerge.coin.small";
        public const string PRODUCT_COIN_MEDIUM = "com.hexamerge.coin.medium";
        public const string PRODUCT_COIN_LARGE = "com.hexamerge.coin.large";

        private const string PURCHASES_KEY = "HexaMerge_Purchases";

        #endregion

        #region 설정

        [Header("상품 카탈로그")]
        [SerializeField] private ProductCatalog _productCatalog;

        [Header("테스트 설정")]
        [SerializeField] private bool _testMode = true;
        [SerializeField] private float _testPurchaseDelay = 1f;

        #endregion

        #region 이벤트

        /// <summary>초기화 완료 이벤트</summary>
        public event Action OnInitialized;

        /// <summary>초기화 실패 이벤트</summary>
        public event Action<string> OnInitializeFailed;

        /// <summary>구매 시작 이벤트</summary>
        public event Action<string> OnPurchaseStarted;

        /// <summary>구매 완료 이벤트</summary>
        public event Action<PurchaseResult> OnPurchaseCompleted;

        /// <summary>구매 실패 이벤트</summary>
        public event Action<PurchaseResult> OnPurchaseFailed;

        /// <summary>구매 복원 완료 이벤트</summary>
        public event Action<int> OnRestoreCompleted; // 복원된 상품 수

        #endregion

        #region 속성

        /// <summary>초기화 완료 여부</summary>
        public bool IsInitialized { get; private set; }

        /// <summary>현재 구매 상태</summary>
        public PurchaseState CurrentPurchaseState { get; private set; } = PurchaseState.Idle;

        /// <summary>구매 진행 중 여부</summary>
        public bool IsPurchasing => CurrentPurchaseState == PurchaseState.Purchasing;

        #endregion

        #region 내부 변수

        private Dictionary<string, ProductData> _products = new Dictionary<string, ProductData>();
        private HashSet<string> _ownedProducts = new HashSet<string>();
        private Action<PurchaseResult> _pendingPurchaseCallback;
        private string _pendingProductId;

        #endregion

        #region Unity 생명주기

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Initialize();
        }

        #endregion

        #region 초기화

        /// <summary>
        /// IAP 시스템 초기화
        /// </summary>
        public void Initialize()
        {
            if (IsInitialized)
            {
                Debug.Log("[IAPManager] 이미 초기화됨");
                return;
            }

            Debug.Log("[IAPManager] 초기화 시작");

            // 상품 카탈로그 로드
            LoadProductCatalog();

            // 구매 내역 로드
            LoadPurchases();

            // TODO: Unity IAP 초기화
            // var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            // RegisterProducts(builder);
            // UnityPurchasing.Initialize(this, builder);

#if UNITY_EDITOR
            // 에디터에서는 즉시 초기화 완료
            StartCoroutine(SimulateInitialization());
#endif
        }

        /// <summary>
        /// 초기화 시뮬레이션 (에디터용)
        /// </summary>
        private IEnumerator SimulateInitialization()
        {
            yield return new WaitForSeconds(0.5f);
            OnInitializationComplete();
        }

        /// <summary>
        /// 초기화 완료 콜백
        /// </summary>
        private void OnInitializationComplete()
        {
            IsInitialized = true;
            Debug.Log("[IAPManager] 초기화 완료");
            OnInitialized?.Invoke();
        }

        /// <summary>
        /// 초기화 실패 콜백
        /// </summary>
        private void OnInitializationFailed(string error)
        {
            Debug.LogError($"[IAPManager] 초기화 실패: {error}");
            OnInitializeFailed?.Invoke(error);
        }

        /// <summary>
        /// 상품 카탈로그 로드
        /// </summary>
        private void LoadProductCatalog()
        {
            _products.Clear();

            // ScriptableObject에서 로드
            if (_productCatalog != null && _productCatalog.products != null)
            {
                foreach (var product in _productCatalog.products)
                {
                    _products[product.productId] = product;
                }
                Debug.Log($"[IAPManager] 상품 카탈로그 로드: {_products.Count}개");
                return;
            }

            // 기본 상품 등록
            RegisterDefaultProducts();
        }

        /// <summary>
        /// 기본 상품 등록
        /// </summary>
        private void RegisterDefaultProducts()
        {
            // 광고 제거
            _products[PRODUCT_REMOVE_ADS] = new ProductData
            {
                productId = PRODUCT_REMOVE_ADS,
                displayName = "광고 제거",
                description = "모든 광고를 제거합니다",
                formattedPrice = "₩3,900",
                priceInCents = 3900,
                type = ProductType.NonConsumable
            };

            // 스타터 팩
            _products[PRODUCT_STARTER_PACK] = new ProductData
            {
                productId = PRODUCT_STARTER_PACK,
                displayName = "스타터 팩",
                description = "코인 5,000개 + 랜덤 아이템 3개",
                formattedPrice = "₩5,900",
                priceInCents = 5900,
                type = ProductType.Consumable,
                rewardType = RewardType.Coins,
                rewardAmount = 5000
            };

            // 코인 패키지
            _products[PRODUCT_COIN_SMALL] = new ProductData
            {
                productId = PRODUCT_COIN_SMALL,
                displayName = "코인 1,000개",
                description = "소형 코인 패키지",
                formattedPrice = "₩1,200",
                priceInCents = 1200,
                type = ProductType.Consumable,
                rewardType = RewardType.Coins,
                rewardAmount = 1000
            };

            _products[PRODUCT_COIN_MEDIUM] = new ProductData
            {
                productId = PRODUCT_COIN_MEDIUM,
                displayName = "코인 5,000개",
                description = "중형 코인 패키지 (20% 보너스)",
                formattedPrice = "₩4,900",
                priceInCents = 4900,
                type = ProductType.Consumable,
                rewardType = RewardType.Coins,
                rewardAmount = 5000
            };

            _products[PRODUCT_COIN_LARGE] = new ProductData
            {
                productId = PRODUCT_COIN_LARGE,
                displayName = "코인 15,000개",
                description = "대형 코인 패키지 (50% 보너스)",
                formattedPrice = "₩12,000",
                priceInCents = 12000,
                type = ProductType.Consumable,
                rewardType = RewardType.Coins,
                rewardAmount = 15000
            };

            Debug.Log($"[IAPManager] 기본 상품 등록: {_products.Count}개");
        }

        #endregion

        #region 구매

        /// <summary>
        /// 상품 구매
        /// </summary>
        public void Purchase(string productId, Action<PurchaseResult> callback = null)
        {
            if (!IsInitialized)
            {
                Debug.LogError("[IAPManager] 초기화되지 않았습니다");
                var result = new PurchaseResult(productId, false)
                {
                    state = PurchaseState.Failed,
                    errorMessage = "IAP가 초기화되지 않았습니다"
                };
                callback?.Invoke(result);
                OnPurchaseFailed?.Invoke(result);
                return;
            }

            if (IsPurchasing)
            {
                Debug.LogWarning("[IAPManager] 이미 구매 진행 중입니다");
                var result = new PurchaseResult(productId, false)
                {
                    state = PurchaseState.Failed,
                    errorMessage = "이미 구매가 진행 중입니다"
                };
                callback?.Invoke(result);
                return;
            }

            if (!_products.ContainsKey(productId))
            {
                Debug.LogError($"[IAPManager] 알 수 없는 상품: {productId}");
                var result = new PurchaseResult(productId, false)
                {
                    state = PurchaseState.Failed,
                    errorMessage = "상품을 찾을 수 없습니다"
                };
                callback?.Invoke(result);
                OnPurchaseFailed?.Invoke(result);
                return;
            }

            // 비소비성 상품이고 이미 소유 중인 경우
            var product = _products[productId];
            if (product.type == ProductType.NonConsumable && _ownedProducts.Contains(productId))
            {
                Debug.Log($"[IAPManager] 이미 소유한 상품: {productId}");
                var result = new PurchaseResult(productId, true)
                {
                    state = PurchaseState.Success
                };
                callback?.Invoke(result);
                return;
            }

            _pendingProductId = productId;
            _pendingPurchaseCallback = callback;
            CurrentPurchaseState = PurchaseState.Purchasing;

            Debug.Log($"[IAPManager] 구매 시작: {productId}");
            OnPurchaseStarted?.Invoke(productId);

            // TODO: Unity IAP 구매 시작
            // controller.InitiatePurchase(productId);

#if UNITY_EDITOR
            // 에디터에서는 구매 시뮬레이션
            StartCoroutine(SimulatePurchase(productId));
#endif
        }

        /// <summary>
        /// 구매 시뮬레이션 (에디터용)
        /// </summary>
        private IEnumerator SimulatePurchase(string productId)
        {
            yield return new WaitForSeconds(_testPurchaseDelay);

            // 테스트 모드에서는 항상 성공
            if (_testMode)
            {
                OnPurchaseSuccess(productId, "test_receipt_" + Guid.NewGuid().ToString("N"));
            }
            else
            {
                // 80% 확률로 성공
                if (UnityEngine.Random.value < 0.8f)
                {
                    OnPurchaseSuccess(productId, "test_receipt_" + Guid.NewGuid().ToString("N"));
                }
                else
                {
                    OnPurchaseFailure(productId, "테스트 구매 실패");
                }
            }
        }

        /// <summary>
        /// 구매 성공 처리
        /// </summary>
        private void OnPurchaseSuccess(string productId, string receipt)
        {
            CurrentPurchaseState = PurchaseState.Success;

            var result = new PurchaseResult(productId, true)
            {
                receipt = receipt,
                transactionId = Guid.NewGuid().ToString("N")
            };

            // 상품 처리
            ProcessPurchasedProduct(productId);

            Debug.Log($"[IAPManager] 구매 성공: {productId}");
            OnPurchaseCompleted?.Invoke(result);
            _pendingPurchaseCallback?.Invoke(result);

            // 상태 초기화
            _pendingPurchaseCallback = null;
            _pendingProductId = null;
            CurrentPurchaseState = PurchaseState.Idle;
        }

        /// <summary>
        /// 구매 실패 처리
        /// </summary>
        private void OnPurchaseFailure(string productId, string error)
        {
            CurrentPurchaseState = PurchaseState.Failed;

            var result = new PurchaseResult(productId, false)
            {
                errorMessage = error
            };

            Debug.LogWarning($"[IAPManager] 구매 실패: {productId} - {error}");
            OnPurchaseFailed?.Invoke(result);
            _pendingPurchaseCallback?.Invoke(result);

            // 상태 초기화
            _pendingPurchaseCallback = null;
            _pendingProductId = null;
            CurrentPurchaseState = PurchaseState.Idle;
        }

        /// <summary>
        /// 구매된 상품 처리
        /// </summary>
        private void ProcessPurchasedProduct(string productId)
        {
            if (!_products.TryGetValue(productId, out var product))
            {
                Debug.LogError($"[IAPManager] 상품 정보 없음: {productId}");
                return;
            }

            // 비소비성 상품 기록
            if (product.type == ProductType.NonConsumable)
            {
                _ownedProducts.Add(productId);
                SavePurchases();
            }

            // 상품별 처리
            switch (productId)
            {
                case PRODUCT_REMOVE_ADS:
                    AdManager.Instance?.ActivateAdFree();
                    break;

                case PRODUCT_STARTER_PACK:
                    // TODO: 스타터 팩 보상 지급
                    // CurrencyManager.Instance?.AddCoins(5000);
                    // ProgressionManager.Instance?.AddRandomItems(3);
                    Debug.Log("[IAPManager] 스타터 팩 보상 지급");
                    break;

                case PRODUCT_COIN_SMALL:
                case PRODUCT_COIN_MEDIUM:
                case PRODUCT_COIN_LARGE:
                    // TODO: 코인 지급
                    // CurrencyManager.Instance?.AddCoins(product.rewardAmount);
                    Debug.Log($"[IAPManager] 코인 {product.rewardAmount}개 지급");
                    break;
            }
        }

        #endregion

        #region 구매 복원

        /// <summary>
        /// 구매 복원 (iOS 필수)
        /// </summary>
        public void RestorePurchases(Action<int> callback = null)
        {
            if (!IsInitialized)
            {
                Debug.LogError("[IAPManager] 초기화되지 않았습니다");
                callback?.Invoke(0);
                return;
            }

            Debug.Log("[IAPManager] 구매 복원 시작");

            // TODO: Unity IAP 구매 복원
            // 플랫폼에 따라 다름

#if UNITY_EDITOR
            // 에디터에서는 시뮬레이션
            StartCoroutine(SimulateRestore(callback));
#endif
        }

        /// <summary>
        /// 복원 시뮬레이션 (에디터용)
        /// </summary>
        private IEnumerator SimulateRestore(Action<int> callback)
        {
            yield return new WaitForSeconds(1f);

            int restoredCount = 0;

            // 저장된 구매 내역에서 복원
            foreach (var productId in _ownedProducts)
            {
                if (_products.TryGetValue(productId, out var product))
                {
                    if (product.type == ProductType.NonConsumable)
                    {
                        ProcessPurchasedProduct(productId);
                        restoredCount++;
                    }
                }
            }

            Debug.Log($"[IAPManager] 구매 복원 완료: {restoredCount}개");
            OnRestoreCompleted?.Invoke(restoredCount);
            callback?.Invoke(restoredCount);
        }

        #endregion

        #region 저장/로드

        /// <summary>
        /// 구매 내역 저장
        /// </summary>
        private void SavePurchases()
        {
            var data = new PurchaseData { ownedProducts = new List<string>(_ownedProducts) };
            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(PURCHASES_KEY, json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 구매 내역 로드
        /// </summary>
        private void LoadPurchases()
        {
            _ownedProducts.Clear();

            string json = PlayerPrefs.GetString(PURCHASES_KEY, null);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    var data = JsonUtility.FromJson<PurchaseData>(json);
                    if (data?.ownedProducts != null)
                    {
                        foreach (var productId in data.ownedProducts)
                        {
                            _ownedProducts.Add(productId);
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[IAPManager] 구매 내역 로드 실패: {e.Message}");
                }
            }

            Debug.Log($"[IAPManager] 구매 내역 로드: {_ownedProducts.Count}개");
        }

        [Serializable]
        private class PurchaseData
        {
            public List<string> ownedProducts;
        }

        #endregion

        #region 상품 정보

        /// <summary>
        /// 상품 정보 가져오기
        /// </summary>
        public ProductData GetProduct(string productId)
        {
            _products.TryGetValue(productId, out var product);
            return product;
        }

        /// <summary>
        /// 모든 상품 목록
        /// </summary>
        public List<ProductData> GetAllProducts()
        {
            return new List<ProductData>(_products.Values);
        }

        /// <summary>
        /// 타입별 상품 목록
        /// </summary>
        public List<ProductData> GetProductsByType(ProductType type)
        {
            var result = new List<ProductData>();
            foreach (var product in _products.Values)
            {
                if (product.type == type)
                    result.Add(product);
            }
            return result;
        }

        /// <summary>
        /// 상품 소유 여부
        /// </summary>
        public bool IsProductOwned(string productId)
        {
            return _ownedProducts.Contains(productId);
        }

        /// <summary>
        /// 광고 제거 소유 여부
        /// </summary>
        public bool HasRemoveAds()
        {
            return _ownedProducts.Contains(PRODUCT_REMOVE_ADS);
        }

        #endregion

        #region 유틸리티

        /// <summary>
        /// 모든 데이터 초기화 (디버그용)
        /// </summary>
        public void ResetAllData()
        {
            _ownedProducts.Clear();
            PlayerPrefs.DeleteKey(PURCHASES_KEY);
            PlayerPrefs.Save();
            Debug.Log("[IAPManager] 모든 데이터 초기화됨");
        }

        #endregion
    }
}
