using UnityEngine;

namespace SpaceShip.Core
{

    public interface IBaseUseItemController
	{
		public IFindEffectOwner GetFindOwner();
		bool IsActive { get; set; }
		string ID { get; }
		GameObject InstanceObject { get; set; }
		BaseItem MainItem { get; set; }

		SlotInventory SlotInventory { get; set; }
		bool NeedUpdate();
		bool isComplete();
		bool isSingleton();
		void OnStart();
		void OnDestroy();
		void UpdateController();
		void RefreshData();
		IBaseUseItemController Clone();

		//void Init(IOwnerEffect owner, BaseItem mainItem, SlotInventory slot);
		bool IsSame(IBaseUseItemController controller);
	}


	public interface IFindEffectOwner
	{
		//public IOwnerEffect GetOwner();
	}

	public interface IEffectStack
	{
		bool IsCanStack();
		void DoStack(IEffectStack controller);
	}
}