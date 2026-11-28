using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.UI.Core.MainMenu;
using _Project.Develop.Runtime.UI.Core.MainMenu.AbilitiesShop;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;

namespace _Project.Develop.Runtime.UI.Core.Popups
{
	public class ShopPopupPresenter : PopupBasePresenter
	{
		private const string NotEnoughCurrencyMessage = "Not enough currency for {0}, you have {1} {2}, you need {3}";
		private const string SuccessBuyMessage = "Bought {0}. Now you have {1} {2}";

		private readonly ShopPopupView _popupView;
		private readonly ViewFactory _viewFactory;
		private readonly MainMenuPresenterFactory _mainMenuPresenterFactory;
		private readonly WalletService _walletService;
		private readonly PlayerDataProvider _playerDataProvider;
		private readonly AbilitiesContainerConfig _abilitiesConfig;

		private readonly List<ShopItemPresenter> _presenters = new();

		public ShopPopupPresenter(
			ShopPopupView popupView,
			ICoroutinePerformer coroutinePerformer,
			ViewFactory viewFactory,
			MainMenuPresenterFactory mainMenuPresenterFactory,
			WalletService walletService,
			PlayerDataProvider playerDataProvider,
			AbilitiesContainerConfig abilitiesConfig) : base(coroutinePerformer)
		{
			_popupView = popupView;
			_viewFactory = viewFactory;
			_mainMenuPresenterFactory = mainMenuPresenterFactory;
			_walletService = walletService;
			_playerDataProvider = playerDataProvider;
			_abilitiesConfig = abilitiesConfig;
		}

		protected override PopupBaseView View => _popupView;

		public override void Initialize()
		{
			base.Initialize();

			_popupView.SetInfoBoxMessage(ShopPopupView.HelloMessage);

			foreach (AbilityConfig ability in _abilitiesConfig.Abilities)
			{
				ShopItemView view = _viewFactory.Create<ShopItemView>(ViewIds.ShopItemView);
				_popupView.ShopItemListView.Add(view);

				ShopItemPresenter presenter = _mainMenuPresenterFactory.CreateShopItemPresenter(view, ability);

				presenter.Initialize();
				presenter.Purchased += OnPurchased;
				presenter.NotEnoughCurrency += OnNotEnoughCurrency;

				_presenters.Add(presenter);
			}
		}

		public override void Dispose()
		{
			base.Dispose();

			foreach (ShopItemPresenter presenter in _presenters)
			{
				presenter.Purchased -= OnPurchased;
				presenter.NotEnoughCurrency -= OnNotEnoughCurrency;

				presenter.Dispose();
				_popupView.ShopItemListView.Remove(presenter.View);
				_viewFactory.Release(presenter.View);
			}

			_presenters.Clear();
		}

		private void OnPurchased(AbilityConfig ability)
		{
			_coroutinePerformer.StartPerform(_playerDataProvider.SaveAsync());

			WalletCurrencyType currency = ability.Price.Currency;

			_popupView.SetInfoBoxMessage(String.Format(
				SuccessBuyMessage,
				ability.Name,
				_walletService.GetCurrency(currency).Value,
				currency.ToString()));
		}

		private void OnNotEnoughCurrency(AbilityConfig ability)
		{
			WalletCurrencyType currency = ability.Price.Currency;

			_popupView.SetInfoBoxMessage(String.Format(
				NotEnoughCurrencyMessage,
				ability.Name,
				_walletService.GetCurrency(currency).Value,
				currency.ToString(),
				ability.Price.Amount));
		}
	}
}
