using System;
using _Project.Develop.Runtime.Gameplay.Configs.Buildings;
using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using _Project.Develop.Runtime.Meta.Configs;
using _Project.Develop.Runtime.UI.Presenters;

namespace _Project.Develop.Runtime.UI.Core.Gameplay.Buildings
{
	public class BuildingItemPresenter : IPresenter
	{
		private readonly BuildingItemView _view;
		private readonly BuildingConfig _config;
		private readonly BuildingService _buildingService;
		private readonly StartWalletViewConfig _walletViewConfig;

		private IDisposable _currentBuildingDisposable;

		public BuildingItemPresenter(
			BuildingItemView view,
			BuildingConfig config,
			BuildingService buildingService,
			StartWalletViewConfig walletViewConfig)
		{
			_view = view;
			_config = config;
			_buildingService = buildingService;
			_walletViewConfig = walletViewConfig;
		}

		public BuildingItemView View => _view;

		public void Initialize()
		{
			_view.SetIcon(_config.Icon);
			_view.SetName(_config.Name);
			_view.SetCurrencyIcon(_walletViewConfig.GetViewBy(_config.Price.Currency));
			_view.SetPriceText(_config.Price.Amount.ToString());

			UpdateSelection(_buildingService.CurrentBuilding.Value);

			_currentBuildingDisposable = _buildingService.CurrentBuilding.Subscribe(OnCurrentBuildingChanged);
			_view.Clicked += OnClicked;
		}

		public void Dispose()
		{
			_view.Clicked -= OnClicked;
			_currentBuildingDisposable?.Dispose();
		}

		private void OnClicked() => _buildingService.CurrentBuilding.Value = _config.Type;

		private void OnCurrentBuildingChanged(BuildingType oldValue, BuildingType newValue) => UpdateSelection(newValue);

		private void UpdateSelection(BuildingType currentBuilding) => _view.SetSelected(currentBuilding == _config.Type);
	}
}
