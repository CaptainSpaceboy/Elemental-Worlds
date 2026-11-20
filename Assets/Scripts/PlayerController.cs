using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    public static bool hasHakkero;
    private Rigidbody2D body;


    public float horizontalInput;
    public float speed;
    public float acceleration;
    public float decceleration;
    public float velPower;
    public float frictionAmount;
    public float wallFallSpeed;
    public float wallKickForce;
    public float wallJumpForce;
    public float wallJumpInputDelay;
    public float sparkForce;
    public float sparkDuration;
    public bool doubleJump;
    public bool canMove;
    public bool canSpark;
    public bool isJumping;
    public bool isWallJumping;
    public bool isSparking;
    public bool flipSpark;
    private float lastJumpTime;
    private float lastSparkTime;

    [SerializeField] private AudioSource footstep;
    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private float jumpCutForce;
    [SerializeField] private float normalGravity;
    [SerializeField] private float fallMultiplier;
    [SerializeField] private float gravityChangeThreshhold;
    [SerializeField] private float maxFallSpeed;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float jumpBufferTime;
    [SerializeField] private float cameraShakeDur;
    [SerializeField] private float cameraShakeMag;
    [SerializeField] private GameObject bulletPrefab;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    public Vector3 mouseDir;
    public GameObject mouseTracker;
    private BoxCollider2D boxCollider;
    private Animator anim;
    public CameraShake cameraShake;
    [SerializeField] private LayerMask groundLayer;

    public bool shootingEnabled;
    [SerializeField] private float shootingSpeed;
    void Start()
    {
        //grab references from object
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        cameraShake = CameraShake.instance;
        instance = this;
        canMove = true;
        CameraMove.instance.player = GetComponent<Transform>();
        print("started");
    }

    // Update is called once per frame
    void Update()
    {
        
        
        //print(isGrounded());
        horizontalInput = Input.GetAxis("Horizontal");
        if (!canMove)
        {
            horizontalInput = 0;
        }
        #region Coyote Time & Buffering
        #endregion
        #region Jump
        if (isGrounded() && !Input.GetButton("Jump"))
        {
            doubleJump = true;
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
        if (jumpBufferCounter > 0f)
        {
            
            if (coyoteTimeCounter > 0f)
            {
                body.velocity = new Vector2(body.velocity.x, 0);
                Jump();
                isJumping = true;
            }
            else if (doubleJump && !isSparking)
            {
                body.velocity = new Vector2(body.velocity.x, 0);
                Jump();
                if (!onWall())
                {
                    doubleJump = !doubleJump;
                }
            }

        }
        //print(onWall());
        #region WallJumping
        if (onWall() && !isGrounded() && Input.GetAxisRaw("Horizontal") != 0)
        {
            body.velocity = new Vector2(body.velocity.x, Mathf.Clamp(body.velocity.y, -wallFallSpeed,float.MaxValue));
            if (Input.GetButtonDown("Jump"))
            {
                
                body.velocity = Vector2.zero;
                body.AddForce(new Vector2(-Input.GetAxisRaw("Horizontal") * wallKickForce, wallJumpForce), ForceMode2D.Impulse);
                body.gravityScale = normalGravity;
                StartCoroutine("WallJumpTimer");

            }
        }
        #endregion
        #region JumpCut
        if (Input.GetButtonUp("Jump"))
        {
            coyoteTimeCounter = 0f;
            if (body.velocity.y > 0 && isJumping)
            {
                body.AddForce(Vector2.down * body.velocity.y * (1 - jumpCutForce), ForceMode2D.Impulse);
            }
        }
        #endregion


        #endregion
        #region Animation 
        anim.SetBool("run", horizontalInput != 0 && isGrounded()); //if there is horizontal input, you are running
        anim.SetBool("grounded", isGrounded());
        #endregion
        #region FlipChar
        if (horizontalInput > 0.01f && !isSparking)
        {
            transform.localScale = Vector3.one;
        }
        if (horizontalInput < -0.01f && !isSparking)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        #endregion
        #region TrackMouse
        if (!flipSpark)
        {
            mouseDir = mouseTracker.transform.position - transform.position;
        }
        else
        {
            mouseDir = transform.position - mouseTracker.transform.position;
        }
        mouseDir.Normalize();
        Debug.DrawLine(transform.position, mouseTracker.transform.position, Color.green);
        Debug.DrawLine(new Vector3(0, 0, 0), mouseDir, Color.red);
        #endregion
        #region Spark
        if (Input.GetMouseButtonDown(0) && canSpark && hasHakkero)
        {
            body.velocity = new Vector2(0, 0);
            doubleJump = true; //sparking resets double jump, can remove
            isJumping = false; //stops from jump cutting sparks
            body.AddForce(mouseDir * sparkForce, ForceMode2D.Impulse);
            StartCoroutine(cameraShake.Shake(cameraShakeDur, cameraShakeMag));
            RotateAround.instance.SparkLight();
            StartCoroutine(SparkTimer());
        }
        if ((isGrounded()) && !isSparking)
        {
            canSpark = true;
            
        }

        #endregion
        #region Shoot
        if(hasHakkero && shootingEnabled && Input.GetMouseButtonDown(1))
        {
            Debug.Log("pew");
            Vector3 shootingDir = mouseTracker.transform.position - transform.position;
            GameObject newBullet = Instantiate(bulletPrefab, RotateAround.instance.transform.position, Quaternion.identity);
            shootingDir.Normalize();
            newBullet.GetComponent<Rigidbody2D>().velocity = shootingDir * shootingSpeed;

        }
        #endregion
        #region checkInDialog
        try
        {
            if (DialogManager.instance.inDialog)
            {
                canMove = false;
                canSpark = false;
            }
            #endregion
        }
        finally { }
        }
    void FixedUpdate()
    {
        #region Run

        float targetSpeed = speed * horizontalInput;
        float speedDif = targetSpeed - body.velocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : decceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, velPower) * Mathf.Sign(speedDif);
        //spark gets stopped by this, making sure this doesn't stop momentum
        if (!isSparking && !isWallJumping)
        {
            body.AddForce(movement * Vector2.right);
        }
        #endregion

        #region Friction
        //this barely works but its ok
        if (isGrounded() && Input.GetAxisRaw("Horizontal") == 0 && !isWallJumping)
        {
            //choose the min out of velocity, or friction
            float amount = Mathf.Min(Mathf.Abs(body.velocity.x), Mathf.Abs(frictionAmount));
            //sets to movement dir
            amount *= Mathf.Sign(body.velocity.x);
            body.AddForce(Vector2.right * -amount, ForceMode2D.Impulse);
        }

        #endregion
        #region FallFaster
        if (body.velocity.y < gravityChangeThreshhold && !isSparking)
        {
            body.gravityScale = fallMultiplier;
        }
        if (body.velocity.y < maxFallSpeed)
        {
            body.velocity = new Vector2(body.velocity.x, maxFallSpeed);
        }
        #endregion
        //print(isGrounded());
        if (CompleteLevel.levelComplete)
        {
            canMove = false;
            canSpark = false;
            body.velocity = Vector2.zero;
            body.gravityScale = 0;
        }
    }
    private void Jump()
    {
        Invoke("SetJumpTrigger", 0.05f);
        jumpBufferCounter = 0f;
        body.gravityScale = normalGravity;
        body.AddForce(new Vector2(0, 10), ForceMode2D.Impulse);
        jumpSound.Play();
        CreateDust();

    }
    private void SetJumpTrigger()
    {
        anim.SetTrigger("jump");
    }
    #region Death
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Traps"))
        {
            //SpawnManager
            print("i should die here");
            LevelManager.instance.Respawn();
            Destroy(gameObject);
            
        }
    }
    #endregion
    private bool isGrounded()
    {

        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.05f, groundLayer);
        return raycastHit.collider != null;
    }
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, groundLayer);
        return raycastHit.collider != null;
    }
    private IEnumerator SparkTimer()
    {
        body.gravityScale = 0f;
        canSpark = false;
        isSparking = true;
        yield return new WaitForSeconds(sparkDuration);
        isSparking = false;
        body.gravityScale = normalGravity;
    }
    private IEnumerator WallJumpTimer()
    {
        isWallJumping = true;
        yield return new WaitForSeconds(wallJumpInputDelay);
        isWallJumping = false;
    }
    private void SetJumpingToTrue() //what was i even
    {
        
    }
    public void Footstep()
    {
        footstep.Play(0);
    }
    public void CreateDust()
    {
        dust.Play();
    }
    
}

