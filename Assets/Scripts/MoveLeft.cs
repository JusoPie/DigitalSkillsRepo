using System.Xml;
using UnityEngine;


// NOTE: Move's the gameobject left when the player is alive.
// Destroys the object if it is not the background
// when it gets past specific left boundary:
public class MoveLeft : MonoBehaviour
{
    static readonly float _leftBound = -15;
    GameplayManager _gameplayManager;

    void Start() => 
        _gameplayManager 
            = GameObject.Find("GameplayManager")
                        .GetComponent<GameplayManager>();

    void Update()
    {
        if (_gameplayManager.IsPlayerAlive)
            transform.position += _gameplayManager.Speed * Time.deltaTime * Vector3.left;
        if (!gameObject.CompareTag("Background") && transform.position.x < _leftBound)
            Destroy(gameObject);
    }
}
