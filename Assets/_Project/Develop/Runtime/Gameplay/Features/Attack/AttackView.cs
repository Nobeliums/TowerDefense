using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Attack
{
	public class AttackView : EntityView
	{
		private readonly int InAttackProcessKey = Animator.StringToHash("InAttackProcess");

		[SerializeField] private Animator _animator;

		private ReactiveVariable<bool> _inAttackProcess;
		private IDisposable _inAttackProcessDisposable;

		private void OnValidate()
		{
			if (_animator == null)
				_animator = GetComponent<Animator>();
		}

		protected override void OnEntityStartedWork(Entity entity)
		{
			_inAttackProcess = entity.InAttackProcess;

			_inAttackProcessDisposable = _inAttackProcess.Subscribe(OnInAttackProcessChanged);
			UpdateInAttackProcessKey(_inAttackProcess.Value);
		}

		public override void Cleanup(Entity entity)
		{
			base.Cleanup(entity);

			_inAttackProcessDisposable?.Dispose();
		}

		private void OnInAttackProcessChanged(bool oldValue, bool newValue)
			=> UpdateInAttackProcessKey(newValue);

		private void UpdateInAttackProcessKey(bool value)
			=> _animator.SetBool(InAttackProcessKey, value);
	}
}
