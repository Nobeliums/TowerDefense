using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Abilities
{
	public class NewWaveHealSystem : IInitializableSystem, IDisposableSystem
	{
		private readonly IReadOnlyReactiveVariable<int> _currentStageNumber;

		private ReactiveVariable<float> _healPercent;
		private ReactiveVariable<float> _maxHealth;
		private ReactiveEvent<float> _healRequest;

		private IDisposable _stageNumberDisposable;

		public NewWaveHealSystem(IReadOnlyReactiveVariable<int> currentStageNumber)
		{
			_currentStageNumber = currentStageNumber;
		}

		public void OnInit(Entity entity)
		{
			_healPercent = entity.NewWaveHeal;
			_maxHealth = entity.MaxHealth;
			_healRequest = entity.HealRequest;

			_stageNumberDisposable = _currentStageNumber.Subscribe(OnStageNumberChanged);
		}

		private void OnStageNumberChanged(int oldValue, int newValue)
		{
			float amount = _maxHealth.Value * _healPercent.Value / 100f;

			_healRequest.Invoke(amount);
		}

		public void OnDispose()
		{
			_stageNumberDisposable.Dispose();
		}
	}
}
