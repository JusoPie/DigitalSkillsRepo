using UnityEngine;


public class SubMenuPanel : MonoBehaviour
{
    GameObject _mainPanel;

    // NOTE: Open the current panel by
    // assigning the parent that the view will return to
    // when the panel is eventually closed. Closes the parent panel
    // and opens the current one by setting the active-state:
    public void Open(GameObject parent)
    {
        _mainPanel = parent;
        _mainPanel.SetActive(false);
        gameObject.SetActive(true);
    }

    // NOTE: Close the current panel by setting the
    // panel inactive and setting the parent panel active
    // and cleaning up the reference to the parent panel:
    public void Close()
    {
        gameObject.SetActive(false);
        _mainPanel.SetActive(true);
        _mainPanel = null;
    }
}
