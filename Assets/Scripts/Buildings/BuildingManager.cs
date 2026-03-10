using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

public class BuildingManager : UdonSharpBehaviour
{
    [Header("Available building prefabs (index-based)")]
    public GameObject[] buildingPrefabs;

    [Header("Slots controlled by this manager")]
    public BuildingSlot[] slots;

    [Header("Default building index selected on world load")]
    [Min(0)]
    public int defaultSelection;

    [Tooltip("Current selected building index")]
    [SerializeField]
    private int selectedBuildingIndex;

    private void Start()
    {
        selectedBuildingIndex = defaultSelection;

        if (slots == null)
        {
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                continue;
            }

            slots[i].Initialize(this);
        }
    }

    public int GetSelectedBuildingIndex()
    {
        return selectedBuildingIndex;
    }

    public void SelectBuilding(int index)
    {
        if (!IsValidBuildingIndex(index))
        {
            return;
        }

        selectedBuildingIndex = index;
    }

    public void SelectNextBuilding()
    {
        if (buildingPrefabs == null || buildingPrefabs.Length == 0)
        {
            return;
        }

        selectedBuildingIndex++;

        if (selectedBuildingIndex >= buildingPrefabs.Length)
        {
            selectedBuildingIndex = 0;
        }
    }

    public bool IsValidBuildingIndex(int index)
    {
        return buildingPrefabs != null && index >= 0 && index < buildingPrefabs.Length && buildingPrefabs[index] != null;
    }

    public GameObject GetBuildingPrefab(int index)
    {
        if (!IsValidBuildingIndex(index))
        {
            return null;
        }

        return buildingPrefabs[index];
    }

    public void TryPlaceAtSlot(BuildingSlot slot)
    {
        if (slot == null || !IsValidBuildingIndex(selectedBuildingIndex))
        {
            return;
        }

        slot.SetBuildingIndex(selectedBuildingIndex);
    }

    public void TryClearSlot(BuildingSlot slot)
    {
        if (slot == null)
        {
            return;
        }

        slot.ClearSlot();
    }
}
