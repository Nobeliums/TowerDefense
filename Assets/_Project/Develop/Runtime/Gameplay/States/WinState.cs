using _Project.Develop.Runtime.Features.Gamecycle;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Meta.Features.GameStatistics;
using _Project.Develop.Runtime.Meta.Features.LevelsProgression;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;
using _Project.Develop.Runtime.Utilities.Input;
using _Project.Develop.Runtime.Utilities.StateMachineCore;

namespace _Project.Develop.Runtime.Gameplay.States
{
	public class WinState : EndGameState, IUpdatebleState
	{
		private readonly GameStatisticsService _gameStatisticsService;
		private readonly WalletService _walletService;
		private readonly LevelsProgressionService _levelsProgressionService;
		private readonly PlayerDataProvider _playerDataProvider;
		private readonly ICoroutinePerformer _coroutinePerformer;
		private readonly TowerHolderService _towerHolderService;
		private readonly GameResultBroadcaster _gameResultBroadcaster;
		private readonly int _levelNumber;
		private readonly int _winReward;
		private readonly int _perfectWinDiamondReward;

		public WinState(
			IInputService inputService,
			GameStatisticsService gameStatisticsService,
			WalletService walletService,
			LevelsProgressionService levelsProgressionService,
			PlayerDataProvider playerDataProvider,
			ICoroutinePerformer coroutinePerformer,
			TowerHolderService towerHolderService,
			GameResultBroadcaster gameResultBroadcaster,
			int levelNumber,
			int winReward,
			int perfectWinDiamondReward) : base(inputService)
		{
			_gameStatisticsService = gameStatisticsService;
			_walletService = walletService;
			_levelsProgressionService = levelsProgressionService;
			_playerDataProvider = playerDataProvider;
			_coroutinePerformer = coroutinePerformer;
			_towerHolderService = towerHolderService;
			_gameResultBroadcaster = gameResultBroadcaster;
			_levelNumber = levelNumber;
			_winReward = winReward;
			_perfectWinDiamondReward = perfectWinDiamondReward;
		}

		public override void Enter()
		{
			base.Enter();

			_gameStatisticsService.OnWinGame();
			_walletService.Add(_winReward, WalletCurrencyType.Gold);

			if (IsTowerHealthFull())
				_walletService.Add(_perfectWinDiamondReward, WalletCurrencyType.Diamond);

			_levelsProgressionService.AddLevelToCompleted(_levelNumber);
			_coroutinePerformer.StartPerform(_playerDataProvider.SaveAsync());

			_gameResultBroadcaster.InvokeWon();
		}

		public void Update(float deltaTime)
		{
		}

		private bool IsTowerHealthFull()
		{
			Entity tower = _towerHolderService.Tower;

			return tower != null && tower.CurrentHealth.Value >= tower.MaxHealth.Value;
		}
	}
}
