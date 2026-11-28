using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Abilities
{
	public abstract class AbilityConfig : ScriptableObject
	{
		public abstract AbilityType Type { get; }

		[field: SerializeField] public string Name { get; private set; }
		[field: SerializeField, TextArea] public string Description { get; private set; }
		[field: SerializeField] public Sprite Icon { get; private set; }
		[field: SerializeField] public ShopItemPrice Price { get; private set; }
	}
}
