using _Project.Develop.Runtime.Features.Gamecycle;
using _Project.Develop.Runtime.Meta.Features.GameStatistics;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;
using _Project.Develop.Runtime.Utilities.Input;
using _Project.Develop.Runtime.Utilities.StateMachineCore;

namespace _Project.Develop.Runtime.Gameplay.States
{
	public class DefeatState : EndGameState, IUpdatebleState
	{
		private readonly GameStatisticsService _gameStatisticsService;
		private readonly PlayerDataProvider _playerDataProvider;
		private readonly ICoroutinePerformer _coroutinePerformer;
		private readonly GameResultBroadcaster _gameResultBroadcaster;

		public DefeatState(
			IInputService inputService,
			GameStatisticsService gameStatisticsService,
			PlayerDataProvider playerDataProvider,
			ICoroutinePerformer coroutinePerformer,
			GameResultBroadcaster gameResultBroadcaster) : base(inputService)
		{
			_gameStatisticsService = gameStatisticsService;
			_playerDataProvider = playerDataProvider;
			_coroutinePerformer = coroutinePerformer;
			_gameResultBroadcaster = gameResultBroadcaster;
		}

		public override void Enter()
		{
			base.Enter();

			_gameStatisticsService.OnLoseGame();
			_coroutinePerformer.StartPerform(_playerDataProvider.SaveAsync());

			_gameResultBroadcaster.InvokeDefeated();
		}

		public void Update(float deltaTime)
		{
		}
	}
}
