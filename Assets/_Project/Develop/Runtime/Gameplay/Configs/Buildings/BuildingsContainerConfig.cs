using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Buildings
{
	[CreateAssetMenu(fileName = "BuildingsContainerConfig", menuName = "Project/Gameplay/Buildings/BuildingsContainerConfig")]
	public class BuildingsContainerConfig : ScriptableObject
	{
		[SerializeField] private List<BuildingConfig> _buildings;

		public IReadOnlyList<BuildingConfig> Buildings => _buildings;

		public BuildingConfig GetBy(BuildingType type)
		{
			BuildingConfig config = _buildings.Find(building => building != null && building.Type == type);

			if (config == null)
				throw new InvalidOperationException($"Building config for {type} not found in {name}");

			return config;
		}
	}
}
