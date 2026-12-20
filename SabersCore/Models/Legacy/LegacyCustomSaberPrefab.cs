using SabersCore.Utilities.Common;
using SabersCore.Utilities.Extensions;
using UnityEngine;

namespace SabersCore.Models;

internal class LegacyCustomSaberPrefab : ISaberPrefab
{
    private readonly GameObject prefab;
    private readonly ITrailData[] leftTrails = [];
    private readonly ITrailData[] rightTrails = [];

    public LegacyCustomSaberPrefab(GameObject prefab)
    {
        this.prefab = prefab;

        var leftSaber = prefab.transform.Find("LeftSaber");
        if (leftSaber != null) leftTrails = CustomTrailUtils.GetTrailsFromLegacySaber(leftSaber.gameObject);
        else Plugin.Log.Warn($"Prefab \"{prefab.name}\" is missing a LeftSaber GameObject");
        
        var rightSaber = prefab.transform.Find("RightSaber");
        if (rightSaber != null) rightTrails = CustomTrailUtils.GetTrailsFromLegacySaber(rightSaber.gameObject); 
        else Plugin.Log.Warn($"Prefab \"{prefab.name}\" is missing a RightSaber GameObject");
    }

    public SaberInstanceSet Instantiate()
    {
        var root = Object.Instantiate(prefab);
        var left = root.transform.Find("LeftSaber");
        var right = root.transform.Find("RightSaber");
        var leftSaber = left != null ? new LegacyCustomSaber(left.gameObject, SaberType.SaberA) : null;
        var rightSaber = right != null ? new LegacyCustomSaber(right.gameObject, SaberType.SaberB) : null;
        return new(root, leftSaber, rightSaber, leftTrails, rightTrails);
    }

    public ITrailData[] GetTrailsForType(SaberType saberType) => 
        saberType == SaberType.SaberA ? leftTrails : rightTrails;

    public void Dispose()
    {
        if (prefab != null) prefab.Destroy();
    }
}