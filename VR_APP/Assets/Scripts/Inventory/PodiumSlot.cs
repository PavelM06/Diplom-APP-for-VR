using UnityEngine;
using UnityEngine.UI;

public class PodiumSlot : MonoBehaviour
{
    [Tooltip("Индекс слота: 0=Slot1, 1=Slot2, 2=Slot3, 3=Slot4")]
    public int slotIndex;
    public Button placeButton;

    void Start()
    {
        if (placeButton != null)
            placeButton.onClick.AddListener(() => TrophyManager.Instance.PlaceTrophy(slotIndex));
    }
}