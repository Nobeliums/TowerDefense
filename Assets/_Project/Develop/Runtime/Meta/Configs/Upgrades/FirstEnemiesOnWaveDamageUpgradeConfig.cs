using _Project.Develop.Runtime.Meta.Features.Upgrades;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Upgrades
{
	[CreateAssetMenu(fileName = "FirstEnemiesOnWaveDamageUpgradeConfig", menuName = "Project/Meta/Upgrades/FirstEnemiesOnWaveDamageUpgradeConfig")]
	public class FirstEnemiesOnWaveDamageUpgradeConfig : UpgradeConfig
	{
		public override UpgradeType Type => UpgradeType.FirstEnemiesOnWaveDamage;

		[field: SerializeField, Range(0f, 100f)] public float DamagePercent { get; private set; } = 30f;
		[field: SerializeField, Min(0)] public int EnemiesCount { get; private set; } = 3;
	}
}
