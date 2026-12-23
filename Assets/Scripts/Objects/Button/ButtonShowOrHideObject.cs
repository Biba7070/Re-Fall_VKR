using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonShowOrHideObject : MonoBehaviour
{
    public GameObject objectToShowOrHide, buttonToPress;
    public bool show, hide;
    bool isInTrigger, isButtonPressed;

    AudioManager am;
    // Start is called before the first frame update
    void Start()
    {
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        if (show == true)
        {
            objectToShowOrHide.SetActive(false);
        }
        if (hide == true)
        {
            objectToShowOrHide.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && isInTrigger == true && show == true)
        {
            objectToShowOrHide.SetActive(true);
            am.PlaySFX(am.buttonPressedInLevel);
            buttonToPress.SetActive(false);
            isButtonPressed = true;
        }

        if (Input.GetKeyDown(KeyCode.T) && isInTrigger == true && hide == true)
        {
            objectToShowOrHide.SetActive(false);
            am.PlaySFX(am.buttonPressedInLevel);
            buttonToPress.SetActive(false);
            isButtonPressed = true;
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && isButtonPressed == false)
        {
            buttonToPress.SetActive(true);
            isInTrigger = true;
        }
    }

    void OnTriggerExit(Collider collider)
    {
            buttonToPress.SetActive(false);
            isInTrigger = false;
    }
}
