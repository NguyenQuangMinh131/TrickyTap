using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    public interface IOwnerInventory
    {
        public IEquipBehavior EquipBehavior { get; }
        void AddUseItemController(IBaseUseItemController controller);
    }


    public interface IEquipBehavior
    {
        void EquipItem(SlotInventory slot);
        void UnEquipItem(SlotInventory slot);
        GameObject gameObject { get; }
    }

    [System.Serializable]
    public class Inventory
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
        public List<SlotInventory> slots = new List<SlotInventory>();

        [NonSerialized] public static System.Action<BehaviorInventoryEvent> onInventoryChangeEvent;
        public IOwnerInventory Owner { get; set; }

        public SlotInventory AddItem(BaseItem item, int quantity, IExtendData data = null)
        {
            SlotInventory slot;
            bool newSlot = false;
            var itemID = item.ID;
            var categoryItem = item.category;
            slot = slots.Find(x => x.item == itemID && x.category == categoryItem.ID && GetWeight(x) < 1);
            /*if (item is CharacterEquipmentItem)
            {
                slot = slots.Find(x => x.item == itemID && x.category == categoryItem.ID && GetWeight(x) < 1 &&
                                       x.dataExtend is { IsEquip: false } && data != null &&
                                       x.dataExtend.Ability == data.Ability);
            }*/
            var oldQuantity = 0;
            int quantityCanAdd = 0;
            if (slot == null && quantity > 0)
            {
                quantityCanAdd = item.weightInventory == 0 ? quantity : (int)(1.0f / item.weightInventory);
                slot = new SlotInventory()
                {
                    item = itemID,
                    category = categoryItem.ID,
                    quantity = quantityCanAdd,
                    dataExtend = data ?? item.Data
                };
                slot.MainInventory = this;
                slots.Add(slot);
                newSlot = true;
            }
            else if (slot != null)
            {
                quantityCanAdd = quantity < 0 || item.weightInventory == 0
                    ? quantity
                    : (int)((1.0f - GetWeight(slot)) / item.weightInventory);
                oldQuantity = slot.quantity;
                slot.quantity += quantityCanAdd;
            }

            if (slot != null)
            {
                if (newSlot && slot.quantity > 0)
                {
                    if (item && item is IEquipAble)
                    {
                        if (slot.dataExtend == null)
                        {
                            slot.dataExtend = item.Data;
                        }
                    }
                }

                if (slot.quantity <= 0)
                {
                    slots.Remove(slot);
                }


                if (oldQuantity != slot.quantity)
                {
                    onInventoryChangeEvent?.Invoke(new BehaviorInventoryEvent()
                    {
                        inventory = this,
                        previousQuantity = oldQuantity,
                        currentSlot = slot
                    });
                }
            }

            if (quantityCanAdd > 0 && quantity > quantityCanAdd)
            {
                AddItem(itemID, categoryItem, quantity - quantityCanAdd);
            }

            if (slot != null)
            {
                slot.MainInventory = this;
            }

            return slot;
        }

        public SlotInventory RemoveItem(BaseItem item, int quantity, IExtendData data = null)
        {
            return AddItem(item, -quantity, data);
        }

        public SlotInventory AddItem(string itemID, CategoryItem categoryItem, int quantity, IExtendData data = null)
        {
            var item = GameDatabase.Instance.GetItem<BaseItem>(itemID, categoryItem.ID);
            if (item)
            {
                AddItem(item, quantity, data);
            }

            return null;
        }

        public float GetWeight(SlotInventory slot)
        {
            var item = slot.GetItem();
            return item?item.weightInventory:0 * slot.quantity;
        }

        public IEnumerable<SlotInventory> GetItems<T>()
        {
            return slots.Where(x => x.GetItem() is T);
        }

        // public int GetQuantity(string itemID, string categoryItem)
        // {
        // 	return GetQuantity(itemID, CategoryCollection.Instance.GetItem(categoryItem));
        // }

        public int GetQuantity(string itemID, CategoryItem categoryItem)
        {
            var quantity = 0;
            foreach (var slot in slots)
            {
                if (slot.item != itemID || slot.category != categoryItem.ID) continue;
                quantity += slot.quantity;
            }

            return quantity;
        }

        public int GetQuantity(BaseItem item)
        {
            return GetQuantity(item.ID, item.category);
        }

        public void RemoveItem(SlotInventory slot, int quantity)
        {
            var itemConfig = slot.GetItem();
            if (Owner != null)
            {
                if (itemConfig is IEquipAble)
                {
                    for (int i = 0; i < quantity; ++i)
                    {
                        Owner.EquipBehavior.UnEquipItem(slot);
                    }
                }
            }


            var oldQuantity = slot.quantity;
            slot.quantity -= quantity;
            if (slot.quantity <= 0)
            {
                slots.Remove(slot);
            }

            onInventoryChangeEvent?.Invoke(new BehaviorInventoryEvent()
            {
                inventory = this,
                previousQuantity = oldQuantity,
                currentSlot = slot
            });
        }

        // public int GetQuantity(BaseItem item)
        // {
        // 	return GetQuantity(item.ID, item.categoryItem);
        // }
    }


    [System.Serializable]
    public class SlotInventory
    {
        public string Label => item;
        [System.NonSerialized] private Inventory mainInventory;

        private BaseItem _baseItem; //cache item for performance

        public BaseItem GetItem()
        {
            if (_baseItem == null) //item id should not be changed direct
            {
                _baseItem = GameDatabase.Instance.GetItem<BaseItem>(item, category);
            }

            return _baseItem;
        }

        public T GetItem<T>() where T : BaseItem
        {
            var itemFound = GetItem();
            return itemFound is T baseItem ? baseItem : null;
        }

        #region Editor

#if UNITY_EDITOR
        private IEnumerable TreeStatView
        {
            get
            {
                var stats = new ValueDropdownList<string>();
                foreach (var stat in GameDatabase.Instance.categories)
                {
                    stats.Add(new ValueDropdownItem<string>()
                    {
                        Text = stat.ID,
                        Value = stat.ID
                    });
                }

                return stats;
            }
        }
#endif

        #endregion

        public string item;

        [FormerlySerializedAs("cateGory")]
        [ValueDropdown("TreeStatView")]
        public string category;

        public int quantity;
        [SerializeReference] public IExtendData dataExtend;
        public bool Empty { get; set; }
        public bool Preview { get; set; }

        public Inventory MainInventory
        {
            get => mainInventory;
            set => mainInventory = value;
        }

        [NonSerialized]
        private int _mergeKeyType;

        /*public int MergeKeyType
        {
            get
            {
                if (_mergeKeyType == 0)
                {
                    _mergeKeyType = CombineCacheData.BuildKeySameType(this);
                }

                return _mergeKeyType;
            }
            set => _mergeKeyType = value;
        }
        [NonSerialized]
        private int _mergeKeySlot;
        public int MergeKeySlot
        {
            get
            {
                if (_mergeKeySlot == 0)
                {
                    _mergeKeySlot = CombineCacheData.BuildKeySameSlot(this);
                }

                return _mergeKeySlot;
            }
            set => _mergeKeySlot = value;
        }
        public RecipeMerge RecipeMerge { get; set; }*/

        public int GetRank()
        {
            if (Empty) return -1;
            if (dataExtend != null) return GameDatabase.Instance.GetItem<ItemRarity>(dataExtend.Rarity).level;
            return GetItem().rank;
        }


        [NonSerialized]
        public UnityAction OnItemValueChanged;

        public void OnItemChangeValueAction()
        {
            OnItemValueChanged?.Invoke();
        }

    }

    public interface IEquipData
    {
        bool IsEquip { get; set; }
    }
    
    public interface IExtendData : IEquipData
    {
        int IndexSlot { get; set; }
        int Level { get; set; }
        string Rarity { get; set; }
        bool IsEquip { get; set; }
        string Ability { get; set; }
        
        string WallEffect { get; set; }
        
        string ChainId  { get; set; }
        
        string Abilities { get; set; }
        
        string LevelStats {get;set;}
    }


    public struct BehaviorInventoryEvent
    {
        public Inventory inventory;
        public int previousQuantity;
        public SlotInventory currentSlot;
        public BehaviorType behaviorType;
        public IExtendData oldData;
    }


    public enum BehaviorType
    {
        Normal,
        Equip,
        UnEquip,
        Reload,
        DataChanged,
        Upgrade,
        Merge,
        LevelDown,
        DownGrade,
        QuickUpgrade
    }

    public interface IEquipAble
    {
    }


    [System.Serializable]
    public class ItemInstance : IExtendData
    {
        public int levelItem = 1;
        public int priceHistory;
        public int indexSlot;
        public string  itemAbility;
        public bool isNew = true;
        public bool isHightlight;
        public string wallEffect;
        public string chainId;
#if UNITY_EDITOR
        private IEnumerable TreeStatViewRarity
        {
            get
            {
                var stats = new ValueDropdownList<string>();
                foreach (var stat in GameDatabase.Instance.GetItems<ItemRarity>())
                {
                    stats.Add(new ValueDropdownItem<string>()
                    {
                        Text = stat.ID,
                        Value = stat.ID
                    });
                }

                return stats;
            }
        }
#endif
        [FormerlySerializedAs("rarity")]
        [ValueDropdown("TreeStatViewRarity")]
        public string rarity;

        public bool isEquip = false;
        private ItemRarity _itemRarity;

        public ItemRarity ItemRarity
        {
            get
            {
                if (_itemRarity == null)
                {
                    _itemRarity = GameDatabase.Instance.GetItem<ItemRarity>(rarity);
                }

                return _itemRarity;
            }
            set
            {
                _itemRarity = value;
            }
        }

        public int Price
        {
            get => priceHistory;
            set => priceHistory = value;
        }

        public int IndexSlot
        {
            get => indexSlot;
            set => indexSlot = value;
        }

        public int Level
        {
            get => levelItem;
            set => levelItem = value;
        }

        public string Rarity
        {
            get => rarity;
            set
            {
                rarity = value;
                ItemRarity = GameDatabase.Instance.GetItem<ItemRarity>(value);
            }
        }

        public bool IsEquip
        {
            get => isEquip;
            set => isEquip = value;
        }

        public string Ability
        {
            get => itemAbility;
            set
            {
                itemAbility = value;
                //ItemAbility = GameDatabase.Instance.GetItem<AbilityShooterItem>(value);
            }
        }

        public string WallEffect
        {
            get => wallEffect;
            set => wallEffect = value;
        }

        public string ChainId
        {
            get => chainId; 
            set => chainId = value; 
        }

        public string abilities;

        public string Abilities { get => abilities; set => abilities = value; }
        public string levelStats;
        public string LevelStats
        {
            get => levelStats;
            set => levelStats = value;
        }

    }

    public interface IMemoryLocation
    {
        void SetLocation(string location);
    }

    [System.Serializable]
    public class EquipmentSlotSaveData
    {
        public List<EquipmentSlot> slots;

        public void UpdateSlotLevel(string slotId)
        {
            if (slots == null) slots = new();
            var slot = slots.FirstOrDefault(s => s.slotID == slotId);
            if (slot == null)
            {
                slot = new EquipmentSlot()
                {
                    slotID = slotId,
                    level = 1
                };
                slots.Add(slot);
            }
            else
            {
                slot.level += 1;
            }
            
        }
    }

    [System.Serializable]
    public class EquipmentSlot
    {
        public int level;
        public string slotID;
    }

    [System.Serializable]
    public class StandeSaveData
    {
        public int level = 0;
        public string standeId;
    }
}