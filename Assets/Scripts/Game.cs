using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System;
using static CustomMessage;
using UnityEngine.EventSystems;
using System.Linq;
using Unity.Netcode;

public class Game : NetworkBehaviour, IMessageCardToGame, IMessageHandToGame, IDragHandler, 
    IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler {
    private readonly string DataPath                   = "data.json";
    private readonly string CardPrefabPath             = "Prefabs/CardPanel";
    private readonly string ViewCardStackPrefabPath    = "Prefabs/ViewCardStackPanel";
    private readonly string CardClickMenuPrefabPath    = "Prefabs/CardMenuPanel";
    private readonly string DeckClickMenuPrefabPath    = "Prefabs/DeckMenuPanel";
    private readonly string DiscardClickMenuPrefabPath = "Prefabs/DiscardMenuPanel";
    public static GameObject BoardGameObject;
    public List<Event> Events                              { get; set; } 
    public List<Card> Cards                                { get; set; }
    public GameObject CardPrefab                           { get; set; }
    public GameObject ViewCardStackPrefab                  { get; set; }
    public GameObject CardClickMenuPrefab                  { get; set; }
    public GameObject DeckClickMenuPrefab                  { get; set; }
    public GameObject DiscardClickMenuPrefab               { get; set; }
    public CardComponent CurrentSelectedCard               { get; set; }
    public CardComponent CurrentHeldCard                   { get; set; } 
    public ViewCardStackComponent HeldCardParentView       { get; set; }
    public ViewCardStackComponent CurrentHeldHandComponent { get; set; }
    public NetworkManager NetManager                       { get; set; }

    [Serializable]
    public class Player {
        public string Name                             { get; set; }
        public int ID                                  { get; set; }
        public Card[] Decklist                         { get; set; }
        public GameObject PanelObject                  { get; set; }
        public CardStackComponent DeckComponent        { get; set; }
        public CardStackComponent DiscardComponent     { get; set; }
        public ResourceCountsComponent CountsComponent { get; set; }
        public ViewCardStackComponent HandComponent    { get; set; }

        public int GetCount(string resourceName) {
            return resourceName switch {
                "Personnel"   => CountsComponent.Personnel.GetValue(),
                "Survivalist" => CountsComponent.Survivalist.GetValue(),
                "Mechanic"    => CountsComponent.Mechanic.GetValue(),
                "Biologist"   => CountsComponent.Biologist.GetValue(),
                "Analyst"     => CountsComponent.Analyst.GetValue(),
                "Steward"     => CountsComponent.Steward.GetValue(),
                "Ancillary"   => CountsComponent.Ancillary.GetValue(),
                "EnergyReady" => CountsComponent.EnergyReady.GetValue(),
                "EnergyCap"   => CountsComponent.EnergyCap.GetValue(),
                "Food"        => CountsComponent.Food.GetValue(),
                "Water"       => CountsComponent.Water.GetValue(),
                "Component"   => CountsComponent.Component.GetValue(),
                "Stability"   => CountsComponent.Stability.GetValue(),  
                "Despair"     => CountsComponent.Stability.GetValue(),  
                _             => -100,
            };
        }
        
        public int SetCount(string resourceName, int value) {
            return resourceName switch {
                "Personnel"   => CountsComponent.Personnel.SetValue(value),
                "Survivalist" => CountsComponent.Survivalist.SetValue(value),
                "Mechanic"    => CountsComponent.Mechanic.SetValue(value),
                "Biologist"   => CountsComponent.Biologist.SetValue(value),
                "Analyst"     => CountsComponent.Analyst.SetValue(value),
                "Steward"     => CountsComponent.Steward.SetValue(value),
                "Ancillary"   => CountsComponent.Ancillary.SetValue(value),
                "EnergyReady" => CountsComponent.EnergyReady.SetValue(value),
                "EnergyCap"   => CountsComponent.EnergyCap.SetValue(value),
                "Food"        => CountsComponent.Food.SetValue(value),
                "Water"       => CountsComponent.Water.SetValue(value),
                "Component"   => CountsComponent.Component.SetValue(value),
                "Stability"   => CountsComponent.Stability.SetValue(value),  
                "Despair"     => CountsComponent.Stability.SetValue(value),  
                _             => -100,
            };
        }
    }    

    public Player Player1;
    public Player Player2;
    public Player Player3;
    
    public void Awake() {
        CardPrefab             = Resources.Load<GameObject>(CardPrefabPath);
        ViewCardStackPrefab    = Resources.Load<GameObject>(ViewCardStackPrefabPath);
        CardClickMenuPrefab    = Resources.Load<GameObject>(CardClickMenuPrefabPath);
        DeckClickMenuPrefab    = Resources.Load<GameObject>(DeckClickMenuPrefabPath);
        DiscardClickMenuPrefab = Resources.Load<GameObject>(DiscardClickMenuPrefabPath);
        BoardGameObject = GameObject.Find("Board");
        NetManager = GameObject.Find("NetworkManager").GetComponent<NetManager>().Instance;
        return;
    }

    public override void OnNetworkSpawn() {
    }
     
    protected override void OnNetworkPostSpawn() {
        return;
    }
    
    public override void OnNetworkPreDespawn() {
        return;
    }
     
    public void Start() {
        Vector3 handStartOffset = new(200, -200);
        GameObject p1panel = GameObject.Find("BotLeftPanel");
        GameObject p2panel = GameObject.Find("TopLeftPanel");
        GameObject p3panel = GameObject.Find("TopRightPanel");
        
        GameObject p1handObject = Instantiate(ViewCardStackPrefab);
        p1handObject.transform.SetParent(BoardGameObject.transform);
        p1handObject.transform.localPosition = p1panel.transform.localPosition + handStartOffset;
        p1handObject.GetComponent<ViewCardStackComponent>().IsHand = true;
        p1handObject.GetComponent<ViewCardStackComponent>().StackName = "Hand";
        
        GameObject p2handObject = Instantiate(ViewCardStackPrefab);
        p2handObject.transform.SetParent(BoardGameObject.transform);
        p2handObject.transform.localPosition = p2panel.transform.localPosition + handStartOffset;
        p2handObject.GetComponent<ViewCardStackComponent>().IsHand = true;
        p2handObject.GetComponent<ViewCardStackComponent>().StackName = "Hand";
        
        GameObject p3handObject = Instantiate(ViewCardStackPrefab);
        p3handObject.transform.SetParent(BoardGameObject.transform);
        p3handObject.transform.localPosition = p3panel.transform.localPosition + handStartOffset;
        p3handObject.GetComponent<ViewCardStackComponent>().IsHand = true;
        p3handObject.GetComponent<ViewCardStackComponent>().StackName = "Hand";
        
        Player1 = new Player {
            Name             = "Player1-BottomLeft",
            ID               = 1,
            PanelObject      = p1panel,           
            DeckComponent    = p1panel.GetComponentsInChildren<CardStackComponent>()[0],
            DiscardComponent = p1panel.GetComponentsInChildren<CardStackComponent>()[1],
            CountsComponent  = p1panel.GetComponentInChildren<ResourceCountsComponent>(),
            HandComponent    = p1handObject.GetComponent<ViewCardStackComponent>()
        };
        Player2 = new Player {
            Name             = "Player2-TopLeft",
            ID               = 2,
            PanelObject      = p2panel,           
            DeckComponent    = p2panel.GetComponentsInChildren<CardStackComponent>()[0],
            DiscardComponent = p2panel.GetComponentsInChildren<CardStackComponent>()[1],
            CountsComponent  = p2panel.GetComponentInChildren<ResourceCountsComponent>(),
            HandComponent    = p2handObject.GetComponent<ViewCardStackComponent>()
        };
        Player3 = new Player {
            Name             = "Player3-TopRight",
            ID               = 3,
            PanelObject      = p3panel,           
            DeckComponent    = p3panel.GetComponentsInChildren<CardStackComponent>()[1],
            DiscardComponent = p3panel.GetComponentsInChildren<CardStackComponent>()[0],
            CountsComponent  = p3panel.GetComponentInChildren<ResourceCountsComponent>(),
            HandComponent    = p3handObject.GetComponent<ViewCardStackComponent>()
        };
        
        p1handObject.GetComponent<ViewCardStackComponent>().Player = Player1;
        p2handObject.GetComponent<ViewCardStackComponent>().Player = Player2;
        p3handObject.GetComponent<ViewCardStackComponent>().Player = Player3;
        
        Player1.DeckComponent.InitTopCardFaceDown(true);
        Player2.DeckComponent.InitTopCardFaceDown(true);
        Player3.DeckComponent.InitTopCardFaceDown(true);
        
        Debug.Log("Players: " + Player1.Name + ", " + Player2.Name + ", " + Player3.Name);
        
        // Load card and event sets
        string path = Path.Combine(Application.dataPath, DataPath);
        if (!File.Exists(path)) {
            return;
        }
        string contents = File.ReadAllText(path);
        Events = new List<Event>();
        Cards = new List<Card>();
        JObject contentsJO = JObject.Parse(contents);
        JArray eventsJA = JArray.Parse(contentsJO.GetValue("Events").ToString());
        JArray cardsJA = JArray.Parse(contentsJO.GetValue("Cards").ToString());
        for (int i = 0; i < eventsJA.Count; i++) {
            Events.Add(Event.CreateInstance<Event>());
            JsonConvert.PopulateObject(eventsJA[i].ToString(), Events[i]);
        }
        for (int i = 0; i < cardsJA.Count; i++) {
            Cards.Add(Card.CreateInstance<Card>());
            JsonConvert.PopulateObject(cardsJA[i].ToString(), Cards[i]);
        }
         
        // test load deck with cardset
        Player1.DeckComponent.InitCards(Cards.ConvertAll(CloneCardsListFunc));
        Player2.DeckComponent.InitCards(Cards.ConvertAll(CloneCardsListFunc));
        Player3.DeckComponent.InitCards(Cards.ConvertAll(CloneCardsListFunc));
        Player1.HandComponent.Cards = Cards.ConvertAll(CloneCardsListFunc);
        Player2.HandComponent.Cards = Cards.ConvertAll(CloneCardsListFunc);
        Player3.HandComponent.Cards = Cards.ConvertAll(CloneCardsListFunc);
        //
        // ready for start here
        //
        return;
    }
    
    public Card CloneCardsListFunc(Card card) {
        Card _card = Card.CreateInstance<Card>();
        JsonConvert.PopulateObject(JsonConvert.SerializeObject(card), _card);
        return _card;
    }

    // [pointerdown] message sent from card
    public void SelectedCard(CustomData<CustomCardData> data) { 
        CurrentSelectedCard = data.CustomDataValue.cardComponent;
        CurrentHeldCard = CurrentSelectedCard;

        if (CurrentHeldCard.gameObject.transform.parent.gameObject.TryGetComponent<ViewCardStackComponent>(out var possibleViewStack)) {
            HeldCardParentView = possibleViewStack;
            CurrentHeldCard.gameObject.transform.SetParent(BoardGameObject.transform);    
        } 

        return;
    }
 
    public void OnDrag(PointerEventData eventData) {
        if (CurrentHeldCard != null) {
            CurrentHeldCard.gameObject.transform.localPosition += (Vector3)eventData.delta;
        } else if (CurrentHeldHandComponent != null) {
            CurrentHeldHandComponent.gameObject.transform.localPosition += (Vector3)eventData.delta; 
        }
        return;    
    }

    public void SelectedHand(CustomData<CustomHandData> eventData) {   
        CurrentHeldHandComponent = eventData.CustomDataValue.stackComponent;
        return;
    }
     
    private void HandleMouseEndEvents(PointerEventData eventData) {
        CurrentSelectedCard = null;
        CurrentHeldHandComponent = null;
        List<RaycastResult> results = new();
        EventSystem.current.RaycastAll(eventData, results);
        if (CurrentHeldCard != null) {
            for (int i = 0; i < results.Count; i++) {
                RaycastResult result = results[i];
                if (result.gameObject.name.Contains("ViewCardStackPanel")) {
                    ViewCardStackComponent targetViewStackComponent = result.gameObject.GetComponent<ViewCardStackComponent>();
                     
                    bool viewStackContains = false;
                    List<CardComponent> viewStackCardComponents = targetViewStackComponent.gameObject.GetComponentsInChildren<CardComponent>().ToList();
                    viewStackCardComponents.ForEach((c) => {
                        if (c == CurrentHeldCard) {
                            viewStackContains = true;
                        } 
                    });
                     
                    if (!viewStackContains) {
                        targetViewStackComponent.AddCard(CurrentHeldCard.CardData);
                        if (HeldCardParentView != null) {
                            HeldCardParentView.Cards.Remove(CurrentHeldCard.CardData);
                            HeldCardParentView = null;   
                        }
                    }
                    
                    targetViewStackComponent.UpdateHandUI();
                    Destroy(CurrentHeldCard.gameObject);
                    break;
                    
                } else if (result.gameObject.name == "Deck" || result.gameObject.name == "Discard")  {
                    CardStackComponent cardStack = result.gameObject.GetComponent<CardStackComponent>(); 
                    cardStack.PlaceOnTop(CurrentHeldCard.CardData);
                    if (HeldCardParentView != null) {
                        HeldCardParentView.RemoveCard(CurrentHeldCard.CardData);
                    }
                    Destroy(CurrentHeldCard.gameObject);
                    break;
                    
                } else if (result.gameObject.name == "Board") {
                    if (HeldCardParentView != null) {
                        HeldCardParentView.RemoveCard(CurrentHeldCard.CardData);
                        CurrentHeldCard.IsInHand = false;
                    }
                    break;            
                }
            }
        } else {
            DeckClickMenuPanel deckMenu       = gameObject.GetComponentInChildren<DeckClickMenuPanel>();
            DiscardClickMenuPanel discMenu    = gameObject.GetComponentInChildren<DiscardClickMenuPanel>();
            CardClickMenuPanel cardMenu       = gameObject.GetComponentInChildren<CardClickMenuPanel>();
            bool closeDeckMenu    = deckMenu != null; 
            bool closeDiscardMenu = discMenu != null;
            bool closeCardMenu    = cardMenu != null; 
            for (int i = 0; i < results.Count; i++) {
                if (results[i].gameObject.name.Contains("DeckMenu")) {
                    closeDeckMenu = false;
                }
                if (results[i].gameObject.name.Contains("DiscardMenu")) {
                    closeDeckMenu = false;
                }
                if (results[i].gameObject.name.Contains("CardMenu")) {
                    closeCardMenu = false;
                }
            }
            if (closeDeckMenu) {
                Destroy(deckMenu.gameObject);
            }
            if (closeDiscardMenu) {
                Destroy(discMenu.gameObject);
            }
            if (closeCardMenu) {
                Destroy(cardMenu.gameObject);
            }
        }
        
        CurrentHeldCard     = null;
        HeldCardParentView  = null;
        return; 
    }
     
    public void OnPointerUp(PointerEventData eventData) {
        HandleMouseEndEvents(eventData);
        return;
    }

    public void OnEndDrag(PointerEventData eventData) {
        HandleMouseEndEvents(eventData);
        return;
    }
    
    public void OnBeginDrag(PointerEventData eventData) {
        // placehold impl required for other pointer event handlers
        return;
    }
    
    public void OnPointerDown(PointerEventData eventData) {
        // placehold impl required for other pointer event handlers
        return;
    }
    
    public void CardDrawn(CustomData<CustomStackData> eventData) {
        CardStackComponent stackComponent = eventData.CustomDataValue.stackComponent;
        List<Card> cards = stackComponent.Draw(eventData.CustomDataValue.drawCount);
        Player player = FindPlayerFromStack(stackComponent);
        if (player != null) {
            player.HandComponent.AddCards(cards);
        } else{
            Debug.Log("CardDrawn: could not match provided stack to player hand"); 
        }
        return;
    }
    
    public void RightClickDeck(CustomData<CustomStackData> eventData) {
        CardStackComponent deck = eventData.CustomDataValue.stackComponent;
        Player player = FindPlayerFromStack(deck);
        GameObject menuObject = Instantiate(DeckClickMenuPrefab);
        DeckClickMenuPanel menu = menuObject.GetComponent<DeckClickMenuPanel>();
        menu.Player = player;
        menu.ParentDeck = deck; 
        menu.TargetDiscard = player.DiscardComponent;
        menu.TargetHand = player.HandComponent;
        menuObject.transform.SetParent(deck.transform);
        menuObject.transform.localPosition = new(0f, -820f);
        Vector2 pos = menuObject.transform.localPosition;
        if (player == Player1) {
            menuObject.transform.localPosition = new(pos.x, 1450f);
        }
        menuObject.transform.SetParent(BoardGameObject.transform);
        return;
    }
    
    public void RightClickDiscard(CustomData<CustomStackData> eventData) {
        CardStackComponent discard = eventData.CustomDataValue.stackComponent;
        Player player = FindPlayerFromStack(discard);
        GameObject menuObject = Instantiate(DiscardClickMenuPrefab);
        DiscardClickMenuPanel menu = menuObject.GetComponent<DiscardClickMenuPanel>();
        menu.Player = player;
        menu.ParentDiscard = discard; 
        menu.TargetDeck = player.DeckComponent;
        menuObject.transform.SetParent(discard.transform);
        menuObject.transform.localPosition = new(0f, -220f);
        Vector2 pos = menuObject.transform.localPosition;
        if (player == Player1) {
            menuObject.transform.localPosition = new(pos.x, 1450f);
        }
        menuObject.transform.SetParent(BoardGameObject.transform);
        return;
    }
   
    public void RightClickCard(CustomData<CustomCardData> eventData) {
        CardComponent cardComponent = eventData.CustomDataValue.cardComponent;
        Player player = cardComponent.CurrentOwner;
        GameObject menuObject = Instantiate(CardClickMenuPrefab);
        CardClickMenuPanel menu = menuObject.GetComponent<CardClickMenuPanel>();
        menu.ParentCard = cardComponent;
        menu.CardOwner = player;
        menu.TargetDeck = player.DeckComponent;
        menu.TargetDiscard = player.DiscardComponent;
        menu.TargetHand = player.HandComponent;
        menuObject.transform.SetParent(cardComponent.transform.parent.transform);
        menuObject.transform.localPosition = cardComponent.transform.localPosition;
        return;
    }
    
    public Player FindPlayerFromStack(CardStackComponent stackComponent) {
        if (stackComponent == Player1.DeckComponent || stackComponent == Player1.DiscardComponent) {
            return Player1;
        } else if (stackComponent == Player2.DeckComponent || stackComponent == Player2.DiscardComponent) {
            return Player2;
        } else if (stackComponent == Player3.DeckComponent || stackComponent == Player3.DiscardComponent) {
            return Player3; 
        }
        return null;
    }
}