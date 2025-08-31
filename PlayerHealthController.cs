using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    public static PlayerHealthController instance;//bu sayede baþka cs lar PlayerHealthController.instance diyerek oyuncunun can bilgisine kolayca ulaþabilir 
public float maxHealth;
private float currentHealth;
private void Awake()//Unity’de Awake() fonksiyonu, sahnedeki objeler aktif olmadan önce çaðrýlýr.
{
instance=this;//this fonksiyonu nesne içerisindeki deðerlere eriþim için kullanýlýr ve instance a atadýk ki cs.instance ile awake fonksiyonu sayesinde anýnda ilk olarak nesnelere eriþim için

} 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth=maxHealth;//in the start health bar is full
         UIController.instance.UpdateHealthText(currentHealth);//UI cs updatehealth fonksiyonuna ulaþ
    }
    public void TakeDamage(float damageAmount){
        currentHealth-=damageAmount;
        if(currentHealth<=0)
        {
            currentHealth=0;
           // Debug.Log("Player is dead");
           PlayerController.instance.isDead=true;
           UIController.instance.ShowDeathScreen();
           AudioManager.instance.PlaySFX(6);
        }
        else{
            AudioManager.instance.PlaySFX(7);
        }
        UIController.instance.UpdateHealthText(currentHealth);
    }
    public float Heal(float healAmaount)
    {
       currentHealth+= healAmaount;
if(currentHealth>maxHealth)
{

currentHealth=maxHealth;
}
 UIController.instance.UpdateHealthText(currentHealth);
 return currentHealth;
    }
}
