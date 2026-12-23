using Unity.Netcode;
using UnityEngine;

public class NetManager : MonoBehaviour {
    public NetworkManager Instance { get; set; }
    
    public void Awake()  {
        Instance = gameObject.GetComponent<NetworkManager>();
        return;
    }

    public void OnGUI() {
        GUILayout.BeginArea(new Rect(10, 700, 300, 900));
        if (!Instance.IsClient && !Instance.IsServer) {
            StartButtons();
        }
        GUILayout.EndArea();
    }
    
    private void StartButtons() {
        if (GUILayout.Button("Host")) Instance.StartHost();
        if (GUILayout.Button("Client")) Instance.StartClient();
    }
}