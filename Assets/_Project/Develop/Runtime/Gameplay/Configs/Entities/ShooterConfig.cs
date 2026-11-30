using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Configs.Entities
{
	[CreateAssetMenu(fileName = "ShooterConfig", menuName = "Project/Enemies/ShooterConfig")]
	public class ShooterConfig : EntityConfig
	{
		[field: SerializeField]
		public MovementConfig MovementConfig { get; private set; }

		[field: SerializeField]
		public HealthConfig HealthConfig { get; private set; }

		[field: SerializeField]
		public AttackConfig AttackConfig { get; private set; }

		[field: SerializeField, Min(0f)]
		public float ProjectileSpeed { get; private set; } = 15f;

		[field: SerializeField]
		public string ProjectilePrefabPath { get; private set; } = "Prefabs/Entities/Projectiles/Projectile";

		[field: SerializeField, Min(0f)]
		public float AttackRange { get; private set; } = 8f;
	}
}
