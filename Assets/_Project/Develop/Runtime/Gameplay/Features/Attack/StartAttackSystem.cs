using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Attack
{
	public class StartAttackSystem : IInitializableSystem, IDisposableSystem
	{
		private ReactiveEvent _startAttackRequest;
		private ReactiveEvent _startAttackEvent;

		private ReactiveVariable<bool> _inAttackProcess;
		private ICompositeCondition _canStartAttack;

		private IDisposable _startAttackRequestDisposable;
		
		public void OnInit(Entity entity)
		{
			_startAttackRequest = entity.StartAttackRequest;
			_startAttackEvent = entity.StartAttackEvent;

			_inAttackProcess = entity.InAttackProcess;
			_canStartAttack = entity.CanStartAttack;

			_startAttackRequestDisposable = _startAttackRequest.Subscribe(OnStartAttackRequest);
		}

		private void OnStartAttackRequest()
		{
			if (_canStartAttack.Evaluate() == false)
				return;

			_inAttackProcess.Value = true;
			_startAttackEvent.Invoke();
		}

		public void OnDispose()
		{
			_startAttackRequestDisposable.Dispose();
		}
	}
}