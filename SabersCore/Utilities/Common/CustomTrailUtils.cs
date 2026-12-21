using System.Linq;
using AssetComponents.Components.Sabers;
using Newtonsoft.Json;
using SabersCore.Models;
using UnityEngine;
using UnityEngine.UI;

namespace SabersCore.Utilities.Common;

public static class CustomTrailUtils
{
    /// <summary>
    /// Searches a CustomSaber's GameObject for any custom trails.
    /// </summary>
    /// <param name="saberObject">The GameObject of the custom saber</param>
    /// <param name="mirrorColors">Whether to mirror the colors to the opposite hand</param>
    public static ITrailData[] GetTrailsFromSaber2(GameObject saberObject, bool mirrorColors = false)
    {
        return saberObject
            .GetComponentsInChildren<CustomTrail>()
            .Where(ct => ct.top != null && ct.bottom != null) // is the CustomTrail valid?
            .Select(ct => new CustomTrailData(
                trailTopOffset: ct.top.position - saberObject.transform.position,
                trailBottomOffset: ct.bottom.position - saberObject.transform.position,
                materials: ct.materials,
                lengthSeconds: ct.length,
                colorProviders: GetColorProviders(ct, mirrorColors)))
            .ToArray<ITrailData>();
        
        static ITrailColorProvider[] GetColorProviders(CustomTrail ct, bool mirrorColors) => ct
            .GetComponents<TrailColorer>()
            .Select(tc => new TrailColorProvider(tc, mirrorColors))
            .ToArray<ITrailColorProvider>();
    }

    public static ITrailData[] GetTrailsFromLegacySaber(GameObject saberObject) => saberObject
        .GetComponentsInChildren<CustomSaber.CustomTrail>()
        .Where(ct => ct.PointEnd != null && ct.PointStart != null) // is the CustomTrail valid?
        .Select(trail => new CustomTrailData(
            trailTopOffset: trail.PointEnd.position - saberObject.transform.position,
            trailBottomOffset: trail.PointStart.position - saberObject.transform.position,
            materials: [trail.TrailMaterial],
            lengthSeconds: TrailUtils.ConvertLegacyLength(trail.Length),
            colorProviders: [
                new LegacyTrailColorProvider(
                    trail.TrailMaterial, trail.colorType, trail.TrailColor, trail.MultiplierColor)
            ]))
        .ToArray<ITrailData>();
    
    public static ITrailData[] GetTrailsFromWhacker(GameObject saberObject)
    {
        var texts = saberObject.GetComponentsInChildren<Text>();
        var transformData = texts
            .Where(text => text.text.Contains("\"isTop\":"))
            .Select(text => (
                Transform: text.transform, 
                Data: JsonConvert.DeserializeObject<WhackerTrailTransform>(text.text)))
            .ToList();
        var trailData = texts
            .Where(t => t.text.Contains("\"trailColor\":"))
            .Select(text => (
                Material: text.GetComponent<MeshRenderer>().material,
                Data: JsonConvert.DeserializeObject<WhackerTrail>(text.text)))
            .Where(td => td.Data is not null);
        
        // search the transform data for each trail and find the matching transform data,
        // and take the transform from which that transform data originated from
        
        return trailData
            .Select(trail => new CustomTrailData(
                trailTopOffset: GetTransform(true, trail.Data!.TrailId).position - saberObject.transform.position,
                trailBottomOffset: GetTransform(false, trail.Data.TrailId).position - saberObject.transform.position,
                materials: [trail.Material],
                lengthSeconds: TrailUtils.ConvertLegacyLength(trail.Data.Length),
                colorProviders: [
                    new LegacyTrailColorProvider(
                        trail.Material, trail.Data.ColorType, trail.Data.TrailColor, trail.Data.MultiplierColor)
                ]))
            .ToArray<ITrailData>();

        Transform GetTransform(bool top, int trailId) => transformData
            .Where(t => t.Data.IsTop == top)
            .FirstOrDefault(t => t.Data.TrailId == trailId)
            .Transform;
    }
}
