using System;
using Unity.Netcode;
using UnityEngine.UI;

public class ResourceCountsComponent : NetworkBehaviour {
    public enum PREFAB_PATH {
        FULL,
        COMMIT
    }
    
    public PREFAB_PATH PrefabType { get; set; } = PREFAB_PATH.FULL; 
    public ValuePanel Personnel   { get; set; }
    public ValuePanel Survivalist { get; set; }
    public ValuePanel Mechanic    { get; set; }
    public ValuePanel Biologist   { get; set; }
    public ValuePanel Analyst     { get; set; }
    public ValuePanel Steward     { get; set; }
    public ValuePanel Ancillary   { get; set; }
    public ValuePanel EnergyReady { get; set; }
    public ValuePanel EnergyCap   { get; set; }
    public ValuePanel Food        { get; set; }
    public ValuePanel Water       { get; set; }
    public ValuePanel Component   { get; set; }
    public ValuePanel Stability   { get; set; }
    public ValuePanel Despair     { get; set; }
    public Button RefreshButton   { get; set; }
     
    [Serializable] 
    public struct Counts : INetworkSerializeByMemcpy {
        public int Personnel;
        public int Survivalist;
        public int Mechanic;
        public int Biologist;
        public int Analyst;
        public int Steward;
        public int Food;
        public int Water;
        public int Component;
        public int EnergyReady;
        public int Ancillary;
        public int EnergyCap;
        public int Stability;
        public int Despair;
    }
    
    public NetworkVariable<Counts> NV_Counts = new();
    
    public void Start() { 
        Personnel   = gameObject.transform.Find("PersonnelCountPanel")  .GetComponent<ValuePanel>();
        Survivalist = gameObject.transform.Find("SurvivalistCountPanel").GetComponent<ValuePanel>();
        Mechanic    = gameObject.transform.Find("MechanicCountPanel")   .GetComponent<ValuePanel>();
        Biologist   = gameObject.transform.Find("BiologistCountPanel")  .GetComponent<ValuePanel>();
        Analyst     = gameObject.transform.Find("AnalystCountPanel")    .GetComponent<ValuePanel>();
        Steward     = gameObject.transform.Find("StewardCountPanel")    .GetComponent<ValuePanel>();
        Food        = gameObject.transform.Find("FoodCountPanel")       .GetComponent<ValuePanel>();
        Water       = gameObject.transform.Find("WaterCountPanel")      .GetComponent<ValuePanel>();
        Component   = gameObject.transform.Find("ComponentCountPanel")  .GetComponent<ValuePanel>();
        EnergyReady = gameObject.transform.Find("EnergyReadyCountPanel").GetComponent<ValuePanel>();
        
        RefreshButton = gameObject.transform.Find("RefreshButton").GetComponent<Button>();
        RefreshButton.onClick.AddListener(Zero);
         
        if (PrefabType == PREFAB_PATH.FULL) {
            Ancillary = gameObject.transform.Find("AncillaryCountPanel").GetComponent<ValuePanel>();
            EnergyCap = gameObject.transform.Find("EnergyCapCountPanel").GetComponent<ValuePanel>();         
            Stability = gameObject.transform.Find("StabilityDespairPanel/StabilityCountPanel").GetComponent<ValuePanel>();
            Despair   = gameObject.transform.Find("StabilityDespairPanel/DespairCountPanel")  .GetComponent<ValuePanel>();
        }
        return;
    }
   
    public override void OnNetworkSpawn() {
        if (IsServer) {
            NV_Counts.Value = new();
        } else {
            NV_Counts.OnValueChanged += UpdateCountsLocal;
        }
        return;
    }
    
    public void Zero() {
        Personnel  .SetValue(0);
        Survivalist.SetValue(0);
        Mechanic   .SetValue(0);
        Biologist  .SetValue(0);
        Analyst    .SetValue(0);
        Steward    .SetValue(0);
        Food       .SetValue(0);
        Water      .SetValue(0);
        Component  .SetValue(0);
        EnergyReady.SetValue(0);
        
        if (PrefabType == PREFAB_PATH.FULL) {
            Ancillary.SetValue(0);
            EnergyCap.SetValue(0);
            Stability.SetValue(0);
            Despair  .SetValue(0);
        }
         
        return;
    }
    
    public void UpdateCountsNV_Host() {
        Counts newCounts = new()
        {
            Personnel   = Personnel  .GetValue(),
            Survivalist = Survivalist.GetValue(),
            Mechanic    = Mechanic   .GetValue(),
            Biologist   = Biologist  .GetValue(),
            Analyst     = Analyst    .GetValue(),
            Steward     = Steward    .GetValue(),
            Food        = Food       .GetValue(),
            Water       = Water      .GetValue(),
            Component   = Component  .GetValue(),
            EnergyReady = EnergyReady.GetValue()
        };

        if (PrefabType == PREFAB_PATH.FULL) {
            newCounts.Ancillary = Ancillary.GetValue();
            newCounts.EnergyCap = EnergyCap.GetValue();
            newCounts.Stability = Stability.GetValue();
            newCounts.Despair   = Despair  .GetValue();
        }
        
        NV_Counts.Value = newCounts;
        return;
    }
    
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void UpdateCountsNV_RPC(Counts counts) {
        Counts old = NV_Counts.Value;
        NV_Counts.Value = counts;
        UpdateCountsLocal(old, counts);
        return;
    }
     
    public void UpdateCountsLocal(Counts previous, Counts current) {
        Personnel  .SetValue(current.Personnel,   false);
        Survivalist.SetValue(current.Survivalist, false);
        Mechanic   .SetValue(current.Mechanic,    false);
        Biologist  .SetValue(current.Biologist,   false);
        Analyst    .SetValue(current.Analyst,     false);
        Steward    .SetValue(current.Steward,     false);
        Food       .SetValue(current.Food,        false);
        Water      .SetValue(current.Water,       false);
        Component  .SetValue(current.Component,   false);
        EnergyReady.SetValue(current.EnergyReady, false);
        
        if (PrefabType == PREFAB_PATH.FULL) {
            Ancillary.SetValue(current.Ancillary, false);
            EnergyCap.SetValue(current.EnergyCap, false);
            Stability.SetValue(current.Stability, false);
            Despair  .SetValue(current.Despair,   false);
        }
        
        return;
    }
    
    public void UpdateCountsRPC() {
       
        Counts newCounts = new()
        {
            Personnel   = Personnel  .GetValue(),
            Survivalist = Survivalist.GetValue(),
            Mechanic    = Mechanic   .GetValue(),
            Biologist   = Biologist  .GetValue(),
            Analyst     = Analyst    .GetValue(),
            Steward     = Steward    .GetValue(),
            Food        = Food       .GetValue(),
            Water       = Water      .GetValue(),
            Component   = Component  .GetValue(),
            EnergyReady = EnergyReady.GetValue()
        };

        if (PrefabType == PREFAB_PATH.FULL) {
            newCounts.Ancillary = Ancillary.GetValue();
            newCounts.EnergyCap = EnergyCap.GetValue();
            newCounts.Stability = Stability.GetValue();
            newCounts.Despair   = Despair  .GetValue();
        }
        
        UpdateCountsNV_RPC(newCounts);
    }
}