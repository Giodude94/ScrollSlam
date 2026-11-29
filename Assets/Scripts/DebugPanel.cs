using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugPanel : MonoBehaviour
{
    [SerializeField] private UpgradeShopUI shopUI;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private CoinManager coinManager;



    public void DebugPanelClearLevels()
    {
        if (shopUI == null) return;
        if (upgradeManager == null) return;

        Debug.Log("Made it to the clear level calls.");

        upgradeManager.DebugClearUpgradeLevels();

        UpgradeData[] upgrades = upgradeManager.GetAllUpgrades();

        foreach (UpgradeData upgrade in upgrades)
        {
            Debug.Log($"{upgrade.definition.name}: Level {upgrade.level}");
        }

        shopUI.RefreshShop();
    }
}
