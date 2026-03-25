using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int TotalItems { get; private set; }
    public int CollectedItems { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetTotalItems(int total)
    {
        TotalItems = Mathf.Max(0, total);
        CollectedItems = 0;
        Debug.Log($"Items: 0/{TotalItems}");
    }

    public void AddCollectedItem()
    {
        CollectedItems++;
        Debug.Log($"Items: {CollectedItems}/{TotalItems}");
    }

    public bool HasAllItems()
    {
        return TotalItems > 0 && CollectedItems >= TotalItems;
    }
}