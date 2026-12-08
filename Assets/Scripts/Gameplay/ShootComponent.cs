using FishNet.Object;
using UnityEngine;

public class ShootComponent : NetworkBehaviour
{
    [SerializeField] private NetworkObject projectilePrefab;
    public LayerMask hitLayer = LayerMask.GetMask("Player") | LayerMask.GetMask("Enemy");
    private Vector2 _direction;
    
    public override void OnStartClient(){
        if (IsOwner) GetComponent<ShootComponent>().enabled = true;
    }

    public void ExecuteShot(){
        if (hitLayer == LayerMask.GetMask("Enemy")){
            NetworkManager.GetPooledInstantiated(projectilePrefab, asServer: true);
            ServerManager.Spawn(projectilePrefab);
            _direction = transform.forward;
        }
        else if (hitLayer == LayerMask.GetMask("Player")){
            NetworkManager.GetPooledInstantiated(projectilePrefab, asServer:true);
            ServerManager.Spawn(projectilePrefab);
            _direction = transform.forward;
        }
    }        
}