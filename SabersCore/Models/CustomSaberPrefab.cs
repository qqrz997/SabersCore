using AssetComponents.Models;
using SabersCore.Utilities.Common;
using SabersCore.Utilities.Extensions;
using UnityEngine;

namespace SabersCore.Models;

internal class CustomSaberPrefab : ISaberPrefab
{
    private readonly AssetComponents.Components.Sabers.SaberDescriptor prefab;
    private readonly ITrailData[] leftTrails = [];
    private readonly ITrailData[] rightTrails = [];

    public CustomSaberPrefab(AssetComponents.Components.Sabers.SaberDescriptor prefab)
    {
        this.prefab = prefab;

        if (prefab.leftSaber == null)
        {
            Plugin.Log.Warn($"Invalid saber! Prefab \"{prefab.name}\" is missing a LeftSaber GameObject");
            return;
        }

        leftTrails = CustomTrailUtils.GetTrailsFromSaber2(prefab.leftSaber);
        rightTrails = prefab.rightSaber != null ? CustomTrailUtils.GetTrailsFromSaber2(prefab.rightSaber) 
            : CustomTrailUtils.GetTrailsFromSaber2(prefab.leftSaber, true);
    }

    public SaberInstanceSet Instantiate()
    {
        var root = Object.Instantiate(prefab);
        var leftSaber = new CustomSaber(root.leftSaber);
        var rightSaber = new CustomSaber(root.rightSaber ? root.rightSaber : MirrorSaber(root.leftSaber));
        return new(root.gameObject, leftSaber, rightSaber, leftTrails, rightTrails);
    }

    public ITrailData[] GetTrailsForType(SaberType saberType) => 
        saberType == SaberType.SaberA ? leftTrails : rightTrails;

    public void Dispose()
    {
        if (prefab != null) prefab.gameObject.Destroy();
    }
        
    private static GameObject MirrorSaber(GameObject saber)
    {
        var mirrored = Object.Instantiate(saber, saber.transform.parent, false);
        foreach (var colorer in mirrored.GetComponentsInChildren<IBeatSaberColorer>(true))
        {
            colorer.MirrorColorSchemeType();
        }
        return mirrored;
    }
}