using _Project.Develop.Runtime.Meta.Features.Abilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Abilities
{
	[CreateAssetMenu(fileName = "NewWaveHealAbilityConfig", menuName = "Project/Meta/Abilities/NewWaveHealAbilityConfig")]
	public class NewWaveHealAbilityConfig : AbilityConfig
	{
		public override AbilityType Type => AbilityType.NewWaveHeal;

		[field: SerializeField, Range(0f, 100f)] public float HealPercent { get; private set; } = 20f;
	}
}
