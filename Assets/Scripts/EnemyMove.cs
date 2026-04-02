using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer spriteRenderer;
    CapsuleCollider2D capsulecollider;
    public int nextMove;
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer =  GetComponent<SpriteRenderer>();
        capsulecollider = GetComponent<CapsuleCollider2D>();
        Invoke("Think", 5);
    }

    // Update is called once per frame
    void FixedUpdate()
    {   //Move
        rigid.linearVelocity = new Vector2( nextMove, rigid.linearVelocity.y);
        //Platform Check
        Vector2 frontVec = new Vector2(rigid.position.x + nextMove*0.3f, rigid.position.y);
        Debug.DrawRay(frontVec, Vector3.down, new Color(0,1,0));
        RaycastHit2D rayhit = Physics2D.Raycast(frontVec,Vector3.down,1,LayerMask.GetMask("Platform"));
        if(rayhit.collider == null)
        {
          Turn();
        }
    }
    //재귀함수
    void Think()
    {
        nextMove = Random.Range(-1, 2);

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", 5);
        //Sprite Animation
        anim.SetInteger("WalkSpeed",nextMove);
        // Flip Sprite
        if(nextMove != 0)
        spriteRenderer.flipX = nextMove == 1;
    }
    void Turn()
    {
        nextMove *= -1;
        spriteRenderer.flipX = nextMove == 1;
        CancelInvoke();
        Invoke("Think", 5);
    }
    public void OnDamaged()
    {
        //Sprite Alpha
        spriteRenderer.color = new Color(1,1,1, 0.4f);
        //Sprite Flip Y 
        spriteRenderer.flipY = true;
        //Colider Disable
        capsulecollider.enabled = false;
        //Die Effect Jump
        rigid.AddForce(Vector2.up*5, ForceMode2D.Impulse);
        //Destroy
        Invoke("DeActive",5); 
    }
    void DeActive()
    {
        gameObject.SetActive(false);
    }
}