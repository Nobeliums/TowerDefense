using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.Explosion;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Utilities;
using _Project.Develop.Runtime.Utilities.Input;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.Gameplay.Features.GameplayInputHandlers
{
	public class PlayerExplosionInputHandler : IInputHandler
	{
		private ExplosionService _explosionService;
		private IInputService _inputService;
		private TowerHolderService _towerHolderService;

		public PlayerExplosionInputHandler(ExplosionService explosionService, IInputService inputService, TowerHolderService towerHolderService)
		{
			_explosionService = explosionService;
			_inputService = inputService;
			_towerHolderService = towerHolderService;
		}

		public void Update(float deltaTime)
		{
			if (_inputService.IsAttackButtonPressed == false || EventSystem.current.IsPointerOverGameObject())
				return;

			Entity tower = _towerHolderService.Tower;

			if (tower == null)
				return;

			_explosionService.CreateExplosion(
				_inputService.CursorPosition,
				tower.ExplosionRadius.Value,
				tower.ModifiedExplosionDamage.Value,
				Layers.CharacterMask,
				Teams.Player);
		}
	}
}
