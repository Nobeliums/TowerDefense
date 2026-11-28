using _Project.Develop.Runtime.UI.Core.MainMenu.AbilitiesShop;
using _Project.Develop.Runtime.UI.View;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.UI.Core.Popups
{
	public class ShopPopupView : PopupBaseView
	{
		public const string HelloMessage = "Choose ability to buy";

		[SerializeField] private TMP_Text _titleText;
		[SerializeField] private ShopItemListView _shopItemListView;
		[SerializeField] private TextBoxView _infoBoxView;

		public ShopItemListView ShopItemListView => _shopItemListView;

		public void SetTitle(string title) => _titleText.text = title;

		public void SetInfoBoxMessage(string text) =>  _infoBoxView.SetText(text);
	}
}
