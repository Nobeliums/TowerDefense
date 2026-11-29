using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using _Project.Develop.Runtime.Utilities.Input;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.Gameplay.Features.GameplayInputHandlers
{
	public class BuildingPlacementInputHandler : IInputHandler
	{
		private readonly BuildingService _buildingsService;
		private readonly IInputService _inputService;

		public BuildingPlacementInputHandler(
			BuildingService buildingsService,
			IInputService inputService)
		{
			_buildingsService = buildingsService;
			_inputService = inputService;
		}

		public void Update(float deltaTime)
		{
			if (_inputService.IsAttackButtonPressed == false)
				return;

			if (EventSystem.current.IsPointerOverGameObject())
				return;

			_buildingsService.TryBuild(_inputService.CursorPosition);
		}
	}
}
