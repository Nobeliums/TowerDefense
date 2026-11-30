using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AbilityFeature
{
	public interface IActiveAbility
	{
		bool CanUse(Vector3 position);
		void Use(Vector3 position);
	}
}