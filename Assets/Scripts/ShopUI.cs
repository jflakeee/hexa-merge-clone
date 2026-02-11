using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HexaMerge.UI;
using HexaMerge.Monetization;

/// <summary>
/// 상점 UI
/// Assembly-CSharp에 배치 (IAPManager + UI 양쪽 참조 필요)
/// </summary>
public class ShopUI : BaseUI
{
    #region UI 참조

    [SerializeField] private Button _closeButton;
    [SerializeField] private Text _titleText;
    [SerializeField] private Text[] _productNameTexts;
    [SerializeField] private Text[] _productPriceTexts;
    [SerializeField] private Text[] _productDescTexts;
    [SerializeField] private Button[] _purchaseButtons;
    [SerializeField] private Text _statusText;

    #endregion

    #region 상태

    private List<ProductData> _products = new List<ProductData>();

    #endregion

    #region 초기화

    protected override void Initialize()
    {
        base.Initialize();

        if (_closeButton != null)
            _closeButton.onClick.AddListener(OnCloseClicked);

        // 상품 목록 로드
        LoadProducts();
    }

    protected override void Cleanup()
    {
        base.Cleanup();

        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(OnCloseClicked);
    }

    #endregion

    #region 표시

    protected override void OnShow()
    {
        base.OnShow();
        LoadProducts();
        UpdateProductDisplay();
        SetStatus("");
    }

    #endregion

    #region 상품 관리

    private void LoadProducts()
    {
        _products.Clear();
        var iapManager = IAPManager.Instance;
        if (iapManager != null)
        {
            _products = iapManager.GetAllProducts();
        }
    }

    private void UpdateProductDisplay()
    {
        if (_productNameTexts == null) return;

        int count = Mathf.Min(_products.Count, _productNameTexts.Length);

        for (int i = 0; i < _productNameTexts.Length; i++)
        {
            bool hasProduct = i < count;

            if (_productNameTexts[i] != null)
            {
                _productNameTexts[i].text = hasProduct ? _products[i].displayName : "";
                _productNameTexts[i].gameObject.SetActive(hasProduct);
            }

            if (_productPriceTexts != null && i < _productPriceTexts.Length && _productPriceTexts[i] != null)
            {
                _productPriceTexts[i].text = hasProduct ? _products[i].GetPriceString() : "";
                _productPriceTexts[i].gameObject.SetActive(hasProduct);
            }

            if (_productDescTexts != null && i < _productDescTexts.Length && _productDescTexts[i] != null)
            {
                _productDescTexts[i].text = hasProduct ? _products[i].description : "";
                _productDescTexts[i].gameObject.SetActive(hasProduct);
            }

            if (_purchaseButtons != null && i < _purchaseButtons.Length && _purchaseButtons[i] != null)
            {
                _purchaseButtons[i].gameObject.SetActive(hasProduct);

                if (hasProduct)
                {
                    // 이미 소유한 비소비성 상품이면 비활성화
                    var iap = IAPManager.Instance;
                    bool owned = iap != null && iap.IsProductOwned(_products[i].productId);
                    _purchaseButtons[i].interactable = !owned;
                }
            }
        }
    }

    #endregion

    #region 구매

    public void OnPurchaseClicked(int index)
    {
        if (index < 0 || index >= _products.Count) return;

        var product = _products[index];
        SetStatus("Processing...");

        var iap = IAPManager.Instance;
        if (iap != null)
        {
            iap.Purchase(product.productId, (result) =>
            {
                if (result.success)
                {
                    SetStatus($"{product.displayName} purchased!");
                    UpdateProductDisplay();
                }
                else
                {
                    SetStatus(result.errorMessage ?? "Purchase failed");
                }
            });
        }
        else
        {
            SetStatus("Store unavailable");
        }
    }

    private void SetStatus(string message)
    {
        if (_statusText != null)
        {
            _statusText.text = message;
        }
    }

    #endregion

    #region 버튼 이벤트

    private void OnCloseClicked()
    {
        Hide();

        // 메인 메뉴로 복귀
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMainMenu();
        }
    }

    #endregion
}
