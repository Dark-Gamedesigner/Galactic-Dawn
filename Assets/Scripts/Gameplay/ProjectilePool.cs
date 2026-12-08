using FishNet;
using FishNet.Object;
using UnityEngine;

public class ProjectilePool : NetworkBehaviour
{
    [SerializeField]
    private NetworkObject _laserPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        InstanceFinder.NetworkManager.CacheObjects(_laserPrefab, 200, asServer:true);
    }
}
