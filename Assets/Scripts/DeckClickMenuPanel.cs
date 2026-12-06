using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeckClickMenuPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
    public Button DrawButton                 { get; set; }
    public TMP_InputField DrawValueTMP       { get; set; }
    public Button ViewContentsButton         { get; set; }
    public Button ShuffleButton              { get; set; }
    public Button ToDiscardButton            { get; set; }
    public TMP_InputField DiscardValueTMP    { get; set; }
    public Button FlipTopButton              { get; set; }
    public Button DiscardShuffleButton       { get; set; }
    public Button TopToBoardButton           { get; set; }
    public CardStackComponent TargetDiscard  { get; set; }
    public ViewCardStackComponent TargetHand { get; set; }
    public CardStackComponent ParentDeck     { get; set; }
    public Game.Player Player                { get; set; }
    private GameObject ViewCardStackPrefab   { get; set; }
    
    public void Awake() {
        DrawButton           = GameObject.Find("DrawButton").GetComponent<Button>();
        ViewContentsButton   = GameObject.Find("ContentsButton").GetComponent<Button>();
        ShuffleButton        = GameObject.Find("ShuffleButton").GetComponent<Button>();
        ToDiscardButton      = GameObject.Find("ToDiscardButton").GetComponent<Button>();
        FlipTopButton        = GameObject.Find("FlipTopButton").GetComponent<Button>();
        DiscardShuffleButton = GameObject.Find("DiscardShuffleButton").GetComponent<Button>();
        TopToBoardButton     = GameObject.Find("TopToBoardButton").GetComponent<Button>();
        DrawValueTMP         = DrawButton.gameObject.transform.Find("InputValue").GetComponent<TMP_InputField>();
        DiscardValueTMP      = ToDiscardButton.gameObject.transform.Find("InputValue").GetComponent<TMP_InputField>();
        ViewCardStackPrefab  = Game.BoardGameObject.GetComponent<Game>().ViewCardStackPrefab;
    }
    
    public void Start() {
        if (TargetDiscard == null ) {
            Debug.Log("discard target missing");   
        } else if (TargetHand == null) {
            Debug.Log("hand target missing");
        } else if (ParentDeck == null) {
            Debug.Log("parent deck reference missing");
        }
        
        Player = Game.BoardGameObject.GetComponent<Game>().FindPlayerFromStack(ParentDeck);
        
        DrawButton.onClick.AddListener(() => {
            HandleDraw();
            Destroy(gameObject);
        });
        ViewContentsButton.onClick.AddListener(() => {
            HandleViewContents();
            Destroy(gameObject);
        });
        ShuffleButton.onClick.AddListener(() => {
            HandleShuffle();
            Destroy(gameObject);
        });
        ToDiscardButton.onClick.AddListener(() => {
            HandleToDiscard();
            Destroy(gameObject);
        });
        FlipTopButton.onClick.AddListener(() => {
            HandleFlipTop();
            Destroy(gameObject);
        });
        DiscardShuffleButton.onClick.AddListener(() => {
            HandleShuffleWithDiscard();
            Destroy(gameObject);
        });
        TopToBoardButton.onClick.AddListener(() => {
            HandleTopCardToBoard();
            Destroy(gameObject);
        });
        return;
    }
    
    public void OnPointerDown(PointerEventData eventData) {
        // placeholder impl to enable pointerclick
        return;
    }

    public void OnPointerUp(PointerEventData eventData) {
        // placeholder impl to enable pointerclick
        return;
    }
    
    public class HandleDrawEventData : PointerEventData {
        public int DrawCount { get; set; } = 0; 
        public HandleDrawEventData(EventSystem eventSystem) : base(eventSystem) {}
    }
    
    public void HandleDraw() {
        int drawCount =  int.Parse(DrawValueTMP.text.Trim());
        HandleDrawEventData eventData = new(null)
        {
            button = PointerEventData.InputButton.Left,
            clickCount = 2
        
        };
        if (drawCount > 0) {
            eventData.DrawCount = drawCount;
        }
        ParentDeck.OnPointerClick(eventData);
        return;
    }
    
    public void HandleViewContents() {
        if (!ParentDeck.StackViewIsOpen) {
            GameObject viewStackObject = Instantiate(ViewCardStackPrefab);
            viewStackObject.transform.SetParent(Game.BoardGameObject.transform);
            viewStackObject.transform.localPosition = gameObject.transform.localPosition;
            viewStackObject.GetComponent<ViewCardStackComponent>().Cards = ParentDeck.Cards
                .ConvertAll(Game.BoardGameObject.GetComponent<Game>().CloneCardsListFunc);
            viewStackObject.GetComponent<ViewCardStackComponent>().Player = Player;
            viewStackObject.GetComponent<ViewCardStackComponent>().StackName = "Deck";
            viewStackObject.GetComponent<ViewCardStackComponent>().StackRef = ParentDeck;
            ParentDeck.StackViewIsOpen = true;
        }
        return;
    }
    
    public void HandleShuffle() {
        ParentDeck.Shuffle();
        Debug.Log("Shuffled " + Player.Name + " Deck");
        return;
    }
    
    public void HandleToDiscard() {
        int discardCount =  int.Parse(DiscardValueTMP.text.Trim());
        Debug.Log(discardCount);
        if (discardCount < 1) return;
        Debug.Log("here");
        List<Card> cardsToDiscard = ParentDeck.Draw(discardCount);
        cardsToDiscard.ForEach((c) => {
            TargetDiscard.PlaceOnTop(c);
        });
        return;    
    }
    
    public void HandleFlipTop() {
        ParentDeck.FlipTopCard();
        return;
    }
    
    public void HandleShuffleWithDiscard() {
        List<Card> discardPile = TargetDiscard.Draw(TargetDiscard.Cards.Count);
        discardPile.ForEach((c) => {
            ParentDeck.PlaceOnTop(c);
        });
        ParentDeck.Shuffle();
        Debug.Log("Shuffled " + Player.Name + " Discard Pile into Deck");
        return;
    }
    public void HandleTopCardToBoard() {
        if (ParentDeck.Cards.Count < 1) return;
        
        Toggle toggle = TopToBoardButton.gameObject.GetComponentInChildren<Toggle>();
        GameObject newCardObject = Instantiate(Game.BoardGameObject.GetComponent<Game>().CardPrefab);
        CardComponent newCardComponent = newCardObject.GetComponent<CardComponent>();     
        newCardComponent.CardData = ParentDeck.TopCard.CardData;
        float offset = -200f;
        if (Player.Name == "Player1-BottomLeft") {
            offset = 100f;
        }
        newCardObject.transform.SetParent(Game.BoardGameObject.transform);
        newCardObject.transform.localPosition = new (gameObject.transform.localPosition.x, gameObject.transform.localPosition.y + offset);
        newCardObject.transform.localScale *= CardComponent.DefaultCardScale;
        newCardComponent.SetIsFaceDown(toggle.isOn);
        ParentDeck.TakeTopCard();
        return;
    }
}