using System;
using SabersCore.Utilities.Extensions;
using UnityEngine;
using static UnityEngine.Object;

namespace SabersCore.Models;

public class SaberInstanceSet : IDisposable
{
    private readonly GameObject? root;

    public ISaber? LeftSaber { get; }
    public ISaber? RightSaber { get; }
    public ITrailData[] LeftTrails { get; }
    public ITrailData[] RightTrails { get; }
    
    /// <summary>
    /// Create a saber set from existing sabers and trails. The sabers should not have any parent objects.
    /// </summary>
    /// <param name="leftSaber">A single, existing saber</param>
    /// <param name="rightSaber">A single, existing saber</param>
    /// <param name="leftTrails">The trails to use on the left saber</param>
    /// <param name="rightTrails">The trails to use on the right saber</param>
    public SaberInstanceSet(
        ISaber? leftSaber, ISaber? rightSaber, ITrailData[] leftTrails, ITrailData[] rightTrails) =>
        (LeftSaber, RightSaber, LeftTrails, RightTrails) = (leftSaber, rightSaber, leftTrails, rightTrails);
    
    /// <summary>
    /// Creates a new saber set with the current sabers and the provided trails.
    /// This will not destroy any previous trail data.
    /// </summary>
    /// <param name="leftTrails">The trails to use on the left saber</param>
    /// <param name="rightTrails">The trails to use on the right saber</param>
    /// <returns></returns>
    public SaberInstanceSet WithTrails(ITrailData[] leftTrails, ITrailData[] rightTrails) => 
        new(root, LeftSaber, RightSaber, leftTrails, rightTrails);

    /// <summary>
    /// Creates a new saber set from existing sabers and trails. The saber set will manage the root saber GameObject.
    /// </summary>
    /// <param name="saberRoot">The root of the saber. Typically, this is what is instantiated.</param>
    /// <param name="leftSaber">A single, existing saber</param>
    /// <param name="rightSaber">A single, existing saber</param>
    /// <param name="leftTrails">The trails to use on the left saber</param>
    /// <param name="rightTrails">The trails to use on the right saber</param>
    public SaberInstanceSet(
        GameObject? saberRoot,
        ISaber? leftSaber,
        ISaber? rightSaber,
        ITrailData[] leftTrails,
        ITrailData[] rightTrails) =>
        (root, LeftSaber, RightSaber, LeftTrails, RightTrails) =
        (saberRoot, leftSaber, rightSaber, leftTrails, rightTrails);
    
    public ISaber? GetSaberForType(SaberType type) => type == SaberType.SaberA ? LeftSaber : RightSaber;
    public ITrailData[] GetTrailsForType(SaberType type) => type == SaberType.SaberA ? LeftTrails : RightTrails;

    public void SetActive(bool active)
    {
        if (root != null) root.SetActive(active);
        LeftSaber?.GameObject.SetActive(active);
        RightSaber?.GameObject.SetActive(active);
    }
    
    public void Dispose()
    {
        LeftSaber?.Destroy();
        RightSaber?.Destroy();
        if (root != null) root.Destroy();
    }
}