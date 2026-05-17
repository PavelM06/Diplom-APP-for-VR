using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TypingArea : MonoBehaviour
{
    [SerializeField] private GameObject leftController;
    [SerializeField] private GameObject rightController;
    [SerializeField] private GameObject leftTypingHand;
    [SerializeField] private GameObject rightTypingHand;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[TypingArea] ENTER: {other.name} | Parent: {other.transform.parent?.name}");
        HandleHand(other, true);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"[TypingArea] EXIT: {other.name}");
        HandleHand(other, false);
    }

    private void HandleHand(Collider other, bool activate)
    {
        GameObject handObj = other.GetComponentInParent<XRBaseController>()?.gameObject
                             ?? other.transform.parent?.gameObject;

        if (handObj == null)
        {
            Debug.LogWarning("[TypingArea] XRController ÌÂ Ì‡È‰ÂÌ!");
            return;
        }

        if (handObj == leftController)
        {
            Debug.Log("[TypingArea] À≈¬¿ﬂ –” ¿ ¿ “»¬»–Œ¬¿Õ¿");
            if (leftTypingHand != null) leftTypingHand.SetActive(activate);
        }
        else if (handObj == rightController)
        {
            Debug.Log("[TypingArea] œ–¿¬¿ﬂ –” ¿ ¿ “»¬»–Œ¬¿Õ¿");
            if (rightTypingHand != null) rightTypingHand.SetActive(activate);
        }
    }
}