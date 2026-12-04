using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardClickMenuPanel : MonoBehaviour {
    public Button FlipButton                 { get; set; } 
    public Button RotateButton               { get; set; }
    public Button ToDiscardButton            { get; set; } 
    public Button ToTopDeckButton            { get; set; } 
    public Button ToBottomDeckButton         { get; set; }
    public Button ToDeckFromTopButton        { get; set; } 
    public TMP_InputField FromTopValueTMP    { get; set; }
    public Button ToHandButton               { get; set; }
    public CardComponent ParentCard          { get; set; }
    public CardStackComponent TargetDeck     { get; set; }
    public CardStackComponent TargetDiscard  { get; set; }
    public ViewCardStackComponent TargetHand { get; set; }
    public Game.Player CardOwner             { get; set; }      
    
    public void Awake() {
        FlipButton          = GameObject.Find("FlipButton")      .GetComponent<Button>();
        RotateButton        = GameObject.Find("RotateButton")    .GetComponent<Button>();
        ToDiscardButton     = GameObject.Find("DiscardButton")   .GetComponent<Button>();
        ToTopDeckButton     = GameObject.Find("TopDeckButton")   .GetComponent<Button>();
        ToBottomDeckButton  = GameObject.Find("BottomDeckButton").GetComponent<Button>();
        ToDeckFromTopButton = GameObject.Find("FromTopButton")   .GetComponent<Button>();
        ToHandButton        = GameObject.Find("ToHandButton")    .GetComponent<Button>();
        FromTopValueTMP     = ToDeckFromTopButton.gameObject.transform.Find("InputValue").GetComponent<TMP_InputField>();
    }
    
    public void Start() {
        if (TargetDeck == null) {
            Debug.Log("deck target missing");  
        }
        if (TargetDiscard == null) {
            Debug.Log("discard target missing");
        }
        if (CardOwner == null) {
            Debug.Log("card owner is null");    
        }
        if (ParentCard == null) {
            Debug.Log("parent card is null");
        }
        
        if (!ParentCard.IsInHand) {
            FlipButton.onClick.AddListener(() => {
                HandleFlip();
                Destroy(gameObject);
            });
            
            RotateButton.onClick.AddListener(() => {
                HandleRotate();
                Destroy(gameObject);
            });
            
            ToHandButton.onClick.AddListener(() => {
                HandleToHand();
                Destroy(gameObject);
            });
        }
        
        ToDiscardButton.onClick.AddListener(() => {
            HandleToDiscard();
            Destroy(gameObject);
        });
        
        ToTopDeckButton.onClick.AddListener(() => {
            HandleToTopDeck();
            Destroy(gameObject);
        });
        
        ToBottomDeckButton.onClick.AddListener(() => {
            HandleToBottomDeck();
            Destroy(gameObject);
        });
        
        ToDeckFromTopButton.onClick.AddListener(() => {
            HandleToDeckFromTop();  
            Destroy(gameObject);
        });
        
        return;
    }
    
    public void HandleFlip() {
        ParentCard.SetIsFaceDown(!ParentCard.IsFaceDown);
        return;
    }
    
    public void HandleRotate() {
        ParentCard.SetIsSideways(!ParentCard.IsSideways);
        return;
    }

    public void HandleToDiscard() {
        TargetDiscard.PlaceOnTop(ParentCard.CardData);
        if (ParentCard.IsInHand) {
            TargetHand.RemoveCard(ParentCard.CardData);
        }
        Destroy(ParentCard.gameObject);
        return;
    }

    public void HandleToTopDeck() {
        TargetDeck.PlaceOnTop(ParentCard.CardData);
        if (ParentCard.IsInHand) {
            TargetHand.RemoveCard(ParentCard.CardData);
        }
        Destroy(ParentCard.gameObject);
        return;
    }
    
    public void HandleToBottomDeck() {
        TargetDeck.PlaceOnBottom(ParentCard.CardData);
        if (ParentCard.IsInHand) {
            TargetHand.RemoveCard(ParentCard.CardData);
        }
        Destroy(ParentCard.gameObject);
        return;
    }
    
    public void HandleToDeckFromTop() {
        int fromTop = int.Parse(FromTopValueTMP.text.Trim());
        if (TargetDeck.Cards.Count < 1) {
            TargetDeck.PlaceOnTop(ParentCard.CardData);
        } else if (fromTop >= TargetDeck.Cards.Count) {
            TargetDeck.PlaceOnBottom(ParentCard.CardData);
        } else {
            TargetDeck.InsertCard(fromTop, ParentCard.CardData);
        }
        if (ParentCard.IsInHand) {
            TargetHand.RemoveCard(ParentCard.CardData);
        }
        Destroy(ParentCard.gameObject);
        return;
    }
    
    public void HandleToHand() {
        TargetHand.AddCard(ParentCard.CardData);
        Destroy(ParentCard.gameObject);
        return;
    }
}