using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    public GameObject panelToHide;
    public GameObject panelToShow;

    public void Switch()
    {
        if (panelToHide != null) panelToHide.SetActive(false);
        if (panelToShow != null) panelToShow.SetActive(true);
    }
}