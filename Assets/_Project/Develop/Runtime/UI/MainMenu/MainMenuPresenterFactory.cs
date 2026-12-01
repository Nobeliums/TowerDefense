using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Meta.Configs;
using _Project.Develop.Runtime.Meta.Configs.Upgrades;
using _Project.Develop.Runtime.Meta.Features.LevelSelection;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.UI.Core.MainMenu.UpgradesShop;
using _Project.Develop.Runtime.UI.Core.Popups;
using _Project.Develop.Runtime.UI.Presenters;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.CoroutineManagement;
using _Project.Develop.Runtime.Utilities.DataManagment.DataProvider;
using _Project.Develop.Runtime.Utilities.SceneManagment;

namespace _Project.Develop.Runtime.UI.Core.MainMenu
{
	public class MainMenuPresenterFactory
	{
		private DIContainer _container;

		public MainMenuPresenterFactory(DIContainer container)
		{
			_container = container;
		}
		
		public MainMenuPresenter CreateMainMenuPresenter(MainMenuView mainMenuView)
		{
			return new MainMenuPresenter(
				mainMenuView,  
				_container.Resolve<ProjectPresenterFactory>(),
				_container.Resolve<MainMenuPopupService>(),
				_container.Resolve<RandomLevelService>(),
				_container.Resolve<SceneSwitcherService>(),
				_container.Resolve<ICoroutinePerformer>());
		}

		public ShopItemPresenter CreateShopItemPresenter(ShopItemView view, UpgradeConfig upgrade)
		{
			return new ShopItemPresenter(
				view,
				upgrade,
				_container.Resolve<ShopService>(),
				_container.Resolve<ConfigService>().GetConfig<StartWalletViewConfig>());
		}

		public ShopPopupPresenter CreateShopPopupPresenter(ShopPopupView shopPopupView)
		{
			return new ShopPopupPresenter(
				shopPopupView,
				_container.Resolve<ICoroutinePerformer>(),
				_container.Resolve<ViewFactory>(),
				this,
				_container.Resolve<WalletService>(),
				_container.Resolve<PlayerDataProvider>(),
				_container.Resolve<ConfigService>().GetConfig<UpgradesContainerConfig>());
		}
	}
}