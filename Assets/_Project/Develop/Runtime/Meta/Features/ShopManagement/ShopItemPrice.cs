using System;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.ShopManagement
{
	[Serializable]
	public class ShopItemPrice
	{
		[field: SerializeField, Min(0)] public int Amount { get; private set; }
		[field: SerializeField] public WalletCurrencyType Currency { get; private set; }
	}
}
