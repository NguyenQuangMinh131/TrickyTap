using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	
	[CreateAssetMenu(menuName = "Game Item SO/ItemRarity",fileName = "ItemRarity.asset")]
	public class ItemRarity : SpaceShip.Core.BaseAbstractItem
	{
		public ItemRarityTier itemRarityTier;
		public int level;

		public bool CheckIsAboveRarity(ItemRarity itemRarity)
        {
			return level > itemRarity.level;
        }
	}
	
}