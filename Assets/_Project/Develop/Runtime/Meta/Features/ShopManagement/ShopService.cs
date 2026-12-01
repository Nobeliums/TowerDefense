using System;
using _Project.Develop.Runtime.Meta.Configs.Upgrades;
using _Project.Develop.Runtime.Meta.Features.Upgrades;
using _Project.Develop.Runtime.Meta.Features.Wallet;

namespace _Project.Develop.Runtime.Meta.Features.ShopManagement
{
	public class ShopService
	{
		private readonly WalletService _walletService;
		private readonly UpgradeService _upgradeService;
		private readonly UpgradesContainerConfig _upgradesConfig;

		public ShopService(
			WalletService walletService,
			UpgradeService upgradeService,
			UpgradesContainerConfig upgradesConfig)
		{
			_walletService = walletService;
			_upgradeService = upgradeService;
			_upgradesConfig = upgradesConfig;
		}

		public bool IsPurchased(UpgradeType type) => _upgradeService.IsUnlocked(type);

		public ShopItemPrice GetPriceFor(UpgradeType type) => _upgradesConfig.GetBy(type).Price;

		public bool TryBuy(UpgradeType type)
		{
			if (IsPurchased(type))
				throw new InvalidOperationException($"Upgrade {type} is already purchased");

			ShopItemPrice price = GetPriceFor(type);

			if (_walletService.IsEnough(price.Amount, price.Currency) == false)
				return false;

			_walletService.Debit(price.Amount, price.Currency);
			_upgradeService.Unlock(type);

			return true;
		}
	}
}
