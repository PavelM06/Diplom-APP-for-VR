using UnityEngine;

public class VRSidingDoors : MonoBehaviour
{
    [Header("Двери")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;

    [Header("Настройки")]
    [SerializeField] private float openDistance = 1.5f;   // Насколько широко разъезжаются
    [SerializeField] private float speed = 4f;            // Скорость открытия/закрытия
    [SerializeField] public bool isOpen = false;         // Текущее состояние

    // Запоминаем позиции
    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;
    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    private void Start()
    {
        if (leftDoor == null || rightDoor == null)
        {
            Debug.LogError("[VRSidingDoors] ? Не назначены ссылки на двери!");
            return;
        }

        // Запоминаем закрытые позиции (локальные относительно родителя)
        leftClosedPos = leftDoor.localPosition;
        rightClosedPos = rightDoor.localPosition;

        // Вычисляем открытые позиции (сдвиг по локальной оси X)
        leftOpenPos = leftClosedPos + Vector3.left * openDistance;
        rightOpenPos = rightClosedPos + Vector3.right * openDistance;
    }

    private void Update()
    {
        // Целевые позиции
        Vector3 targetLeft = isOpen ? leftOpenPos : leftClosedPos;
        Vector3 targetRight = isOpen ? rightOpenPos : rightClosedPos;

        // Плавное движение (Lerp работает как демпфер)
        leftDoor.localPosition = Vector3.Lerp(leftDoor.localPosition, targetLeft, Time.deltaTime * speed);
        rightDoor.localPosition = Vector3.Lerp(rightDoor.localPosition, targetRight, Time.deltaTime * speed);
    }

    /// <summary> Переключает состояние дверей (открыть/закрыть) </summary>
    public void ToggleDoors()
    {
        isOpen = !isOpen;
        Debug.Log(isOpen ? "?? Двери открываются" : "?? Двери закрываются");
    }
}