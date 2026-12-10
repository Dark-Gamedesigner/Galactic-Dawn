using System.Collections.Generic;
using FishNet.Object;
using GameKit.Dependencies.Utilities.ObjectPooling.Examples;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShootComponent : NetworkBehaviour
{
    [SerializeField] private NetworkObject projectilePrefab;
    public List<LayerMask> hitLayer;
    private Vector2 _direction;

    public override void OnStartClient(){
        if (IsOwner) GetComponent<ShootComponent>().enabled = true;
    }

    [ServerRpc]
    public void ExecuteShot(){
        if (hitLayer != null){
            var instantiatedPrefab = NetworkManager.GetPooledInstantiated(projectilePrefab,transform.position, Quaternion.identity,true);
            ServerManager.Spawn(instantiatedPrefab);
            

            instantiatedPrefab.GetComponent<Transform>().rotation = transform.rotation;
            instantiatedPrefab.GetComponent<Rigidbody>().AddForce(transform.up * 100, ForceMode.Impulse);
        }
        /*else if (hitLayer != null){
            var insantiatedPrefab = NetworkManager.GetPooledInstantiated(projectilePrefab, asServer: true);
            ServerManager.Spawn(insantiatedPrefab);
            insantiatedPrefab.GetComponent<Rigidbody2D>().AddForce(transform.up * 300, ForceMode2D.Force);
        }*/
    }
}