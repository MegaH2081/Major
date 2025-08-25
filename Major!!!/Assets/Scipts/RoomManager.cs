using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using System.IO;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public static RoomManager Instance;

    void Awake()
{
    
    RoomManager[] existingManagers = FindObjectsOfType<RoomManager>();
    foreach (RoomManager manager in existingManagers)
    {
        
        if (manager != this)
        {
            Debug.Log("Destroying duplicate RoomManager: " + manager.gameObject.name);
            Destroy(manager.gameObject);
        }
    }

    
    Instance = this;
    DontDestroyOnLoad(gameObject);
}

    public override void OnEnable()
    {
        base.OnEnable();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public override void OnDisable()
    {
        base.OnDisable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (scene.buildIndex == 1)
        {
            PhotonNetwork.Instantiate(Path.Combine("PhotonPrefebs", "PlayerManager"), Vector3.zero, Quaternion.identity);
        }
    }
    

}
