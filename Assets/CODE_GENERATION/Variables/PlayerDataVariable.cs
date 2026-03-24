using System;
using System.Collections;
using System.Linq;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.Core;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class PlayerDataEvent : UnityEvent<PlayerData>
    {
    }

    [CreateAssetMenu(
        fileName = "PlayerDataVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "DataSO/PlayerData",
        order = 120)]
    public class PlayerDataVariable : BaseVariable<PlayerData, PlayerDataEvent>
    //public class PlayerDataVariable : ScriptableObject
    {
        public LongVariable gemVariable;
        public LongVariable coinVariable;
        public IntVariable energyVariable;
        public LongVariable goblinGoldVariable;
        public IntVariable missionPointVariable;
        public LongVariable firstTimeLogin;
        public GameEvent eventChangeEnergy; //HomeView
        public GameEvent eventChangeExp;


        public void ClearSaveGame()
        {
            //if (GameServiceManager.Instance != null) GameServiceManager.Instance.isResumeGame = false;
            Value.saveLevelData = null;
            Raise();
        }

        public void SaveBattleData(SaveLevelData saveLevelData)
        {
            Value.saveLevelData = (SaveLevelData)SerializationUtility.CreateCopy(saveLevelData);
            Raise();
        }


        public static bool allowSave = true;

        public override void Raise()
        {
            if (!allowSave) return;
            LoadVariableValue();
            base.Raise();
        }

        [Button]
        public void SaveIfDirty()
        {
            if (isDirty)
            {
                Raise();
                isDirty = false;
            }
        }

        private bool isDirty;

        public bool IsDirty
        {
            get { return isDirty; }
            set { isDirty = value; }
        }

        public void MarkDirty()
        {
            isDirty = true;
        }

        public SaveLevelData LoadBattleData()
        {
            return (SaveLevelData)SerializationUtility.CreateCopy(Value.saveLevelData);
        }

        private void OnEnable()
        {
           
            LoadVariableValue();
        }

        private void OnDisable()
        {
            
        }

        private void LoadVariableValue()
        {
            if (coinVariable != null)
            {
                coinVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.goldItem);
            }
            
            if (goblinGoldVariable != null)
            {
                goblinGoldVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.goblinGoldItem);
            }

            if (gemVariable != null)
            {
                gemVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.gemItem);
            }

            if (energyVariable != null)
            {
                energyVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.energyItem);
            }

            if (missionPointVariable != null)
            {
                missionPointVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.missionPoint);
            }
        }
        private void OnInventoryChanged(BehaviorInventoryEvent info)
        {
            if (info.inventory == Value.Inventory)
            {
                var curItem = info.currentSlot.GetItem();
                var id = curItem?.ID;
                if (id == GameDatabase.Instance.energyItem.ID)
                {
                    energyVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.energyItem);
                    //Debug.Log($"Change Energy {info.currentSlot.quantity - info.previousQuantity}");
                    //Value.SaveInfoEnergy.UpdateInfo(info.previousQuantity, energyVariable.Value - info.previousQuantity);
                    eventChangeEnergy?.Raise();
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.goldItem)
                {
                    // var dif = info.currentSlot.quantity - info.previousQuantity;
                    // if (dif > 0)
                    // {
                    //     Value.coinEarn += dif;
                    // }else if (dif < 0)
                    // {
                    //     Value.coinSpent -= dif;
                    // }
                    coinVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.goldItem);
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.gemItem)
                {
                    gemVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.gemItem);
                    long changeValue = 0;
                    long replaceValue = gemVariable.Value;
                    if (info.previousQuantity > gemVariable.Value)
                    {
                        changeValue = info.previousQuantity - gemVariable.Value;
                        replaceValue = 0;
                    }
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.missionPoint)
                {
                    missionPointVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.missionPoint);
                }
                else if (info.currentSlot.GetItem() == GameDatabase.instance.expItem)
                {
                    eventChangeExp?.Raise();
                }else if (info.currentSlot.GetItem() == GameDatabase.instance.goblinGoldItem)
                {
                    goblinGoldVariable.Value = Value.Inventory.GetQuantity(GameDatabase.Instance.goblinGoldItem);
                }
            }
        }

        public long AddCoin(int amount)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.goldItem, amount);
            IsDirty = true;
            return coinVariable.Value;
        }

        public long AddGem(int amount)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.gemItem, amount);
            IsDirty = true;
            return gemVariable.Value;
        }

        public long AddEnergy(int amountEnergy)
        {
            Value.Inventory.AddItem(GameDatabase.Instance.energyItem, amountEnergy);
            return energyVariable.Value;
        }

#if UNITY_EDITOR
        [Button]
        public void ResetGoldShop()
        {
            //Value.DataResetGoldShop.SetLastTime();
        }

        [Button]
        public void LevelUp()
        {
        }
#endif
    }
}