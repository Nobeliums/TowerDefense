using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Attack
{
	public class InstantShootSystem : IInitializableSystem, IDisposableSystem
	{
		private readonly EntitiesFactory _entitiesFactory;

		private Entity _entity;
		
		private ReactiveEvent _attackDelayEndEvent;
		private ReactiveVariable<float> _damage;
		private ReactiveVariable<float> _projectileSpeed;
		private string _projectilePrefabPath;
		private Transform _shootPoint;

		private IDisposable _attackDelayEndDisposable;

		public InstantShootSystem(EntitiesFactory entitiesFactory)
		{
			_entitiesFactory = entitiesFactory;
		}

		public void OnInit(Entity entity)
		{
			_attackDelayEndEvent = entity.AttackDelayEndEvent;
			_damage = entity.InstantAttackDamage;
			_projectileSpeed = entity.ProjectileSpeed;
			_projectilePrefabPath = entity.ProjectilePrefabPath;
			_shootPoint = entity.ShootPoint;
			_entity = entity;

			_attackDelayEndDisposable = _attackDelayEndEvent.Subscribe(OnAttackDelayEnd);
		}

		private void OnAttackDelayEnd()
		{
			_entitiesFactory.CreateProjectile(
				_shootPoint.position,
				_shootPoint.forward,
				_damage.Value,
				_projectileSpeed.Value,
				_projectilePrefabPath,
				_entity);
		}

		public void OnDispose()
		{
			_attackDelayEndDisposable.Dispose();
		}
	}
}