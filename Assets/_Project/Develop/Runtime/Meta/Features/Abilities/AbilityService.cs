using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.DataManagment;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;

namespace _Project.Develop.Runtime.Meta.Features.Abilities
{
	public class AbilityService : IDataReader<PlayerData>, IDataWriter<PlayerData>
	{
		private readonly ConfigService _configService;

		private readonly List<AbilityType> _purchasedAbilities = new();

		public AbilityService(ConfigService configService, PlayerDataProvider playerDataProvider)
		{
			_configService = configService;

			playerDataProvider.RegisterDataReader(this);
			playerDataProvider.RegisterDataWriter(this);
		}

		public bool IsUnlocked(AbilityType type) => _purchasedAbilities.Contains(type);

		public bool TryGetAbility(AbilityType type, out AbilityConfig config)
		{
			if (IsUnlocked(type) == false)
			{
				config = null;
				return false;
			}

			config = _configService.GetConfig<AbilitiesContainerConfig>().GetBy(type);
			return true;
		}

		public void Unlock(AbilityType type)
		{
			if (IsUnlocked(type))
				throw new InvalidOperationException($"Ability {type} is already unlocked");

			_purchasedAbilities.Add(type);
		}

		public void ReadFrom(PlayerData data)
		{
			_purchasedAbilities.Clear();

			if (data.PurchasedAbilities != null)
				_purchasedAbilities.AddRange(data.PurchasedAbilities);
		}

		public void WriteTo(PlayerData data)
		{
			data.PurchasedAbilities ??= new List<AbilityType>();

			data.PurchasedAbilities.Clear();
			data.PurchasedAbilities.AddRange(_purchasedAbilities);
		}
	}
}
