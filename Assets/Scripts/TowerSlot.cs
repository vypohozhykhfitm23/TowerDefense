using UnityEngine;
using UnityEngine.EventSystems;

public class TowerSlot : MonoBehaviour, IPointerClickHandler
{
    public GameObject towerSelectionUI;
    private bool isOccupied = false;

    void Start()
    {
        TowerSlotManager.Instance.RegisterSlot(this);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isOccupied || GameManager.Instance.isGameOver) return;

        TowerSlotManager.Instance.CloseAllPanels();
        towerSelectionUI.SetActive(true);
    }

    public void PlaceTower(GameObject towerPrefab, int cost)
    {
        if (isOccupied) return;

        if (GameManager.Instance.SpendMoney(cost))
        {
            Instantiate(towerPrefab, transform.position, Quaternion.identity);
            isOccupied = true;
            towerSelectionUI.SetActive(false);
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    public void ClosePanel()
    {
        towerSelectionUI.SetActive(false);
    }
}