using UnityEngine;
using TMPro;
using System.Collections;
public class OpenChest : MonoBehaviour
{
    [SerializeField] TMP_InputField input;
    [SerializeField] string correctCode = "012";
    [SerializeField] ChestLid chest;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip wrongCode;
    [SerializeField] AudioClip rightCode;

    [Header("End Screen")]
    [SerializeField] EndScreen endScreen;
    [SerializeField] float endScreenDelay = 4f;

    void Start()
    {
        input.characterLimit = 3;
        input.contentType = TMP_InputField.ContentType.IntegerNumber;
        input.onValueChanged.AddListener(OnChanged);
    }

    void OnChanged(string value)
    {
        if (value.Length < 3) return;

        if (value == correctCode)
        {
            audioSource.PlayOneShot(rightCode);
            chest.Open();
            input.gameObject.SetActive(false);
            StartCoroutine(ShowEndScreen());
        }
        else
        {
            audioSource.PlayOneShot(wrongCode);
            input.text = "";
            input.ActivateInputField();
        }
    }
    IEnumerator ShowEndScreen()
{
    yield return new WaitForSeconds(endScreenDelay);
    endScreen.Show();
}
}