using UnityEngine;

public class AmmoPickUp : MonoBehaviour
{
   private void OnTriggerEnter(Collider other)
   {
	   if(other.tag=="Player"){
		   FindFirstObjectByType<WeaponsController>().GetAmmo();
		   Destroy(gameObject);// karakter hazneyi aldýktan sonra obje yok olsun

		   AudioManager.instance.PlaySFX(4);
	   }


   }
}
