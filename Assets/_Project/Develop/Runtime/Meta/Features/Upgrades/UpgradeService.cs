using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Configs.Upgrades;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.DataManagment;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;

namespace _Project.Develop.Runtime.Meta.Features.Upgrades
{
	public class UpgradeService : IDataReader<PlayerData>, IDataWriter<PlayerData>
	{
		private readonly ConfigService _configService;

		private readonly List<UpgradeType> _purchasedUpgrades = new();

		public UpgradeService(ConfigService configService, PlayerDataProvider playerDataProvider)
		{
			_configService = configService;

			playerDataProvider.RegisterDataReader(this);
			playerDataProvider.RegisterDataWriter(this);
		}

		public bool IsUnlocked(UpgradeType type) => _purchasedUpgrades.Contains(type);

		public bool TryGetUpgrade(UpgradeType type, out UpgradeConfig config)
		{
			if (IsUnlocked(type) == false)
			{
				config = null;
				return false;
			}

			config = _configService.GetConfig<UpgradesContainerConfig>().GetBy(type);
			return true;
		}

		public void Unlock(UpgradeType type)
		{
			if (IsUnlocked(type))
				throw new InvalidOperationException($"Upgrade {type} is already unlocked");

			_purchasedUpgrades.Add(type);
		}

		public void ReadFrom(PlayerData data)
		{
			_purchasedUpgrades.Clear();

			if (data.PurchasedUpgrades != null)
				_purchasedUpgrades.AddRange(data.PurchasedUpgrades);
		}

		public void WriteTo(PlayerData data)
		{
			data.PurchasedUpgrades ??= new List<UpgradeType>();

			data.PurchasedUpgrades.Clear();
			data.PurchasedUpgrades.AddRange(_purchasedUpgrades);
		}
	}
}
