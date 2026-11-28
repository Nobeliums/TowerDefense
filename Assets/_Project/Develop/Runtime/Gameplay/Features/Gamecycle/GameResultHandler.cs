using System;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Meta.Features.GameStatistics;
using _Project.Develop.Runtime.Meta.Features.LevelsProgression;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;

namespace _Project.Develop.Runtime.Features.Gamecycle
{
	public class GameResultHandler
	{
		private readonly GameStatisticsService _gameStatisticsService;
		private readonly PlayerDataProvider _playerDataProvider;
		private readonly ICoroutinePerformer _coroutinePerformer;
		private readonly WalletService _walletService;
		private readonly LevelsProgressionService _levelsProgressionService;
		private readonly TowerHolderService _towerHolderService;
		private readonly int _levelNumber;
		private readonly int _winReward;
		private readonly int _perfectWinDiamondReward;

		public event Action Won;
		public event Action Defeated;

		public GameResultHandler(
			GameStatisticsService gameStatisticsService,
			PlayerDataProvider playerDataProvider,
			ICoroutinePerformer coroutinePerformer,
			WalletService walletService,
			LevelsProgressionService levelsProgressionService,
			TowerHolderService towerHolderService,
			int levelNumber,
			int winReward,
			int perfectWinDiamondReward)
		{
			_gameStatisticsService = gameStatisticsService;
			_playerDataProvider = playerDataProvider;
			_coroutinePerformer = coroutinePerformer;
			_walletService = walletService;
			_levelsProgressionService = levelsProgressionService;
			_towerHolderService = towerHolderService;
			_levelNumber = levelNumber;
			_winReward = winReward;
			_perfectWinDiamondReward = perfectWinDiamondReward;
		}

		public void OnWin()
		{
			_gameStatisticsService.OnWinGame();
			_walletService.Add(_winReward, WalletCurrencyType.Gold);

			if (IsTowerHealthFull())
				_walletService.Add(_perfectWinDiamondReward, WalletCurrencyType.Diamond);

			_levelsProgressionService.AddLevelToCompleted(_levelNumber);
			_coroutinePerformer.StartPerform(_playerDataProvider.SaveAsync());

			Won?.Invoke();
		}

		public void OnDefeat()
		{
			_gameStatisticsService.OnLoseGame();
			_coroutinePerformer.StartPerform(_playerDataProvider.SaveAsync());

			Defeated?.Invoke();
		}

		private bool IsTowerHealthFull()
		{
			Entity tower = _towerHolderService.Tower;

			return tower != null && tower.CurrentHealth.Value >= tower.MaxHealth.Value;
		}
	}
}
