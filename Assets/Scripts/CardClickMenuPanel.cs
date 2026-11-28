using UnityEngine;
using UnityEngine.UI;

public class CardClickMenuPanel : MonoBehaviour {
    public Button FlipButton { get; set; } 
    public Button RotateButton { get; set; }
    public Button ToDiscardButton { get; set; } 
    public Button ToTopDeckButton { get; set; } 
    public Button ToBottomDeckButton { get; set; }
    public Button ToDeckFromTopButton { get; set; } 
    public Button ToHandButton { get; set; }
    public CardStackComponent TargetDeck;
    public CardStackComponent TargetDiscard;      
    
    public void Awake() {
        FlipButton = GameObject.Find("FlipButton").GetComponent<Button>();
        RotateButton = GameObject.Find("RotateButton").GetComponent<Button>();
        ToDiscardButton = GameObject.Find("DiscardButton").GetComponent<Button>();
        ToTopDeckButton = GameObject.Find("TopDeckButton").GetComponent<Button>();
        ToDeckFromTopButton = GameObject.Find("FromTopButton").GetComponent<Button>();
        ToHandButton = GameObject.Find("FlipButton").GetComponent<Button>();
    }
    
    public void Start() {
        if (TargetDeck == null || TargetDiscard == null) {
            Debug.Log("deck or discard target missing");  
        } 
        return;
    }
}