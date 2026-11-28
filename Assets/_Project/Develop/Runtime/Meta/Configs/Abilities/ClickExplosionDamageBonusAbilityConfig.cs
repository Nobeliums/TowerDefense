using _Project.Develop.Runtime.Meta.Features.Abilities;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Abilities
{
	[CreateAssetMenu(fileName = "ClickExplosionDamageBonusAbilityConfig", menuName = "Project/Meta/Abilities/ClickExplosionDamageBonusAbilityConfig")]
	public class ClickExplosionDamageBonusAbilityConfig : AbilityConfig
	{
		public override AbilityType Type => AbilityType.ClickExplosionDamageBonus;

		[field: SerializeField, Min(0f)] public float BonusPercent { get; private set; } = 25f;
	}
}
