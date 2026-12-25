using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class EventComponent : NetworkBehaviour {
    public Event EventData           { get; set; }
    public List<Event> Events        { get; set; }
    public TextMeshProUGUI TitleTMP  { get; set; }
    public TextMeshProUGUI TextTMP   { get; set; }
    public bool IsFaceDown           { get; set; } = true;
    public GameObject CardBackObject { get; set; }
    public Button NewEventButton     { get; set; }
    public Button EndEventButton     { get; set; }
    public ResourceCountsComponent ResourceCountP1 { get; set; }
    public ResourceCountsComponent ResourceCountP2 { get; set; }
    public ResourceCountsComponent ResourceCountP3 { get; set; }
    public NetworkVariable<Event> NV_Event = new();
   
     
    public void Awake() {
        ResourceCountP1 = gameObject.transform.Find("ResourceCountP1").GetComponent<ResourceCountsComponent>();
        ResourceCountP2 = gameObject.transform.Find("ResourceCountP2").GetComponent<ResourceCountsComponent>();
        ResourceCountP3 = gameObject.transform.Find("ResourceCountP3").GetComponent<ResourceCountsComponent>();
        ResourceCountP1.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT;
        ResourceCountP2.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT;
        ResourceCountP3.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT; 
    }
    
    public void Start() {
        NewEventButton = gameObject.transform.Find("NewEventButton").GetComponent<Button>();
        EndEventButton = gameObject.transform.Find("EndEventButton").GetComponent<Button>(); 
        Events = Game.BoardGameObject.GetComponent<Game>().Events;
        CardBackObject = gameObject.transform.Find("CardBack").gameObject;
        SetIsFaceDown(IsFaceDown);
        TitleTMP = gameObject.transform.Find("TitlePanel/TitleTMP").GetComponent<TextMeshProUGUI>();
        TextTMP  = gameObject.transform.Find("TextPanel/TextTMP").GetComponent<TextMeshProUGUI>();
        NewEventButton.onClick.AddListener(() => {
            if (IsHost) {
                HandleRefreshNV_Host();
            } else {
                HandleRefreshRPC();
            }
        }); 
        EndEventButton.onClick.AddListener(HandleClose); 
        return;
    }
    
    public override void OnNetworkSpawn() {
        if (!IsServer) {
            NV_Event.OnValueChanged += HandleRefreshLocal;
        }
        return;
    }
    
    public void SetIsFaceDown(bool faceDown) {
        IsFaceDown = faceDown;
        CardBackObject.SetActive(IsFaceDown);
        return;
    }
    
    public void HandleRefreshLocal(Event previous, Event current) {
        EventData = current;
        if (EventData != null) {
            TitleTMP.text = EventData.Title.ToString();
            TextTMP.text  = EventData.Text.ToString();
            SetIsFaceDown(false);
        } else {
            TitleTMP.text = "";
            TextTMP.text  = "";
            SetIsFaceDown(true);
        }
        return;    
    }
    
    public void HandleRefreshNV_Host() {
        if (EventData == null) {
            int idx = Random.Range(0, Events.Count);
            EventData = Events[idx];
        }
        NV_Event.Value = EventData;
        TitleTMP.text = EventData.Title.ToString();
        TextTMP.text  = EventData.Text.ToString();
        SetIsFaceDown(false);
        return;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]    
    public void HandleRefreshNV_RPC(Event current) {
        EventData = current;
        NV_Event.Value = EventData;
        if (EventData != null) {
            TitleTMP.text = EventData.Title.ToString();
            TextTMP.text  = EventData.Text.ToString();
            SetIsFaceDown(false);
        } else {
            TitleTMP.text = "";
            TextTMP.text  = "";
            SetIsFaceDown(true);
        }
        return;
    }
    
    public void HandleRefreshRPC() {
        if (EventData == null) {
            int idx = Random.Range(0, Events.Count);
            EventData = Events[idx];
        }
        TitleTMP.text = EventData.Title.ToString();
        TextTMP.text  = EventData.Text.ToString();
        SetIsFaceDown(false);
        HandleRefreshNV_RPC(EventData);
        return;
    } 
    
    public void HandleClose() {
        EventData = null; 
        TitleTMP.text = "";
        TextTMP.text  = "";
        SetIsFaceDown(true);
        
        if (IsHost) {
           NV_Event.Value = null; 
        } else {
            HandleRefreshNV_RPC(null);
        }
        return;    
    }
}