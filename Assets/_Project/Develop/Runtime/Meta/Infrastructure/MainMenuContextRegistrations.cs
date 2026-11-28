using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Gameplay.Configs.Levels;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Features.LevelSelection;
using _Project.Develop.Runtime.Meta.Features.LevelsProgression;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using _Project.Develop.Runtime.UI.Core;
using _Project.Develop.Runtime.UI.Core.MainMenu;
using _Project.Develop.Runtime.UI.Presenters;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.ResourcesManagement;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Infrastructure
{
	public static class MainMenuContextRegistrations
	{
		public static void Process(DIContainer container)
		{
			container.RegistryAsSingle(CreateShopService);
			container.RegistryAsSingle(CreateRandomLevelService);
			container.RegistryAsSingle(CreateMainMenuCanvasRoot).NonLazy();
			container.RegistryAsSingle(CreateMainMenuPresenterFactory);
			container.RegistryAsSingle(CreateMainMenuPresenter).NonLazy();
			container.RegistryAsSingle(CreateMainMenuPopupService);
		}

		private static RandomLevelService CreateRandomLevelService(DIContainer c)
			=> new RandomLevelService(
				c.Resolve<ConfigService>().GetConfig<LevelListConfig>(),
				c.Resolve<LevelsProgressionService>());

		private static MainMenuPopupService CreateMainMenuPopupService(DIContainer c)
		{
			return new MainMenuPopupService(
				c.Resolve<ProjectPresenterFactory>(),
				c.Resolve<ViewFactory>(),
				c.Resolve<MainMenuCanvasRoot>(),
				c.Resolve<MainMenuPresenterFactory>());
		}

		private static MainMenuPresenter CreateMainMenuPresenter(DIContainer c)
		{
			MainMenuView mainMenuView = c.Resolve<ViewFactory>()
				.Create<MainMenuView>(
					ViewIds.MainMenuView,
					c.Resolve<MainMenuCanvasRoot>().HUD);
			
			return c.Resolve<MainMenuPresenterFactory>().CreateMainMenuPresenter(mainMenuView);
		}

		private static MainMenuPresenterFactory CreateMainMenuPresenterFactory(DIContainer c)
			=> new MainMenuPresenterFactory(c);

		private static MainMenuCanvasRoot CreateMainMenuCanvasRoot(DIContainer container)
		{
			ResourceLoadService resourceLoadService = container.Resolve<ResourceLoadService>();
			
			MainMenuCanvasRoot canvasRoot = resourceLoadService.Load<MainMenuCanvasRoot>("Prefabs/UI/MainMenu/MainMenuCanvasRoot");
			
			return Object.Instantiate(canvasRoot);
		}
		
		private static ShopService CreateShopService(DIContainer c)
			=> new ShopService(
				c.Resolve<WalletService>(),
				c.Resolve<AbilityService>(),
				c.Resolve<ConfigService>().GetConfig<AbilitiesContainerConfig>());
	}
}