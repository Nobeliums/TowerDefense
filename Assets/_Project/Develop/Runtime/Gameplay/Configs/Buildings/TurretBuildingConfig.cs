using _Project.Develop.Runtime.Gameplay.Features.Buildings;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Buildings
{
	[CreateAssetMenu(fileName = "TurretBuildingConfig", menuName = "Project/Gameplay/Buildings/TurretBuildingConfig")]
	public class TurretBuildingConfig : BuildingConfig
	{
		public override BuildingType Type => BuildingType.Turret;

		[field: SerializeField, Min(0f)] public float Damage { get; private set; } = 10f;
		[field: SerializeField, Min(0f)] public float ProjectileSpeed { get; private set; } = 15f;
		[field: SerializeField] public string ProjectilePrefabPath { get; private set; } = "Prefabs/Entities/Projectiles/Projectile";
		[field: SerializeField, Min(0f)] public float RotationSpeed { get; private set; } = 360f;
		[field: SerializeField, Min(0f)] public float AttackProcessTime { get; private set; } = 0.5f;
		[field: SerializeField, Min(0f)] public float AttackDelayTime { get; private set; } = 0.2f;
		[field: SerializeField, Min(0f)] public float AttackCooldownTime { get; private set; } = 1f;

		private void OnValidate()
		{
			if (AttackDelayTime > AttackProcessTime)
				AttackDelayTime = AttackProcessTime;
		}
	}
}
