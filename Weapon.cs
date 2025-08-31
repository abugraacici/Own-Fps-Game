using UnityEngine;

public class Weapon : MonoBehaviour
{
	public float range;
public GameObject muzzleFlare;
public float flareDisplayTime=.1f;
public bool canAutoFire;
public float timeBetweenShots=.1f;
public int currrentAmmo=100;
public int clipSize=20;
public int remainingAmmo=300;
public int pickUpAmount;
public float damageAmount=15f;
public int sfxIndex;

}
