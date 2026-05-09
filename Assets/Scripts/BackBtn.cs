using UnityEngine;
using UnityEngine.UI;


// NOTE: A reusable back button logic
// that attaches to the panel which it will close.
// For more about closing logic, see `SubMenuPanel`:
[RequireComponent(typeof(Button))]
public class BackBtn : MonoBehaviour
{
    SubMenuPanel _panel;
    void Awake()
    { 
        Utils.Assert(
            transform.parent != null, 
            $"[ERROR]: {gameObject.name}: has no panel."
        );
        _panel = transform.parent.GetComponentInParent<SubMenuPanel>();
        Utils.Assert(
            _panel != null, 
            $"[ERROR]: {gameObject.name}: has no SubMenuPanel as a parent."
        );
        GetComponent<Button>().onClick.AddListener(_panel.Close);
    }

}
