using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Upgrades")]
    [SerializeField] private UpgradeData[] upgrades;


    //private UpgradeShopUI shop;

    //Power-Ups
    private int currSlams = 0;
    private int currSpeed = 0;


    private void Awake()
    {
        //loading upgrade level count info.
        LoadUpgradeLevels();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SaveUpgradeLevels()
    {
        foreach (var upgrade in upgrades) 
        {
            string key = "Upgrade_" + upgrade.definition.upgradeType.ToString();
            PlayerPrefs.SetInt(key, upgrade.level);
        }

        //PlayerPrefs.SetInt("SlamLevel", currSlams);
        //PlayerPrefs.SetInt("SpeedLevel", currSpeed);
        //PlayerPrefs.SetInt("SpeedLevel", 0);

        PlayerPrefs.Save();
    }

    public void LoadUpgradeLevels()
    {
        foreach (var upgrade in upgrades) 
        {
            //Using Upgrade type as a unique naming value for upgrades.
            string key = "Upgrade_" + upgrade.definition.upgradeType.ToString();

            upgrade.level = PlayerPrefs.GetInt(key, 0);
        
        }
    }
    public void DebugClearUpgradeLevels()
    {
        foreach (var upgrade in upgrades)
        {
            //Using Upgrade type as a unique naming value for upgrades.
            string key = "Upgrade_" + upgrade.definition.upgradeType.ToString();

            upgrade.level = 0;
            PlayerPrefs.SetInt(key, 0);
        }

        PlayerPrefs.Save() ;
    }

    public UpgradeData[] GetAllUpgrades()
    {
        return upgrades;
    }
    public UpgradeData GetUpgrade(UpgradeType type)
    {
        foreach (UpgradeData upgrade in upgrades)
        {
            if (upgrade.definition.upgradeType == type)
            {
                return upgrade;
            }
        }

        return null;
    }

    public int GetLevel(UpgradeType type)
    {
        UpgradeData upgrade = GetUpgrade(type);

        return upgrade != null ? upgrade.level : 0;
    }

    public int GetUpgradeCost(UpgradeType type)
    {
        UpgradeData upgrade = GetUpgrade(type);

        if (upgrade == null)
            return 0;

        return upgrade.definition.baseCost +
               (upgrade.level * upgrade.definition.costIncreasePerLevel);
    }

    public bool CanPurchase(UpgradeType type)
    {
        UpgradeData upgrade = GetUpgrade(type);

        if (upgrade == null)
            return false;

        if (upgrade.level >= upgrade.definition.maxLevel)
            return false;

        if (CoinManager.Instance == null)
            return false;

        return CoinManager.Instance.GetTotalCoins() >= GetUpgradeCost(type);
    }

    public bool PurchaseUpgrade(UpgradeType type)
    {
        UpgradeData upgrade = GetUpgrade(type);

        if (upgrade == null)
            return false;

        //If we are attempting to go past max level we return.
        if (upgrade.level >= upgrade.definition.maxLevel)
            return false;

        int cost = GetUpgradeCost(type);

        if (!CoinManager.Instance.TrySpendCoins(cost))
            return false;

        upgrade.level++;

        return true;
    }
}
