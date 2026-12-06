using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiscardClickMenuPanel : MonoBehaviour {
    public Button ViewContentsButton        { get; set; }
    public Button ShuffleIntoDeckButton     { get; set; }
    public CardStackComponent TargetDeck    { get; set; }
    public CardStackComponent ParentDiscard { get; set; }
    public Game.Player Player                { get; set; }
    private GameObject ViewCardStackPrefab  { get; set; }
    public void Awake() {
        ViewContentsButton    = GameObject.Find("ViewContentsButton").GetComponent<Button>();
        ShuffleIntoDeckButton = GameObject.Find("ShuffleIntoDeckButton").GetComponent<Button>();
        ViewCardStackPrefab   = Game.BoardGameObject.GetComponent<Game>().ViewCardStackPrefab;
        return;
    }   
    
    public void Start() {
        if (TargetDeck == null) {
            Debug.Log("deck target is missing");
        }
        
        Player = Game.BoardGameObject.GetComponent<Game>().FindPlayerFromStack(ParentDiscard);
        
        ViewContentsButton.onClick.AddListener(() => {
            HandleViewContents();
            Destroy(gameObject);
        });
        ShuffleIntoDeckButton.onClick.AddListener(() => {
            HandleShuffleIntoDeck();
            Destroy(gameObject);
        });
    }
    
    public void HandleViewContents() {
        if (!ParentDiscard.StackViewIsOpen) {
            GameObject viewStackObject = Instantiate(ViewCardStackPrefab);
            viewStackObject.transform.SetParent(Game.BoardGameObject.transform);
            viewStackObject.transform.localPosition = gameObject.transform.localPosition;
            viewStackObject.GetComponent<ViewCardStackComponent>().Cards = ParentDiscard.Cards
                .ConvertAll(Game.BoardGameObject.GetComponent<Game>().CloneCardsListFunc);
            viewStackObject.GetComponent<ViewCardStackComponent>().Player = Player;
            viewStackObject.GetComponent<ViewCardStackComponent>().StackName = "Discard";
            viewStackObject.GetComponent<ViewCardStackComponent>().StackRef = ParentDiscard;
            ParentDiscard.StackViewIsOpen = true;
        }
    }
    
    public void HandleShuffleIntoDeck() {
        // for this option, only proceed with the shuffle if the discard is nonempty
        // shuffle w/ discard from deck ALWAYS shuffles the deck
        if (ParentDiscard.Cards.Count < 1 ) return;
        List<Card> discardPile = ParentDiscard.Draw(ParentDiscard.Cards.Count);
        discardPile.ForEach((c) => {
            TargetDeck.PlaceOnTop(c);
        });
        TargetDeck.Shuffle();
        Debug.Log("Shuffled " + Player.Name + " Discard Pile into Deck");
    }
}