using UnityEngine;
using UnityEngine.UI;

public class ResourceCountsComponent : MonoBehaviour {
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
        
        RefreshButton = gameObject.transform.Find("RefreshButton")      .GetComponent<Button>();
        RefreshButton.onClick.AddListener(Zero);
         
        if (PrefabType == PREFAB_PATH.FULL) {
            Ancillary = gameObject.transform.Find("AncillaryCountPanel").GetComponent<ValuePanel>();
            EnergyCap = gameObject.transform.Find("EnergyCapCountPanel").GetComponent<ValuePanel>();         
            Stability = gameObject.transform.Find("StabilityDespairPanel/StabilityCountPanel").GetComponent<ValuePanel>();
            Despair   = gameObject.transform.Find("StabilityDespairPanel/DespairCountPanel")  .GetComponent<ValuePanel>();
        }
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
    }
}