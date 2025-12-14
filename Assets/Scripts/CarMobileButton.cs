using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CarMobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType {Gas, Brake, SuperBrake, Left, Right, Exit, Reboot}
    public ButtonType buttonType;
    public CarControlScript car;
    [SerializeField] TMP_Text massegeForAnya;
    [SerializeField] GameObject buttons;
    bool isPressed;
    void Awake()
    {
        if(massegeForAnya != null)
            massegeForAnya.gameObject.SetActive(false);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        Apply();
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        Apply();
    }
    void Apply()
    {
        if(car == null) return;

        switch(buttonType)
        {
            case ButtonType.Gas:
                car.mobileEngine = isPressed ? 1 : 0;
                break;
            case ButtonType.Brake:
                car.mobileEngine = isPressed ? -1 : 0;
                break;
            case ButtonType.SuperBrake:
                car.mobileBrake = isPressed;
                break;
            case ButtonType.Right:
                if(isPressed)
                    car.mobileSteer = 1f;
                else if(!isPressed && car.mobileSteer > 0f)
                    car.mobileSteer = 0f;
                break;
            case ButtonType.Left:
                if(isPressed)
                    car.mobileSteer = -1f;
                else if(!isPressed && car.mobileSteer < 0f)
                    car.mobileSteer = 0f;
                    break;
            case ButtonType.Exit:
                    if(massegeForAnya == null) return;   
                    if(isPressed) 
                        StartCoroutine(MassageForAnya());
                break;
            case ButtonType.Reboot:
                if(isPressed)
                    car.reboot = isPressed;
                    break;
        }
    }
    IEnumerator MassageForAnya()
    {
        Handheld.Vibrate();
        buttons.gameObject.SetActive(false);
        massegeForAnya.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        Application.Quit();
    }
}
