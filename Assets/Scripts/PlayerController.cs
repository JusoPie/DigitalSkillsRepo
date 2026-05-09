using UnityEngine;
using UnityEngine.InputSystem;


// NOTE: The controller class for the Player-object:
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    // NOTE: Air controls:
    static readonly float _jmpF          = 350;
    static readonly float _jmpBufferMaxT = .3f;
    static readonly float _gRiseScale    = 1;
    static readonly float _gFallScale    = 4f;

    public bool CanDoubleJump = false;

    public Animator Anim;

    // NOTE: Various player state flags:
    [SerializeField] bool _didJump       = false;
    [SerializeField] bool _jumpHeld      = false;
    [SerializeField] bool _diedPrevFrame = false;
    [SerializeField] bool _isGrounded, _isJumping;

    [SerializeField] float _jmpBufferTimer;

    [SerializeField] GameplayManager _gameplayManager;
    [SerializeField] ParticleSystem  _explosion;
    [SerializeField] ParticleSystem  _dirtSplash;

    [SerializeField] AudioClip _jmpSound, _explosionSound, _coinSound, _powerUpSound;

    Rigidbody   _rb;
    AudioSource _audio;

    // NOTE: All of the collision logic:
    public void OnCollisionEnter(Collision collision) 
    {   
        var obj = collision.gameObject;
        switch (obj.tag)
        {
            case "Ground":
                _isGrounded = true;
                // NOTE: In case you died in the air on a previous frame
                // and hit the floor afterwards. We do not want to start
                // the emitter again:
                if (_gameplayManager.IsPlayerAlive) 
                    _dirtSplash.Play();
                break;
            case "Obstacle":
                // NOTE: This is done to prevent multiple 
                // sequential hits:
                if (_gameplayManager.IsPlayerAlive)
                {
                    // NOTE: Set flags, play animation,
                    // play audio, stop the dirt emitter,
                    // and notify the GameplayManager of the
                    // game over:
                    _diedPrevFrame                 = true;
                    _gameplayManager.IsPlayerAlive = false;
                    Anim.SetBool("Death_b",             true);
                    Anim.SetInteger("DeathType_int",    1);
                    _audio.PlayOneShot(_explosionSound, 1);
                    _explosion.Play();
                    _dirtSplash.Stop();
                    _gameplayManager.TriggerGameOver();
                }
                break;
            case "Coin":
                // NOTE: Notify GameplayManager, play audio,
                // and destroy object:
                _gameplayManager.TriggerPickupCoin();
                _audio.PlayOneShot(_coinSound, 1);
                Destroy(obj);
                break;
            case "PowerUp":
                // NOTE: Notify GameplayManager, play audio,
                // destroy object, and set the double jump on:
                _gameplayManager.SetPowerUpState(true);
                _audio.PlayOneShot(_powerUpSound, 1);
                Destroy(obj);
                CanDoubleJump = true;
                break;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        // NOTE: Disable dirt particles when detaching ground:
        if (collision.gameObject.CompareTag("Ground"))
            _dirtSplash.Stop();
    }
    public void OnJump(InputValue val)
    {
        // NOTE: Disable jumps when paused:
        if (_gameplayManager.IsPaused) return;
        if (_jumpHeld = val.isPressed)
            _jmpBufferTimer = _jmpBufferMaxT;
    }

    void Start() 
    {
       _rb    = GetComponent<Rigidbody>();
       Anim   = GetComponent<Animator>();
       _audio = GetComponent<AudioSource>();
       Anim.SetFloat("Speed_f", 1);
    }

    void Update()
    {
        // NOTE: Skip the rest of the logic if player has died:
        if (!_gameplayManager.IsPlayerAlive) return;
        var dt = Time.deltaTime;

        // NOTE: We use buffered jumps for better feel
        // so technically you don't have to be on the ground
        // at the time you pressed jump. It's enough if
        // you pressed the jump recently enough before landing:
        _isJumping = _isJumping && !_isGrounded;
        if (_jmpBufferTimer > 0f && (_isGrounded || CanDoubleJump))
        {
            _isJumping      = _didJump = true;
            _jmpBufferTimer = 0f;
            Anim.SetTrigger("Jump_trig");
            _audio.PlayOneShot(_jmpSound, 1);
            // NOTE: Only consume double jump when in air:
            if (!_isGrounded && CanDoubleJump)
            {
                // NOTE: Clears the powerup state if used:
                _gameplayManager.SetPowerUpState();
                CanDoubleJump = false;
            }
        }
        else if (_isJumping = _jumpHeld)
            // NOTE: Add just a tiny amount of upwards force if
            // the jump button is held down:
            _rb.AddForce(Vector3.up, ForceMode.Force);

        _jmpBufferTimer = Mathf.Max(_jmpBufferTimer - dt, 0);
    }

    // NOTE: Only doing the actual physics updates on FixedUpdate
    // for better and consistent performance:
    void FixedUpdate()
    {
        // NOTE: The gravity is dynamic "a'la Super Mario". When we go up
        // and keep holding the button down it's less powerful and when we're going down
        // or have released the jump the gravity gets reset to more aggressive down pull:
        _isJumping  = _rb.linearVelocity.y > 0.01;
        var gravity = _isJumping ? _gRiseScale : _gFallScale;
        _rb.AddForce(gravity * Vector3.down, ForceMode.Acceleration);
        if (_didJump || _diedPrevFrame)
        {
            _didJump = _isGrounded = _diedPrevFrame = false;
            // NOTE: The jump consists of both a small amount of linear velocity
            // and a more powerful impulse added to the rigid body:
            _rb.linearVelocity = new (_rb.linearVelocity.x, 2, _rb.linearVelocity.z);
            _rb.AddForce(_jmpF * Vector3.up, ForceMode.Impulse);
        } 
    }
}
