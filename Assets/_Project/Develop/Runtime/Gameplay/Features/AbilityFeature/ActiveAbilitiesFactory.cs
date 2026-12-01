using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using _Project.Develop.Runtime.Gameplay.Features.Explosion;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Infrastructure.DI;

namespace _Project.Develop.Runtime.Gameplay.Features.AbilityFeature
{
	public class ActiveAbilitiesFactory
	{
		private DIContainer _container;

		public ActiveAbilitiesFactory(DIContainer container)
		{
			_container = container;
		}

		public IActiveAbility Create(ActiveAbilityType abilityType)
		{
			switch (abilityType)
			{
				case ActiveAbilityType.Explosion:
					return new ExplosionAbility(_container.Resolve<ExplosionService>(),
						_container.Resolve<TowerHolderService>());
				case ActiveAbilityType.Building:
					return new BuildingAbility(_container.Resolve<BuildingService>());
				default:
					throw new System.InvalidOperationException($"Unknown active ability type {abilityType.ToString()}");
			}
		}
	}
}