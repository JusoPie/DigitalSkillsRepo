using System.Collections;
using UnityEngine;


// NOTE: This class handles the spawning of objects.
// The objects that are to be spawned are configured via 
// a list of SpawnEntries, that are customized from the inspector:
public class SpawnManager : MonoBehaviour
{
    enum SpawnType { None, Obstacle, Coin, PowerUp }

    // NOTE: The weight of the SpawnEntry dictates
    // how often it is spawned relative to 
    // the other spawned objects:
    [System.Serializable]
    struct SpawnEntry
    {
        public SpawnType  Type;
        public GameObject Prefab;
        public float      Weight;
    }

    // NOTE: The spawning location gets closer as the difficulty gets bigger:
    static readonly float _rateFloor = 0.3f, _minXOffset = 25, _initialXOffset = 35;

    [SerializeField] SpawnEntry[] _entries;
    [SerializeField] float        _rateMin = 2, _rateMax = 4;

    Vector3 _defaultSpawnPos = new (_initialXOffset, 0, 0);

    GameplayManager _gameplayManager;

    // NOTE: These are needed for the weights to
    // be used properly. The spawning logic gets balanced
    // accorind to the total objects spawned:
    float _totalWeight;
    int   _spawnCount = 0;

    int PickNextIdx()
    {
        // NOTE: This logic is a bit annoying. I think
        // could do this in place without having a loop,
        // but I'll improve this for the next version as
        // I don't have enough time to debug the changes
        // properly without having to worry it gets broken 
        // somehow when changed:
        float roll       = Random.value * _totalWeight;
        float cumulative = 0;

        var lastIdx = _entries.Length - 1;
        for (var i = 0; i < lastIdx; i++)
        {
            cumulative += _entries[i].Weight;
            if (roll < cumulative) return i;
        }

        // NOTE: Fallback to the last index:
        return lastIdx;
    }


    // NOTE: A coroutine for the spawning logic:
    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // NOTE: Generate the interval for to wait according
            // to our specifications:
            float interval = Random.Range(_rateMin, _rateMax);
            yield return new WaitForSeconds(interval);

            // NOTE: If the player has died during the wait
            // break out from the loop and terminate the coroutine:
            if (!_gameplayManager.IsPlayerAlive) break;

            // NOTE: Spawn a new object:
            var i      = PickNextIdx();
            var entry  = _entries[i];
            var prefab = entry.Prefab;

            // NOTE: Only collectibles have a variable height level:
            Vector3 pos = _defaultSpawnPos;
            if (entry.Type != SpawnType.Obstacle)
                pos = new(pos.x, Random.Range(1, 5), pos.z);
            Instantiate(prefab, pos, prefab.transform.rotation);

            // NOTE: Increment the `_spawnCount`. We increment the difficulty level
            // after every 10 spawned objects:
            _spawnCount++;
            if (_spawnCount % 10 == 0)
            {
                // NOTE: Notify the GameplayManager of the difficulty change
                // and act accordingly to the resulting difficulty:
                var  difficulty    = _gameplayManager.TriggerLevelUp();
                float reduction    = 0.15f * difficulty;
                _rateMin           = Mathf.Max(_rateFloor,  1.3f            - reduction);
                _rateMax           = Mathf.Max(_rateFloor,  3f              - reduction);
                _defaultSpawnPos.x = Mathf.Max(_minXOffset, _initialXOffset - difficulty);
            }
        }
    }

    // NOTE: Set the weights for the spawned objects:
    void Awake()
    {
        for (var i = 0; i < _entries.Length; i++) 
        {
// NOTE: I'm doing this to make testing different weights easier
// during development, but I vehemently expect these to
// be mindfully and properly set from the editor 
// for an actual build version:
#if UNITY_EDITOR || DEBUG_BUILD
            var tag = _entries[i].Prefab.tag;
            _entries[i].Type = tag switch
            {
                "Obstacle" => SpawnType.Obstacle,
                "Coin"     => SpawnType.Coin,
                "PowerUp"  => SpawnType.PowerUp,
                _          => SpawnType.None,
            };
#endif
            // NOTE: this should always fail if you forgot
            // to add either the tag or type your entry:
            Utils.Assert(
                _entries[i].Type != SpawnType.None,
                $"[ERROR] Unhandled tag: '{tag}'"
            );
            _totalWeight += _entries[i].Weight;
        }
    }

    void Start() 
    {
        // NOTE: Connect to the GameplayManager and start the coroutine:
        _gameplayManager = GameObject.Find("GameplayManager").GetComponent<GameplayManager>();
        StartCoroutine(SpawnLoop());
    }
}
