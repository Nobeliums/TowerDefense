using System.Collections.Generic;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Meta.Features.Wallet;

namespace _Project.Develop.Runtime.Utilities.DataManagment
{
	public class PlayerData : ISaveData
	{
		public Dictionary<WalletCurrencyType, int> WalletData;

		public int WinsCount;
		public int LoseCount;

		public List<int> CompletedLevels = new();

		public List<AbilityType> PurchasedAbilities = new();
	}
}