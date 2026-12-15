
using UnityEngine;
using TMPro;

public class ToolPickup : MonoBehaviour
{
    public static int toolCount = 0;
    public TMP_Text toolsText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null)
        {
            toolCount++;

            toolsText.text = toolCount.ToString();

            Destroy(gameObject);
        }
    }
}
