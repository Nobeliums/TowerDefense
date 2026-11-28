using System;
using _Project.Develop.Runtime.Meta.Configs;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using _Project.Develop.Runtime.UI.Presenters;

namespace _Project.Develop.Runtime.UI.Core.MainMenu.AbilitiesShop
{
	public class ShopItemPresenter : IPresenter
	{
		public event Action<AbilityConfig> Purchased;
		public event Action<AbilityConfig> NotEnoughCurrency;

		private readonly ShopItemView _view;
		private readonly AbilityConfig _config;
		private readonly ShopService _shopService;
		private readonly StartWalletViewConfig _walletViewConfig;

		public ShopItemPresenter(
			ShopItemView view,
			AbilityConfig config,
			ShopService shopService,
			StartWalletViewConfig walletViewConfig)
		{
			_view = view;
			_config = config;
			_shopService = shopService;
			_walletViewConfig = walletViewConfig;
		}

		public ShopItemView View => _view;

		public void Initialize()
		{
			_view.SetIcon(_config.Icon);
			_view.SetName(_config.Name);
			_view.SetDescription(_config.Description);
			_view.SetCurrencyIcon(_walletViewConfig.GetViewBy(_config.Price.Currency));
			_view.SetPriceText(_config.Price.Amount.ToString());

			UpdatePurchaseState();

			_view.BuyClicked += OnBuyClicked;
		}

		public void Dispose()
		{
			_view.BuyClicked -= OnBuyClicked;
		}

		private void OnBuyClicked()
		{
			if (_shopService.TryBuy(_config.Type))
			{
				UpdatePurchaseState();
				Purchased?.Invoke(_config);
			}
			else
			{
				NotEnoughCurrency?.Invoke(_config);
			}
		}

		private void UpdatePurchaseState()
		{
			_view.SetPurchased(_shopService.IsPurchased(_config.Type));
		}
	}
}
