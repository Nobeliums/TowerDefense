using System;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Meta.Features.Wallet;

namespace _Project.Develop.Runtime.Meta.Features.ShopManagement
{
	public class ShopService
	{
		private readonly WalletService _walletService;
		private readonly AbilityService _abilityService;
		private readonly AbilitiesContainerConfig _abilitiesConfig;

		public ShopService(
			WalletService walletService,
			AbilityService abilityService,
			AbilitiesContainerConfig abilitiesConfig)
		{
			_walletService = walletService;
			_abilityService = abilityService;
			_abilitiesConfig = abilitiesConfig;
		}

		public bool IsPurchased(AbilityType type) => _abilityService.IsUnlocked(type);

		public ShopItemPrice GetPriceFor(AbilityType type) => _abilitiesConfig.GetBy(type).Price;

		public bool TryBuy(AbilityType type)
		{
			if (IsPurchased(type))
				throw new InvalidOperationException($"Ability {type} is already purchased");

			ShopItemPrice price = GetPriceFor(type);

			if (_walletService.IsEnough(price.Amount, price.Currency) == false)
				return false;

			_walletService.Debit(price.Amount, price.Currency);
			_abilityService.Unlock(type);

			return true;
		}
	}
}
