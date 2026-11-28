using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using _Project.Develop.Runtime.Gameplay.Features.LIfeCycle;
using _Project.Develop.Runtime.Gameplay.Features.SpawnFeatures;
using _Project.Develop.Runtime.Gameplay.Features.StageFeature;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Abilities
{
	public class FirstEnemiesOnWaveDamageAbilityService : IInitializable, IDisposable
	{
		private readonly AbilityService _abilityService;
		private readonly EntitiesLifeContext _entitiesLifeContext;
		private readonly StageProviderService _stageProviderService;

		private readonly Dictionary<Entity, IDisposable> _waitingForSpawnEnd = new();

		private FirstEnemiesOnWaveDamageAbilityConfig _config;
		private IDisposable _stageNumberDisposable;
		private int _damagedOnWaveCount;
		private bool _isActive;

		public FirstEnemiesOnWaveDamageAbilityService(
			AbilityService abilityService,
			EntitiesLifeContext entitiesLifeContext,
			StageProviderService stageProviderService)
		{
			_abilityService = abilityService;
			_entitiesLifeContext = entitiesLifeContext;
			_stageProviderService = stageProviderService;
		}

		public void Initialize()
		{
			if (_abilityService.TryGetAbility(AbilityType.FirstEnemiesOnWaveDamage, out AbilityConfig abilityConfig) == false)
				return;

			if (abilityConfig is not FirstEnemiesOnWaveDamageAbilityConfig config)
			{
				Debug.LogError($"{AbilityType.FirstEnemiesOnWaveDamage} config has wrong type: {abilityConfig.GetType().Name}");
				return;
			}

			_config = config;
			_isActive = true;

			_stageNumberDisposable = _stageProviderService.CurrentStageNumber.Subscribe(OnStageNumberChanged);
			_entitiesLifeContext.Added += OnEntityAdded;
			_entitiesLifeContext.Released += OnEntityReleased;
		}

		public void Dispose()
		{
			if (_isActive == false)
				return;

			_stageNumberDisposable.Dispose();
			_entitiesLifeContext.Added -= OnEntityAdded;
			_entitiesLifeContext.Released -= OnEntityReleased;

			foreach (IDisposable subscription in _waitingForSpawnEnd.Values)
				subscription.Dispose();

			_waitingForSpawnEnd.Clear();
			_isActive = false;
		}

		private void OnStageNumberChanged(int oldValue, int newValue) => _damagedOnWaveCount = 0;

		private void OnEntityAdded(Entity entity)
		{
			if (_damagedOnWaveCount >= _config.EnemiesCount)
				return;

			if (IsEnemy(entity) == false)
				return;

			_damagedOnWaveCount++;

			IDisposable subscription = entity.InSpawnProcess.Subscribe((oldValue, inSpawnProcess) =>
			{
				if (inSpawnProcess == false)
					ApplyDamage(entity);
			});

			_waitingForSpawnEnd.Add(entity, subscription);
		}

		private void OnEntityReleased(Entity entity) => StopWaiting(entity);

		private void ApplyDamage(Entity entity)
		{
			StopWaiting(entity);

			float damage = entity.MaxHealth.Value * _config.DamagePercent / 100f;

			entity.TakeDamageRequest.Invoke(damage);
		}

		private void StopWaiting(Entity entity)
		{
			if (_waitingForSpawnEnd.Remove(entity, out IDisposable subscription))
				subscription.Dispose();
		}

		private bool IsEnemy(Entity entity)
		{
			return entity.HasComponent<Team>()
			       && entity.Team.Value == Teams.Enemy
			       && entity.HasComponent<InSpawnProcess>()
			       && entity.HasComponent<MaxHealth>()
			       && entity.HasComponent<TakeDamageRequest>();
		}
	}
}
