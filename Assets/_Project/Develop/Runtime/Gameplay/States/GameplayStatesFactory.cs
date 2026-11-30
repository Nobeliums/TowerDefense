using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.Configs.Stages;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Gameplay.Features.StageFeature;
using _Project.Develop.Runtime.Gameplay.Infrastructure;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Features.Gamecycle;
using _Project.Develop.Runtime.Gameplay.Features.AbilityFeature;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.Input;
using _Project.Develop.Runtime.Gameplay.Configs.Levels;
using _Project.Develop.Runtime.Meta.Features.GameStatistics;
using _Project.Develop.Runtime.Meta.Features.LevelsProgression;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;

namespace _Project.Develop.Runtime.Gameplay.States
{
	public class GameplayStatesFactory
	{
		private readonly DIContainer _container;

		public GameplayStatesFactory(DIContainer container)
		{
			_container = container;
		}

		public PreparationState CreatePreparationState()
		{
			return new PreparationState(
				_container.Resolve<WaveStartRequestService>(),
			_container.Resolve<IInputService>(),
				_container.Resolve<ActiveAbilityService>());
		}

		public StageProcessState CreateStageProcessState()
		{
			return new StageProcessState(
				_container.Resolve<StageProviderService>(),
				_container.Resolve<ActiveAbilityService>(),
				_container.Resolve<IInputService>());
		}

		public WinState CreateWinState()
		{
			int levelNumber = _container.Resolve<GameplayInputArgs>().LevelNumber;
			LevelConfig levelConfig = _container.Resolve<ConfigService>().GetConfig<LevelListConfig>().GetBy(levelNumber);

			return new WinState(
				_container.Resolve<IInputService>(),
				_container.Resolve<GameStatisticsService>(),
				_container.Resolve<WalletService>(),
				_container.Resolve<LevelsProgressionService>(),
				_container.Resolve<PlayerDataProvider>(),
				_container.Resolve<ICoroutinePerformer>(),
				_container.Resolve<TowerHolderService>(),
				_container.Resolve<GameResultBroadcaster>(),
				levelNumber,
				levelConfig.WinReward,
				levelConfig.PerfectWinDiamondReward);
		}

		public GameplayStateMachine CreateCoreLoopState()
		{
			GameplayStateMachine stateMachine = new GameplayStateMachine();

			PreparationState preparationState = CreatePreparationState();
			StageProcessState stageProcessState = CreateStageProcessState();

			stateMachine.AddState(preparationState);
			stateMachine.AddState(stageProcessState);

			WaveStartRequestService waveStartRequestService = _container.Resolve<WaveStartRequestService>();
			StageProviderService stageProviderService = _container.Resolve<StageProviderService>();

			ICompositeCondition toStageProcessCondition = new CompositeCondition();
			toStageProcessCondition.AddCondition(new FuncCondition(() => waveStartRequestService.IsRequested));
			toStageProcessCondition.AddCondition(new FuncCondition(() => stageProviderService.HasNextStage));

			ICondition toPreparationCondition = new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResults.Completed);
			
			stateMachine.AddTransition(preparationState, stageProcessState, toStageProcessCondition);
			stateMachine.AddTransition(stageProcessState, preparationState, toPreparationCondition);

			return stateMachine;
		}

		public DefeatState CreateDefeatState()
		{
			return new DefeatState(
				_container.Resolve<IInputService>(),
				_container.Resolve<GameStatisticsService>(),
				_container.Resolve<PlayerDataProvider>(),
				_container.Resolve<ICoroutinePerformer>(),
				_container.Resolve<GameResultBroadcaster>());
		}

		public GameplayStateMachine CreateGameplayStateMachine(GameplayInputArgs args)
		{
			List<IDisposable> disposables = new List<IDisposable>();

			GameplayStateMachine stateMachine = new GameplayStateMachine(disposables);

			GameplayStateMachine coreLoopState = CreateCoreLoopState();
			WinState winState = CreateWinState();
			DefeatState defeatState = CreateDefeatState();

			stateMachine.AddState(coreLoopState);
			stateMachine.AddState(winState);
			stateMachine.AddState(defeatState);

			TowerHolderService towerHolderService = _container.Resolve<TowerHolderService>();

			ICondition toDefeatCondition = new FuncCondition(() =>
				towerHolderService.Tower != null && towerHolderService.Tower.IsDead.Value);

			stateMachine.AddTransition(coreLoopState, defeatState, toDefeatCondition);

			StageProviderService stageProviderService = _container.Resolve<StageProviderService>();

			ICompositeCondition toWinCondition = new CompositeCondition();
			toWinCondition.AddCondition(new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResults.Completed));
			toWinCondition.AddCondition(new FuncCondition(() => stageProviderService.HasNextStage == false));

			stateMachine.AddTransition(coreLoopState, winState, toWinCondition);

			return stateMachine;
		}
	}
}
