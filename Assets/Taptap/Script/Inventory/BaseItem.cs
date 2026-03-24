using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{

    [CreateAssetMenu(menuName = "Game Item SO/Base Item",fileName = "BaseItem.asset",order = 0)]
	public class BaseItem : BaseAbstractItem
	{
		public int rank;
		public int weightInventory;
		public string itemGroup;
		public virtual IExtendData Data => new ItemInstance()
		{
			Level = 1,
		};
		
		
		[SerializeReference] [PropertyOrder(102)]
		public IBaseUseItemController[] useItemControllers = new IBaseUseItemController[0];

		#if UNITY_EDITOR
		[Button]
		private void AppendToId(string append)
		{
			ID += append;
		}
		#endif
	}
	
}