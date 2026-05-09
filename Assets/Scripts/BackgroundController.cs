using UnityEngine;


// NOTE: Make's the background teleport back to its original
// position making an illusion of a forever looping background:
[RequireComponent(typeof(BoxCollider))]
public class BackgroundController : MonoBehaviour
{
    Vector3 _startPos;
    float   _repeatWidth;

    void Start() 
    { 
        _startPos    = transform.position;
        _repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    void Update()
    {
        if (transform.position.x < _startPos.x - _repeatWidth)
            transform.position = _startPos;
        
    }
}
