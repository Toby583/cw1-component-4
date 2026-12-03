using UnityEngine;
using TMPro;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI response;
    public GameObject ui, respond;
    public string[] lines; 
    public float textSpeed;
    private int index;
    private bool requestReponse, enableDialogue;
    void Start()
    {
        textComponent.text = string.Empty;
        ui.SetActive(false);
        respond.SetActive(false);
        enableDialogue = false;
        response.text = null;

    }

    public void Update()
    {
        respond.SetActive(requestReponse);

        if (Input.GetKeyDown(KeyCode.E) && enableDialogue == false)
        {
            StopAllCoroutines();
            textComponent.text = string.Empty;
            requestReponse = false;
            ui.SetActive(true);
            StartDialogue();

            enableDialogue = true;
            response.text = null;
        }

        if (Input.GetKeyDown(KeyCode.Q) && requestReponse)
        {
            ui.SetActive(false);
            StopAllCoroutines();
            requestReponse = false;
            enableDialogue = false;
            response.text = "Help the man find his fish!";
        }
        else if(Input.GetKeyDown(KeyCode.E) && requestReponse)
        {
            ui.SetActive(false);
            StopAllCoroutines();
            requestReponse = false;
            enableDialogue = false;
        }
    }

    void StartDialogue()
    {
        index = 0;
        if (lines != null && lines.Length > 0)
        {
            StartCoroutine(TypeLine());
        }
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        yield return new WaitForSeconds(2);
        requestReponse = true;
    }
}