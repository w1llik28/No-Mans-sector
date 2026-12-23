using UnityEngine;
namespace NoMansSector { public class TankHealth:MonoBehaviour { public float maxHealth=100; public float Current {get;private set;} void Awake()=>Current=maxHealth; public void Damage(float n){Current=Mathf.Max(0,Current-n);if(Current<=0)Destroy(gameObject);} public void Repair(float n)=>Current=Mathf.Min(maxHealth,Current+n); } }
