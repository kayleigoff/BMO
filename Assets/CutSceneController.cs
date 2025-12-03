using System.Collections;
using UnityEngine;
using TMPro;

public class CutsceneController : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string fullLine;
    public float typeSpeed = 0.03f;

    void Start()
    {
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        dialogueText.text = "";

        foreach (char c in fullLine)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}
