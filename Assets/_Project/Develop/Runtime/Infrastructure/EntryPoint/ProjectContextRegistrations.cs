using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Meta.Features.GameStatistics;
using _Project.Develop.Runtime.Meta.Features.LevelsProgression;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Presenters;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;
using _Project.Develop.Runtime.Utilities.DataManagment.DataRepository;
using _Project.Develop.Runtime.Utilities.DataManagment.KeysStorage;
using _Project.Develop.Runtime.Utilities.DataManagment.SaveLoadService;
using _Project.Develop.Runtime.Utilities.DataManagment.Serializers;
using _Project.Develop.Runtime.Utilities.LoadingScreen;
using _Project.Develop.Runtime.Utilities.Reactive;
using _Project.Develop.Runtime.Utilities.ResourcesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagment;
using _Project.Develop.Runtime.Utilities.TimerService;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.Infrastructure.EntryPoint
{
	public class ProjectContextRegistrations
	{
		public static void Process(DIContainer container)
		{
			container.RegistryAsSingle(CreateLoadService);
			container.RegistryAsSingle<ICoroutinePerformer>(CreateCoroutinePerformer);
			container.RegistryAsSingle(CreateConfigService);
			container.RegistryAsSingle(CreateSceneLoaderService);
			container.RegistryAsSingle(CreateLoadingScreen);
			container.RegistryAsSingle(CreateSceneSwitcherService);
			container.RegistryAsSingle(CreatePlayerDataProvider);
			container.RegistryAsSingle(CreateWalletService).NonLazy();
			container.RegistryAsSingle(CreateSaveLoadService);
			container.RegistryAsSingle(CreateGameStatisticsService).NonLazy();
			container.RegistryAsSingle(CreateLevelsProgressionService).NonLazy();
			container.RegistryAsSingle(CreateAbilityService).NonLazy();
			container.RegistryAsSingle(CreateViewFactory);
			container.RegistryAsSingle(CreateProjectPresenterFactory);
			container.RegistryAsSingle(CreateTimerServiceFactory);
		}

		private static TimerServiceFactory CreateTimerServiceFactory(DIContainer c)
			=> new TimerServiceFactory(c);

		private static ViewFactory CreateViewFactory(DIContainer c)
			=> new ViewFactory(c.Resolve<ResourceLoadService>());

		private static ProjectPresenterFactory CreateProjectPresenterFactory(DIContainer c)
		{
			return new ProjectPresenterFactory(c);
		}

		private static GameStatisticsService CreateGameStatisticsService(DIContainer c)
		{
			return new GameStatisticsService(c.Resolve<PlayerDataProvider>());
		}

		private static LevelsProgressionService CreateLevelsProgressionService(DIContainer c)
		{
			return new LevelsProgressionService(c.Resolve<PlayerDataProvider>());
		}

		private static AbilityService CreateAbilityService(DIContainer c)
		{
			return new AbilityService(
				c.Resolve<ConfigService>(),
				c.Resolve<PlayerDataProvider>());
		}

		private static WalletService CreateWalletService(DIContainer c)
		{
			Dictionary<WalletCurrencyType, ReactiveVariable<int>> currencies = new();

			foreach (WalletCurrencyType currencyType in Enum.GetValues(typeof(WalletCurrencyType)))
			{
				currencies[currencyType] = new ReactiveVariable<int>();
			}
			
			return new WalletService(
				currencies,
				c.Resolve<PlayerDataProvider>());
		}

		private static PlayerDataProvider CreatePlayerDataProvider(DIContainer c)
			=> new PlayerDataProvider(
				c.Resolve<ISaveLoadService>(),
				c.Resolve<ConfigService>());

		private static ISaveLoadService CreateSaveLoadService(DIContainer c)
		{
			string path = Application.isEditor ? Application.dataPath : Application.persistentDataPath;

			IDataRepository dataRepository = new LocalFileDataRepository(path);
			IDataKeysStorage dataKeysStorage = new MapDataKeysStorage();
			IDataSerializer serializer = new JsonDataSerializer();
			
			return new SaveLoadService(dataRepository, serializer, dataKeysStorage);

		}

		private static SceneSwitcherService CreateSceneSwitcherService(DIContainer c)
			=> new SceneSwitcherService(c);
		
		private static ResourceLoadService CreateLoadService(DIContainer c)
		{
			return new ResourceLoadService();
		}

		private static CoroutinePerformer CreateCoroutinePerformer(DIContainer c)
		{
			ResourceLoadService loadService = c.Resolve<ResourceLoadService>();
    
			CoroutinePerformer performerPrefab = loadService.Load<CoroutinePerformer>("Prefabs/Infrastructure/CoroutinePerformer");
			return Object.Instantiate(performerPrefab);
		}

		private static ConfigService CreateConfigService(DIContainer c)
		{
			ResourceLoadService loadService = c.Resolve<ResourceLoadService>();
            
			return new ConfigService(new ResourcesConfigLoader(loadService));
		}

		private static ILoadingScreen CreateLoadingScreen(DIContainer c)
		{
			ResourceLoadService loadService = c.Resolve<ResourceLoadService>();
			
			StandartLoadingScreen screen = loadService.Load<StandartLoadingScreen>("Prefabs/Infrastructure/LoadingScreen");

			return Object.Instantiate(screen);
		}

		private static SceneLoaderService CreateSceneLoaderService(DIContainer c) => new SceneLoaderService();
	}
}