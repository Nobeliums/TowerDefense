using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Heal
{
	public class HealRequest : IEntityComponent
	{
		public ReactiveEvent<float> Value;
	}

	public class HealEvent : IEntityComponent
	{
		public ReactiveEvent<float> Value;
	}

	public class CanHeal : IEntityComponent
	{
		public ICompositeCondition Value;
	}
}
