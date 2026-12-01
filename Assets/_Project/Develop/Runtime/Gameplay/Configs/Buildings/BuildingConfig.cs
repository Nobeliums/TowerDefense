using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using _Project.Develop.Runtime.Meta.Features.ShopManagement;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Buildings
{
	public abstract class BuildingConfig : ScriptableObject
	{
		public abstract BuildingType Type { get; }

		[field: SerializeField] public string Name { get; private set; }
		[field: SerializeField] public Sprite Icon { get; private set; }
		[field: SerializeField] public ShopItemPrice Price { get; private set; }
	}
}
