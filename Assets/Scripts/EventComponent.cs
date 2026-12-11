using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventComponent : MonoBehaviour {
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

    public void Start() {
        Events = Game.BoardGameObject.GetComponent<Game>().Events;
        CardBackObject = gameObject.transform.Find("CardBack").gameObject;
        SetIsFaceDown(!IsFaceDown);
        TitleTMP = gameObject.transform.Find("TitleTMP").GetComponent<TextMeshProUGUI>();
        TextTMP  = gameObject.transform.Find("TextTMP").GetComponent<TextMeshProUGUI>();
        NewEventButton = gameObject.transform.Find("NewEvenButton").GetComponent<Button>();
        NewEventButton.onClick.AddListener(HandleRefresh); 
        EndEventButton = gameObject.transform.Find("EndEvenButton").GetComponent<Button>(); 
        EndEventButton.onClick.AddListener(HandleClose); 
        ResourceCountP1 = gameObject.transform.Find("ResourceCountP1").GetComponent<ResourceCountsComponent>();
        ResourceCountP2 = gameObject.transform.Find("ResourceCountP2").GetComponent<ResourceCountsComponent>();
        ResourceCountP3 = gameObject.transform.Find("ResourceCountP3").GetComponent<ResourceCountsComponent>();
        ResourceCountP1.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT;
        ResourceCountP2.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT;
        ResourceCountP3.PrefabType = ResourceCountsComponent.PREFAB_PATH.COMMIT;
        return;
    }
    
    public void SetIsFaceDown(bool faceDown) {
        IsFaceDown = faceDown;
        CardBackObject.SetActive(!IsFaceDown);
        return;
    }
    
    public void HandleRefresh() {
        // can set before manually to have ui refresh selected event
        if (EventData == null) {
            // Get random from list for now
            int idx = Random.Range(0, Events.Count);
            EventData = Events[idx];
        }
        TitleTMP.text = EventData.Title;
        TextTMP.text  = EventData.Text;
        SetIsFaceDown(false);
        return;    
    }
    
    public void HandleClose() {
        EventData = null; 
        TitleTMP.text = "";
        TextTMP.text  = "";
        SetIsFaceDown(true);
        return;    
    }
}