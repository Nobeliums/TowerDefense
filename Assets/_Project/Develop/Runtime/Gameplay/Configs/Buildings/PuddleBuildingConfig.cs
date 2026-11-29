using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Buildings
{
	[CreateAssetMenu(fileName = "PuddleBuildingConfig", menuName = "Project/Gameplay/Buildings/PuddleBuildingConfig")]
	public class PuddleBuildingConfig : BuildingConfig
	{
		public override BuildingType Type =>  BuildingType.Puddle;
		
		[field: SerializeField, Min(0f)] public float PeriodicDamageInitialTime { get; private set; }
		[field: SerializeField, Min(0f)] public float PeriodicDamage { get; private set; }
	}
}