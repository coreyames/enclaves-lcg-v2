using UnityEngine;
using UnityEngine.UI;

public class DiscardClickMenuPanel : MonoBehaviour {
    public Button ViewContentsButton { get; set; }
    public Button ShuffleIntoDeckButton { get; set; }
    public CardStackComponent TargetDeck { get; set; }
    public void Awake() {
        ViewContentsButton = GameObject.Find("ViewContentsButton").GetComponent<Button>();
        ShuffleIntoDeckButton = GameObject.Find("ViewContentsButton").GetComponent<Button>();
        return;
    }   
}