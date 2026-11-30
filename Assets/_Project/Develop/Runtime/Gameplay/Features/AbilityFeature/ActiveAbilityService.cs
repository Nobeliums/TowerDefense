using System;
using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure.DI;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AbilityFeature
{
	public class ActiveAbilityService : IInitializable
	{
		private ActiveAbilitiesFactory _factory;

		private Dictionary<ActiveAbilityType, IActiveAbility> _activeAbilities = new();
		
		private IActiveAbility _currentActiveAbility;

		public ActiveAbilityService(ActiveAbilitiesFactory factory)
		{
			_factory = factory;
		}

		public void Initialize()
		{
			foreach (ActiveAbilityType abilityType in Enum.GetValues(typeof(ActiveAbilityType)))
			{
				_activeAbilities.Add(abilityType, _factory.Create(abilityType));
			}
		}

		public void SetCurrent(ActiveAbilityType abilityType) => _currentActiveAbility = _activeAbilities[abilityType];

		public bool TryUseCurrent(Vector3 position)
		{
			if (_currentActiveAbility == null)
				throw new InvalidOperationException($"{nameof(_currentActiveAbility)} is not set yet");

			if (_currentActiveAbility.CanUse(position) == false)
				return false;

			_currentActiveAbility.Use(position);
			return true;
		}
	}
}