using _Project.Develop.Runtime.Gameplay.Configs.Buildings;
using _Project.Develop.Runtime.Gameplay.Features.Mines;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Buildings
{
	public class BuildingService
	{
		private const float CheckRadius = 0.5f;
		
		private readonly Collider[] _buildingChecker = new Collider[1];
		
		private readonly BuildingsFactory _buildingFactory;
		private readonly BuildingsContainerConfig _containerConfig;
		private readonly WalletService _walletService;

		public BuildingService(BuildingsFactory buildingFactory, BuildingsContainerConfig containerConfig, WalletService walletService)
		{
			_buildingFactory = buildingFactory;
			_containerConfig = containerConfig;
			_walletService = walletService;
		}

		public ReactiveVariable<BuildingType> CurrentBuilding { get; set; } = new();

		public void Build(Vector3 position)
		{
			BuildingConfig config = _containerConfig.GetBy(CurrentBuilding.Value);

			_buildingFactory.Create(position, config);
			
			_walletService.Debit(config.Price.Amount, config.Price.Currency);
		}

		public bool CanBuild(Vector3 position)
		{
			if (CurrentBuilding.Value == BuildingType.None)
				return false;
			
			if (Physics.OverlapSphereNonAlloc(position, CheckRadius, _buildingChecker, Layers.CharacterMask) > 0)
				return false;

			ShopItemPrice price = _containerConfig.GetBy(CurrentBuilding.Value).Price;

			if (_walletService.IsEnough(price.Amount, price.Currency) == false)
				return false;
			
			return true;
		}
	}
}