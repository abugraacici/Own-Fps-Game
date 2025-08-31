using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private PlayerController player;//düşmanın main karaktere bakış açısı için değişken tanımla 
    public float moveSpeed;//inputactionreference objesi değer girebilmek için nesneyi tanımladık 
    public Rigidbody theRB;//A Rigidbody makes a game object obey physics rules – so instead of just teleporting around, it falls, bounces, or slides based on real-world physics.
    
    public float chaseRange = 15f, stopCloseRange = 4f;//düşmanların spawn olurkenki main karaktere uzaklık ölçüsü
    private float strafeAmaount;//using sideways amount
    public Animator anim;
    public Transform[] patrolPoints;//düşman karakterinin evrende erişebileceği max noktalar []==array için
    [HideInInspector]
    public int currentPatrolPoint;
    public Transform pointsholder;//pointlerin stabil kalması için değişken tanımladım
    public float pointWaitTime = 3f;
    private float waitCounter;
    private bool isDead;
    public float currentHealth=30f;
    public float startingHealth=30f;
    public float waitToDisappear=4f;
    public Transform shootPoint;
    public EnemyProjectile projectile;
    public float timeBetweenShots;
    private float shotCounter;
    public float shotDamage;
    public bool splitOnDeath;
    public float minSize=.4f;
    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();//düşmanın öncelikli main karaktere bakmasını sağla
        strafeAmaount = Random.Range(-.75f, .75f);
        pointsholder.SetParent(null);//parentten ayır pointsleri çünkü düşman karakter her döndüğünde pointslerin durması lazım ki freak out olmasın
        waitCounter = Random.Range(.75f, 1.25f) * pointWaitTime;//karakterin her bir pointte 3 sn durmasını istemediğimizden random değer alması için aralık verdim
         shotCounter=timeBetweenShots;
         currentHealth=startingHealth;
    }

    void Update()
    {

    if(isDead==true)
    {
        waitToDisappear-=Time.deltaTime;
        if(waitToDisappear<=0)
        {
            transform.localScale=Vector3.MoveTowards(transform.localScale,Vector3.zero,Time.deltaTime);
            if(transform.localScale.x==0)
            {
                Destroy(gameObject);
                if(splitOnDeath==false){
      Destroy(pointsholder.gameObject);
                }
          
            }

        }



        return;//kod bloğunu burada döndür
    }
        float yStore = theRB.linearVelocity.y;//velocity hıza sabitlik katar, y değerini sabitleyip saklıyoruz
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < chaseRange && PlayerController.instance.isDead==false)
        {
            transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));//y ekseninde sabitleyerek bakmasını sağla
            if (distance > stopCloseRange)
            {
                theRB.linearVelocity = (transform.forward + (transform.right * strafeAmaount)) * moveSpeed;//if enemy sees the main character run forward with stable speed
                anim.SetBool("moving", true);
            }
            else
            {
                theRB.linearVelocity = Vector3.zero;
                anim.SetBool("moving", false);
            }

            shotCounter-=Time.deltaTime;
            if(shotCounter<=0){

            shootPoint.LookAt(player.theCam.transform.position);
            EnemyProjectile newProjectile = Instantiate(projectile,shootPoint.position,shootPoint.rotation);
            newProjectile.damageAmount=shotDamage;
            newProjectile.transform.localScale=transform.localScale;
            shotCounter=timeBetweenShots;
            anim.SetTrigger("shooting");

            AudioManager.instance.PlaySFX(0);


            }


        }
        else
        {
            if (patrolPoints.Length > 0)
            {
                if (Vector3.Distance(transform.position,new Vector3(patrolPoints[currentPatrolPoint].position.x,transform.position.y,patrolPoints[currentPatrolPoint].position.z)) < .25f)
                {
                    waitCounter -= Time.deltaTime;
                    theRB.linearVelocity = Vector3.zero;
                    anim.SetBool("moving", false);

                    if (waitCounter <= 0)
                    {
                        currentPatrolPoint++;
                        if (currentPatrolPoint >= patrolPoints.Length)
                        {
                            currentPatrolPoint = 0;
                        }
                        waitCounter = Random.Range(.75f, 1.25f) * pointWaitTime;
                    }
                }
                else
                {
                    transform.LookAt(new Vector3(patrolPoints[currentPatrolPoint].position.x, transform.position.y, patrolPoints[currentPatrolPoint].position.z));
                    theRB.linearVelocity = transform.forward * moveSpeed;
                    anim.SetBool("moving", true);
                }
            }
            else
            {
                theRB.linearVelocity = Vector3.zero;//stop moving 
                anim.SetBool("moving", false);
            }
        }

        theRB.linearVelocity = new Vector3(theRB.linearVelocity.x, yStore, theRB.linearVelocity.z);//y eksenini geri yükle
    }
    public void TakeDamage(float damageToTake)
    {
        //Debug.Log("Enemy taking damage ");
        //Destroy(gameObject);
        currentHealth-=damageToTake;
        if(currentHealth<=0)
        {

        if(splitOnDeath==true)
        {
            if(transform.localScale.x > minSize)
            {
            
               startingHealth*=.75f;
        currentHealth=startingHealth;
        shotDamage*=.75f;
        moveSpeed*=.75f;
        GameObject clone1=Instantiate(gameObject,transform.position  +(transform.right*.5f*transform.localScale.x)  ,Quaternion.identity);
        GameObject clone2=Instantiate(gameObject,transform.position  +(-transform.right*.5f*transform.localScale.x)   ,Quaternion.identity);
        clone1.transform.localScale=transform.localScale*.75f;
        clone2.transform.localScale=transform.localScale*.75f;
            
            }


         
        }

             anim.SetTrigger("die");
        isDead=true;//bool fonksiyonu eklendi logic ifadelerin true olduğunda uygulanamması için
        theRB.linearVelocity=Vector3.zero;//karakter hareket etmesin
        theRB.isKinematic=true;//
        GetComponent<Collider>().enabled=false;//karakyer yerde vurulu olduktan sonra tekrardan vuramamızı sağlar


        }
       
    }
}
