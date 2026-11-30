using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.Explosion;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Utilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AbilityFeature
{
	public class ExplosionAbility : IActiveAbility
	{
		private ExplosionService _explosionService;
		private TowerHolderService _towerHolderService;

		public ExplosionAbility(ExplosionService explosionService, TowerHolderService towerHolderService)
		{
			_explosionService = explosionService;
			_towerHolderService = towerHolderService;
		}

		public bool CanUse(Vector3 position)
		{
			Entity tower = _towerHolderService.Tower;
			
			if (tower == null || tower.IsDead.Value)
				return false;

			return true;
		}

		public void Use(Vector3 position)
		{ 
			Entity tower = _towerHolderService.Tower;

			_explosionService.CreateExplosion(
				position,
				tower.ExplosionRadius.Value,
				tower.ModifiedExplosionDamage.Value,
				Layers.CharacterMask,
				Teams.Player);
		}
	}
}