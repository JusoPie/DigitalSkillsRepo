using UnityEngine;


// NOTE: Just a simple rotator for the Collectible items:
public class Collectible : MonoBehaviour
{
    static readonly float _rotSpeed = 90f;

    [SerializeField] float _floatTimer, _scaleTimer;

    void Update() =>
        transform.Rotate(_rotSpeed * Time.deltaTime * new Vector3(0, 1, 0), Space.Self);
}

