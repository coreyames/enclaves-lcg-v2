using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeckClickMenuPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler {
    public Button DrawButton { get; set; }
    public Button ViewContentsButton { get; set; }
    public Button ShuffleButton { get; set; }
    public Button ToDiscardButton { get; set; }
    public Button FlipTopButton { get; set; }
    public Button DiscardShuffleButton { get; set; }
    public CardStackComponent TargetDiscard { get; set; }
    public ViewCardStackComponent TargetHand { get; set; }
    
    public void Awake() {
        DrawButton           = GameObject.Find("DrawButton").GetComponent<Button>();
        ViewContentsButton   = GameObject.Find("ContentsButton").GetComponent<Button>();
        ShuffleButton        = GameObject.Find("ShuffleButton").GetComponent<Button>();
        ToDiscardButton      = GameObject.Find("ToDiscardButton").GetComponent<Button>();
        FlipTopButton        = GameObject.Find("FlipTopButton").GetComponent<Button>();
        DiscardShuffleButton = GameObject.Find("DiscardShuffleButton").GetComponent<Button>();
    }
    
    public void Start() {
        if (TargetDiscard == null || TargetHand == null) {
            Debug.Log("discard or hand target missing");
        }
        return;
    }
    
    public void OnPointerClick(PointerEventData eventData) {
        if (eventData.pointerClick == DrawButton.gameObject) {
            HandleDraw();                
        } else if (eventData.pointerClick == ViewContentsButton.gameObject) {
            HandleViewContents();
        } else if (eventData.pointerClick == ShuffleButton.gameObject) {
            HandleShuffle();
        } else if (eventData.pointerClick == ToDiscardButton.gameObject) {
            HandleToDiscard();
        } else if (eventData.pointerClick == FlipTopButton.gameObject) {
            HandleFlipTop();
        } else if (eventData.pointerClick == DiscardShuffleButton.gameObject) {
            HandleDiscardShuffle();
        }
        
        return;
    }

    public void OnPointerDown(PointerEventData eventData) {
        return;
    }

    public void OnPointerUp(PointerEventData eventData) {
        return;
    }
    
    public void HandleDraw() {
        return;
    }
    
    public void HandleViewContents() {
        return;
    }
    
    public void HandleShuffle() {
        return;
    }
    
    public void HandleToDiscard() {
        return;    
    }
    
    public void HandleFlipTop() {
        return;
    }
    
    public void HandleDiscardShuffle() {
        return;
    }    
}