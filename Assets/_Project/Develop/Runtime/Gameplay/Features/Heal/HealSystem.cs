using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Heal
{
	public class HealSystem : IInitializableSystem, IDisposableSystem
	{
		private ReactiveEvent<float> _healRequest;
		private ReactiveEvent<float> _healEvent;

		private ReactiveVariable<float> _currentHealth;
		private ReactiveVariable<float> _maxHealth;

		private ICompositeCondition _canHeal;

		private IDisposable _requestDisposable;

		public void OnInit(Entity entity)
		{
			_healRequest = entity.HealRequest;
			_healEvent = entity.HealEvent;

			_currentHealth = entity.CurrentHealth;
			_maxHealth = entity.MaxHealth;

			_canHeal = entity.CanHeal;

			_requestDisposable = _healRequest.Subscribe(OnHealRequest);
		}

		private void OnHealRequest(float amount)
		{
			if (amount < 0)
				throw new ArgumentOutOfRangeException(nameof(amount), amount, "Value cannot be negative.");

			if (_canHeal.Evaluate() == false)
				return;

			_currentHealth.Value = MathF.Min(_currentHealth.Value + amount, _maxHealth.Value);

			_healEvent.Invoke(amount);
		}

		public void OnDispose()
		{
			_requestDisposable.Dispose();
		}
	}
}
