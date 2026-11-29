using System;
using _Project.Develop.Runtime.UI.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.UI.Core.Gameplay.Buildings
{
	public class BuildingItemView : MonoBehaviour, IView
	{
		public event Action Clicked;

		[SerializeField] private Button _selectButton;
		[SerializeField] private Image _icon;
		[SerializeField] private TMP_Text _name;

		[Header("Price")]
		[SerializeField] private Image _currencyIcon;
		[SerializeField] private TMP_Text _priceText;

		[Header("Selection")]
		[SerializeField] private Image _background;
		[SerializeField] private Color _selectedColor = Color.yellow;
		[SerializeField] private Color _unselectedColor = Color.white;

		private void Awake() => _selectButton.onClick.AddListener(OnClicked);

		private void OnDestroy() => _selectButton.onClick.RemoveListener(OnClicked);

		public void SetIcon(Sprite icon) => _icon.sprite = icon;

		public void SetName(string buildingName) => _name.text = buildingName;

		public void SetCurrencyIcon(Sprite icon) => _currencyIcon.sprite = icon;

		public void SetPriceText(string text) => _priceText.text = text;

		public void SetSelected(bool isSelected) => _background.color = isSelected ? _selectedColor : _unselectedColor;

		private void OnClicked() => Clicked?.Invoke();
	}
}
