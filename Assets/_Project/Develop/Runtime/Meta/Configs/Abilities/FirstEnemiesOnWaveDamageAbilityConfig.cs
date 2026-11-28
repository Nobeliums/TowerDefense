using _Project.Develop.Runtime.Meta.Features.Abilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Abilities
{
	[CreateAssetMenu(fileName = "FirstEnemiesOnWaveDamageAbilityConfig", menuName = "Project/Meta/Abilities/FirstEnemiesOnWaveDamageAbilityConfig")]
	public class FirstEnemiesOnWaveDamageAbilityConfig : AbilityConfig
	{
		public override AbilityType Type => AbilityType.FirstEnemiesOnWaveDamage;

		[field: SerializeField, Range(0f, 100f)] public float DamagePercent { get; private set; } = 30f;
		[field: SerializeField, Min(0)] public int EnemiesCount { get; private set; } = 3;
	}
}
