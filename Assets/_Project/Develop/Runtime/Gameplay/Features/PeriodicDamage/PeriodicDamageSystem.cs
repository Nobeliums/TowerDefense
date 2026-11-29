using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Utilities;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.PeriodicDamage
{
	public class PeriodicDamageSystem : IInitializableSystem, IUpdatableSystem
	{
		private ReactiveVariable<float> _periodicDamageInitialTime;
		private ReactiveVariable<float> _periodicDamageCurrentTime;
		private ReactiveVariable<float> _periodicDamage;

		private ReactiveVariable<Teams> _ownerTeam;

		private Buffer<Entity> _contactBuffer;
		
		public void OnInit(Entity entity)
		{
			_periodicDamageInitialTime = entity.PeriodicDamageInitialTime;
			_periodicDamageCurrentTime = entity.PeriodicDamageCurrentTime;
			_periodicDamage = entity.PeriodicDamage;

			_contactBuffer = entity.ContactEntitiesBuffer;
			_ownerTeam = entity.Team;
		}

		public void OnUpdate(float dt)
		{
			if (_periodicDamageCurrentTime.Value >= _periodicDamageInitialTime.Value)
				ApplyPeriodicDamage();
			
			_periodicDamageCurrentTime.Value += dt;
		}

		private void ApplyPeriodicDamage()
		{
			for (int i = _contactBuffer.Count - 1; i >= 0; i--)
			{
				Entity target = _contactBuffer.Items[i];

				if (CanApplyDamageTo(target) == false)
					continue;
				
				target.TakeDamageRequest.Invoke(_periodicDamage.Value);
			}
			
			_periodicDamageCurrentTime.Value = 0.0f;
		}

		private bool CanApplyDamageTo(Entity target)
		{
			if (target == null)
				return false;

			if (target.HasComponent<TakeDamageRequest>() == false)
				return false;

			if (target.TryGetTeam(out ReactiveVariable<Teams> team) && team.Value == _ownerTeam.Value)
				return false;
			
			return true;
		}
	}
}