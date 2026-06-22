using UnityEngine;

public class TowerButton : MonoBehaviour
{
    public GameObject towerPrefab;
    public int cost;
    private TowerSlot parentSlot;

    void Start()
    {
        parentSlot = GetComponentInParent<TowerSlot>();
    }

    public void OnClick()
    {
        parentSlot.PlaceTower(towerPrefab, cost);
    }
}