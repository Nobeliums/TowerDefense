using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Explosion
{
	public class ExplosionDamageBonusSystem : IInitializableSystem, IDisposableSystem
	{
		private ReactiveVariable<float> _baseDamage;
		private ReactiveVariable<float> _bonusPercent;
		private ReactiveVariable<float> _modifiedDamage;

		private IDisposable _baseDamageDisposable;
		private IDisposable _bonusPercentDisposable;

		public void OnInit(Entity entity)
		{
			_baseDamage = entity.BaseExplosionDamage;
			_bonusPercent = entity.ExplosionDamageBonusPercent;
			_modifiedDamage = entity.ModifiedExplosionDamage;

			_baseDamageDisposable = _baseDamage.Subscribe(OnValueChanged);
			_bonusPercentDisposable = _bonusPercent.Subscribe(OnValueChanged);

			Recalculate();
		}

		public void OnDispose()
		{
			_baseDamageDisposable.Dispose();
			_bonusPercentDisposable.Dispose();
		}

		private void OnValueChanged(float oldValue, float newValue) => Recalculate();

		private void Recalculate()
			=> _modifiedDamage.Value = _baseDamage.Value * (1f + _bonusPercent.Value / 100f);
	}
}
