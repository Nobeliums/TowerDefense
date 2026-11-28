using System;
using _Project.Develop.Runtime.UI.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Core.MainMenu.AbilitiesShop
{
	public class ShopItemView : MonoBehaviour, IView
	{
		public event Action BuyClicked;

		[SerializeField] private Image _icon;
		[SerializeField] private TMP_Text _name;
		[SerializeField] private TMP_Text _description;

		[Header("Buy button")]
		[SerializeField] private Button _buyButton;
		[SerializeField] private Image _currencyIcon;
		[SerializeField] private TMP_Text _priceText;

		[Header("Purchased")]
		[SerializeField] private GameObject _purchased;

		private void Awake() => _buyButton.onClick.AddListener(OnBuyClicked);

		private void OnDestroy() => _buyButton.onClick.RemoveListener(OnBuyClicked);

		public void SetIcon(Sprite icon) => _icon.sprite = icon;

		public void SetName(string itemName) => _name.text = itemName;

		public void SetDescription(string description) => _description.text = description;

		public void SetCurrencyIcon(Sprite icon) => _currencyIcon.sprite = icon;

		public void SetPriceText(string text) => _priceText.text = text;

		public void SetPurchased(bool isPurchased)
		{
			_buyButton.gameObject.SetActive(isPurchased == false);
			_purchased.SetActive(isPurchased);
		}

		private void OnBuyClicked() => BuyClicked?.Invoke();
	}
}
