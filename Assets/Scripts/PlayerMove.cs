using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public GameManager gameManager;
    public AudioClip audioJump;
    public AudioClip audioAttack;
    public AudioClip audioDamaged;
    public AudioClip audioItem;
    public AudioClip audioDie;
    public AudioClip audioFinish;
    public float jumpPower = 15f;
    public float maxSpeed;
    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    CapsuleCollider2D capsuleCollider;
   
    Animator anim;
    AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();     
        anim = GetComponent<Animator>(); 
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        //jump
        if (Input.GetButtonDown("Jump") && !anim.GetBool("isJumping"))
        {
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            anim.SetBool("isJumping",true);
            audioSource.clip = audioJump;
            audioSource.Play();
        }

        // 이동 입력값 미리 받기
        float h = Input.GetAxisRaw("Horizontal");
        //Stop speed
        if (Input.GetButtonUp("Horizontal"))
        {   
            
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocity.y);   
        }
        // 2. 방향 전환 (이 부분을 수정합니다)
         // 입력값(h)이 있을 때만 방향을 체크합니다. (h가 0이면 이전 방향 유지)
        if (h != 0)
        {
        // h가 -1(왼쪽)이면 flipX = true, 1(오른쪽)이면 flipX = false
        spriteRenderer.flipX = (h == -1);
        }
        //Animation
        if(Mathf.Abs(rigid.linearVelocity.x) < 0.3)
            anim.SetBool("isWalking", false);
        else
            anim.SetBool("isWalking", true);
            // 2. 착지 체크 (이 부분을 정확하게 작성해야 합니다)
        // 캐릭터가 아래로 떨어지고 있을 때만 바닥을 체크합니다.
        if (rigid.linearVelocity.y < 0) 
        {
            // 디버그용 레이캐스트 (Scene 뷰에서 초록색 선이 바닥에 닿는지 확인)
            Debug.DrawRay(rigid.position, Vector2.down * 1.1f, Color.green);

            // 발밑으로 레이를 쏴서 "Platform" 레이어인 바닥을 감지
            RaycastHit2D landingHit = Physics2D.Raycast(rigid.position, Vector2.down, 1.1f, LayerMask.GetMask("Platform"));

            if (landingHit.collider != null) // 바닥에 닿았다면
            {
                anim.SetBool("isJumping", false); // 점프 애니메이션 종료!
            }
        }

    }
    // Update is called once per frame
    void FixedUpdate()
    {
    float h = Input.GetAxisRaw("Horizontal");

    // 1. 속도를 직접 대입하는 대신 '힘'을 줍니다. (ForceMode2D.Force 사용)
    rigid.AddForce(Vector2.right * h * 40f, ForceMode2D.Force);

    // 2. 무한정 빨라지는 것을 막기 위해 속도 제한만 걸어줍니다.
    if (rigid.linearVelocity.x > maxSpeed)
        rigid.linearVelocity = new Vector2(maxSpeed, rigid.linearVelocity.y);
    else if (rigid.linearVelocity.x < -maxSpeed)
        rigid.linearVelocity = new Vector2(-maxSpeed, rigid.linearVelocity.y);
    //Lading Platform
    // 디버그용 레이 (Scene 뷰에서 보임)
    Debug.DrawRay(rigid.position, Vector2.down * 1.1f, Color.green);

    RaycastHit2D rayHit = Physics2D.Raycast(rigid.position, Vector2.down, 1);
    if(rayHit.collider != null){
        Debug.Log(rayHit.collider.name);   
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            if(rigid.linearVelocity.y < 0 && transform.position.y > collision.transform.position.y)
            {
                OnAttack(collision.transform);
            }
            else
            OnDamaged(collision.transform.position);
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Item")
        {
            //Point
            bool isBronze = collision.gameObject.name.Contains("Bronze");
            bool isSilver= collision.gameObject.name.Contains("Silver");
            bool isGold = collision.gameObject.name.Contains("Gold");
            if(isBronze)
                gameManager.stagePoint += 50;
            else if(isSilver)
                gameManager.stagePoint += 100;
            else if(isGold)
                gameManager.stagePoint += 300;    
            //Deactive Item
            collision.gameObject.SetActive(false);

            audioSource.clip = audioItem;
            audioSource.Play();
        }
        else if(collision.gameObject.tag == "Finish")
        {
            // Next stage
            gameManager.Nextstage();

            audioSource.clip = audioFinish;
            audioSource.Play();

        }
    }
    void OnAttack(Transform enemy)
{
    gameManager.stagePoint += 100;
    // 밟았을 때 반작용으로 살짝 튕겨 오르기 (에러 방지를 위해 위로 이동)
    rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);

    // 닿은 물체에서 EnemyMove 스크립트를 찾아봅니다.
    EnemyMove enemyMove = enemy.GetComponent<EnemyMove>();

    //Sound
    audioSource.clip = audioAttack;
    audioSource.Play();

    // 몬스터가 맞을 때(null이 아닐 때)만 데미지 함수를 실행!
    if (enemyMove != null)
    {
        enemyMove.OnDamaged();
    }
}
    void OnDamaged(Vector2 targetPos)
    {
        //Health Down
        gameManager.HealthDown();
        // Change Layer
        gameObject.layer = 8;
        // View Alpha
        spriteRenderer.color = new Color(1,1,1, 0.4f);
        // Reaction Force
        int dirc = transform.position.x - targetPos.x > 0 ? 1 : -1;
        rigid.AddForce(new Vector2(dirc,1) * 7, ForceMode2D.Impulse);
        //Animation
        anim.SetTrigger("doDamaged");
        Invoke("OffDamaged",3);
        //Sound
        audioSource.clip = audioDamaged;
        audioSource.Play();
    }

    void OffDamaged()
    {
        gameObject.layer = 7;
        spriteRenderer.color = new Color(1,1,1,1);
    }
    public void Ondie()
    {
         //Sprite Alpha
        spriteRenderer.color = new Color(1,1,1, 0.4f);
        //Sprite Flip Y 
        spriteRenderer.flipY = true;
        //Colider Disable
        capsuleCollider.enabled = false;
        //Die Effect Jump
        rigid.AddForce(Vector2.up*5, ForceMode2D.Impulse);
        //Destroy

        audioSource.clip = audioDie;
        audioSource.Play();
    }
    public void VelocityZero()
    {
        rigid.linearVelocity = Vector2.zero;
    }
    void PlaySound(string action)
    {
        switch (action)
        {
            case "JUMP":
            audioSource.clip = audioJump;
            break;
        }
    }
}
