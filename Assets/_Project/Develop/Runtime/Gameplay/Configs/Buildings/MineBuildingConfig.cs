using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Buildings
{
	[CreateAssetMenu(fileName = "MineBuildingConfig", menuName = "Project/Gameplay/Buildings/MineBuildingConfig")]
	public class MineBuildingConfig : BuildingConfig
	{
		public override BuildingType Type => BuildingType.Mine;

		[field: SerializeField, Min(0f)] public float TriggerDistance { get; private set; }
		[field: SerializeField] public ExplosionConfig ExplosionConfig { get; private set; }
	}
}
