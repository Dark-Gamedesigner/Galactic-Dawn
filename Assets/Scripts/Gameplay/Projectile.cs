using FishNet.Object;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    public override void OnStartClient(){
        if (IsOwner) GetComponent<Projectile>().enabled = true;
    }

    public void IgnoreCollider(){
        Collider colliderPlayer = GetComponent<Collider>();
        Collider colliderProjectile = GetComponent<Collider>();
        if (IsOwner){
            if (colliderProjectile != null && colliderPlayer != null){
                Physics.IgnoreCollision(colliderProjectile, colliderPlayer);
            }
        }
    }
}
