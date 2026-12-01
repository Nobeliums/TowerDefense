using _Project.Develop.Runtime.Gameplay.Features.AbilityFeature;
using _Project.Develop.Runtime.Gameplay.Features.StageFeature;
using _Project.Develop.Runtime.Utilities.Input;
using _Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.Gameplay.States
{
	public class PreparationState : State, IUpdatebleState
	{
		private readonly WaveStartRequestService _waveStartRequestService;
		private readonly IInputService _inputService;
		private readonly ActiveAbilityService  _activeAbilityService;

		public PreparationState(
			WaveStartRequestService waveStartRequestService,
			IInputService inputService,
			ActiveAbilityService activeAbilityService)
		{
			_waveStartRequestService = waveStartRequestService;
			_inputService = inputService;
			_activeAbilityService = activeAbilityService;
		}

		public override void Enter()
		{
			base.Enter();
			
			_activeAbilityService.SetCurrent(ActiveAbilityType.Building);

			_waveStartRequestService.Open();
		}

		public void Update(float deltaTime)
		{
			if (_inputService.IsActiveAbilityButtonPressed && EventSystem.current.IsPointerOverGameObject() == false)
				_activeAbilityService.TryUseCurrent(_inputService.CursorPosition);
		}

		public override void Exit()
		{
			base.Exit();

			_waveStartRequestService.Close();
		}
	}
}
