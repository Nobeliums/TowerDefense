using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AbilityFeature
{
	public class BuildingAbility : IActiveAbility
	{
		private BuildingService _buildingService;

		public BuildingAbility(BuildingService buildingService)
		{
			_buildingService = buildingService;
		}

		public bool CanUse(Vector3 position)
			=> _buildingService.CanBuild(position);

		public void Use(Vector3 position)
			=> _buildingService.Build(position);
	}
}