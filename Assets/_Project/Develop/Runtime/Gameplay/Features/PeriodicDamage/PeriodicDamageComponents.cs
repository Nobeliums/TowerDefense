using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.PeriodicDamage
{
	public class PeriodicDamageInitialTime : IEntityComponent
	{
		public ReactiveVariable<float> Value;
	}

	public class PeriodicDamageCurrentTime : IEntityComponent
	{
		public ReactiveVariable<float> Value;
	}

	public class PeriodicDamage : IEntityComponent
	{
		public ReactiveVariable<float> Value;
	}
}