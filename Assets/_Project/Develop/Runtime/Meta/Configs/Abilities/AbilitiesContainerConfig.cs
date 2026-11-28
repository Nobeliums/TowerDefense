using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Abilities
{
	[CreateAssetMenu(fileName = "AbilitiesContainerConfig", menuName = "Project/Meta/Abilities/AbilitiesContainerConfig")]
	public class AbilitiesContainerConfig : ScriptableObject
	{
		[SerializeField] private List<AbilityConfig> _abilities;

		public IReadOnlyList<AbilityConfig> Abilities => _abilities;

		public AbilityConfig GetBy(AbilityType type)
		{
			AbilityConfig config = _abilities.Find(ability => ability != null && ability.Type == type);

			if (config == null)
				throw new InvalidOperationException($"Ability config for {type} not found in {name}");

			return config;
		}
	}
}
