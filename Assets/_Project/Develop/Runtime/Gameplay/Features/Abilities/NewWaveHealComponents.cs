using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.Abilities
{
	public class NewWaveHeal : IEntityComponent
	{
		public ReactiveVariable<float> Value;
	}
}
