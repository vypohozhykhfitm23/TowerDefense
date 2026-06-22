using UnityEngine;
using System.Collections.Generic;

public class TowerSlotManager : MonoBehaviour
{
    public static TowerSlotManager Instance;

    private List<TowerSlot> allSlots = new List<TowerSlot>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterSlot(TowerSlot slot)
    {
        allSlots.Add(slot);
    }

    public void CloseAllPanels()
    {
        foreach (TowerSlot slot in allSlots)
            slot.ClosePanel();
    }
}