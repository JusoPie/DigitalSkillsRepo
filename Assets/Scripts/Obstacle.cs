using UnityEngine;


// NOTE: This holds a static counter for
// all the active obstacles during gameplay
// so we know when to display the obstacle indicator
// in the HUD:
public class Obstacle : MonoBehaviour
{
    public static int ActiveCount = 0;

    void Awake()     => ActiveCount++;
    void OnDestroy() => ActiveCount--;
}
