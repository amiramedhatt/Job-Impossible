using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_InputField input;
    [SerializeField] ChestLid chest;
    void Start()
    {
        input.gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (chest.opened || !other.CompareTag("Player")) return;
        input.gameObject.SetActive(true);
        input.text="";
        input.ActivateInputField();
    }
    void OnTriggerExit(Collider other)
    {
        if (chest.opened || !other.CompareTag("Player")) return;
        input.gameObject.SetActive(false);

    }
}
