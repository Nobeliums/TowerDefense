using _Project.Develop.Runtime.Gameplay.Features.AbilityFeature;
using _Project.Develop.Runtime.Gameplay.Features.StageFeature;
using _Project.Develop.Runtime.Utilities.Input;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.Gameplay.States
{
	public class StageProcessState : State, IUpdatebleState
	{
		private StageProviderService _stageProviderService;
		private ActiveAbilityService _activeAbilityService;
		private IInputService _inputService;

		public StageProcessState(
			StageProviderService stageProviderService,
			ActiveAbilityService activeAbilityService,
			IInputService inputService)
		{
			_stageProviderService = stageProviderService;
			_activeAbilityService = activeAbilityService;
			_inputService = inputService;
		}

		public override void Enter()
		{
			base.Enter();
			
			_activeAbilityService.SetCurrent(ActiveAbilityType.Explosion);

			_stageProviderService.SwitchToNext();
			_stageProviderService.StartCurrent();
		}

		public void Update(float deltaTime)
		{
			_stageProviderService.UpdateCurrent(deltaTime);

			if (_inputService.IsActiveAbilityButtonPressed && EventSystem.current.IsPointerOverGameObject() == false)
				_activeAbilityService.TryUseCurrent(_inputService.CursorPosition);
		}

		public override void Exit()
		{
			base.Exit();

			_stageProviderService.CleanupCurrent();
		}
	}
}
