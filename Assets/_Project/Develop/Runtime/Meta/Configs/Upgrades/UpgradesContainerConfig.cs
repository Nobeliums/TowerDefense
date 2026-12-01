using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Upgrades;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Upgrades
{
	[CreateAssetMenu(fileName = "UpgradesContainerConfig", menuName = "Project/Meta/Upgrades/UpgradesContainerConfig")]
	public class UpgradesContainerConfig : ScriptableObject
	{
		[SerializeField] private List<UpgradeConfig> _upgrades;

		public IReadOnlyList<UpgradeConfig> Upgrades => _upgrades;

		public UpgradeConfig GetBy(UpgradeType type)
		{
			UpgradeConfig config = _upgrades.Find(upgrade => upgrade != null && upgrade.Type == type);

			if (config == null)
				throw new InvalidOperationException($"Upgrade config for {type} not found in {name}");

			return config;
		}
	}
}
