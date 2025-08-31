using UnityEngine;

public class WeaponsController : MonoBehaviour
{
public float range;
public Transform cam;
public LayerMask validLayers;
public GameObject impactEffect,damageEffect;
public GameObject muzzleFlare;
public float flareDisplayTime=.1f;
private float flareCounter;
public bool canAutoFire;
public float timeBetweenShots=.1f;
private float shotCounter;
public int currrentAmmo=100;
public int clipSize=20;
public int remainingAmmo=300;
private UIController UIcon;
public int pickUpAmount;
public float damageAmount=15f;
public Weapon[] weapons;
private int currentWeapon,previousWeapon;
private int sfxIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIcon=FindFirstObjectByType<UIController>();
      
        SetWeapon(currentWeapon);
          Reload();
    }

    // Update is called once per frame
    void Update()
    {
    if(flareCounter>0){
        flareCounter-=Time.deltaTime;
        if(flareCounter<=0){
            muzzleFlare.SetActive(false);
        }

    }    




    }
    public void Shoot(){

//    Debug.Log("i shot");
if(currrentAmmo>0){

RaycastHit hit;
if(Physics.Raycast(cam.position,cam.forward,out hit,range,validLayers)){
    Debug.Log(hit.transform.name);
    if(hit.transform.tag=="Enemy"){
        Instantiate(damageEffect,hit.point,Quaternion.identity);
        hit.transform.GetComponent<EnemyController>().TakeDamage(damageAmount);//mermi düþmaný bulursa enemycontroller classcodundaki takedamage fonksiyonunu çaðýr 
        AudioManager.instance.PlaySFX(2);
    }
    else{

    Instantiate(impactEffect,hit.point,Quaternion.identity);
    AudioManager.instance.PlaySFX(1);
    }


  
}
muzzleFlare.SetActive(true);
flareCounter=flareDisplayTime;
shotCounter=timeBetweenShots;
currrentAmmo--;
UIcon.UpdateAmmoText(currrentAmmo,remainingAmmo);
AudioManager.instance.PlaySFX(sfxIndex);
}

    }
    public void ShootHeld()
    {
        if(canAutoFire==true)
        
        {
shotCounter-=Time.deltaTime;
    if(shotCounter<=0){
        Shoot();
    }


        }
    
    }
    public void Reload(){
    Debug.Log("Reloading");
    remainingAmmo+=currrentAmmo;
    if(remainingAmmo>=clipSize){

      currrentAmmo=clipSize;
      remainingAmmo-=clipSize;
    }
    else
    {

    currrentAmmo=remainingAmmo;
    remainingAmmo=0;
    }
  UIcon.UpdateAmmoText(currrentAmmo,remainingAmmo);
    }
    public void GetAmmo(){

    //Debug.Log("Give me Ammo");
    remainingAmmo+=pickUpAmount;
    UIcon.UpdateAmmoText(currrentAmmo,remainingAmmo);
    }
    public void SetWeapon(int weaponToSet)
    {
        if(previousWeapon!=currentWeapon)
        {

         weapons[previousWeapon].currrentAmmo=currrentAmmo;
        weapons[previousWeapon].remainingAmmo=remainingAmmo;

        }
       

        range=weapons[weaponToSet].range;
        flareDisplayTime=weapons[weaponToSet].flareDisplayTime;
        canAutoFire=weapons[weaponToSet].canAutoFire;
        timeBetweenShots=weapons[weaponToSet].timeBetweenShots;
        currrentAmmo=weapons[weaponToSet].currrentAmmo;
        clipSize=weapons[weaponToSet].clipSize;
        remainingAmmo=weapons[weaponToSet].remainingAmmo;
        pickUpAmount=weapons[weaponToSet].pickUpAmount;
        damageAmount=weapons[weaponToSet].damageAmount;

        muzzleFlare=weapons[weaponToSet].muzzleFlare;
        sfxIndex=weapons[weaponToSet].sfxIndex;
        foreach(Weapon w in weapons)
        {
            w.gameObject.SetActive(false);
        }
        weapons[weaponToSet].gameObject.SetActive(true);

        UIcon.UpdateAmmoText(currrentAmmo,remainingAmmo);

        previousWeapon=currentWeapon;

    }
    public void nextWeapon(){
    currentWeapon++;
    if(currentWeapon>=weapons.Length)
    {
        currentWeapon=0;
    }
    SetWeapon(currentWeapon);

    }
    public void preWeapon(){
    
    currentWeapon--;
    if(currentWeapon<0){


    currentWeapon=weapons.Length-1;
    }

    SetWeapon(currentWeapon);
    
    }
}
