using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class BuildingSlot : UdonSharpBehaviour
{
    [Header("Manager that owns building definitions")]
    public BuildingManager manager;

    [Header("Placed building anchor. Uses this transform if left empty")]
    public Transform placementPoint;

    [UdonSynced]
    private int syncedBuildingIndex = -1;

    private GameObject spawnedBuilding;

    public void Initialize(BuildingManager sourceManager)
    {
        if (manager == null)
        {
            manager = sourceManager;
        }

        RefreshVisual();
    }

    public override void Interact()
    {
        if (manager == null)
        {
            return;
        }

        manager.TryPlaceAtSlot(this);
    }

    public override void OnDeserialization()
    {
        RefreshVisual();
    }

    public void SetBuildingIndex(int buildingIndex)
    {
        if (manager == null || !manager.IsValidBuildingIndex(buildingIndex))
        {
            return;
        }

        if (!Networking.IsOwner(gameObject))
        {
            Networking.SetOwner(Networking.LocalPlayer, gameObject);
        }

        syncedBuildingIndex = buildingIndex;
        RefreshVisual();
        RequestSerialization();
    }

    public void ClearSlot()
    {
        if (!Networking.IsOwner(gameObject))
        {
            Networking.SetOwner(Networking.LocalPlayer, gameObject);
        }

        syncedBuildingIndex = -1;
        RefreshVisual();
        RequestSerialization();
    }

    public bool IsOccupied()
    {
        return syncedBuildingIndex >= 0;
    }

    private void RefreshVisual()
    {
        if (spawnedBuilding != null)
        {
            Destroy(spawnedBuilding);
            spawnedBuilding = null;
        }

        if (manager == null)
        {
            return;
        }

        GameObject selectedPrefab = manager.GetBuildingPrefab(syncedBuildingIndex);
        if (selectedPrefab == null)
        {
            return;
        }

        spawnedBuilding = VRCInstantiate(selectedPrefab);

        Transform target = placementPoint;
        if (target == null)
        {
            target = transform;
        }

        spawnedBuilding.transform.SetPositionAndRotation(target.position, target.rotation);
    }
}
