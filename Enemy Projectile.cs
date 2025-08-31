using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float moveSpeed=10f,damageAmount=20f;
    public Rigidbody theRB;
    public GameObject impactEffect,damageEffect;//inputActionReferanceses 
    public float lifeTime=5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject,lifeTime);//belirli süreden sonra projectilesýn havada kalmasýný saðlama
    }

    // Update is called once per frame
    void Update()
    {
        theRB.linearVelocity=transform.forward*moveSpeed;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player"){

        Instantiate(damageEffect,transform.position,Quaternion.identity);

       // Debug.Log("damaging player for " + damageAmount);
       PlayerHealthController.instance.TakeDamage(damageAmount);
        }
        else{
            
         Instantiate(impactEffect,transform.position,Quaternion.identity);

        }
        Destroy(gameObject);

    }




}
