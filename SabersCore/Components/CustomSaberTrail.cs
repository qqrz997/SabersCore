using SabersCore.Models;
using SabersCore.Utilities.Extensions;
using UnityEngine;
using Zenject;

namespace SabersCore.Components;

public class CustomSaberTrail : SaberTrail
{
    private SaberMovementData customTrailMovementData = null!;
    private  MaterialPropertyBlock materialPropertyBlock = null!;

    private TimeHelper timeHelper = null!;
    private Transform trailTop = null!;
    private Transform trailBottom = null!;
    private ITrailData trailData = null!;

    [Inject]
    public void Construct(
        TimeHelper timeHelper,
        InitData initData)
    {
        _movementData = customTrailMovementData = new();
        materialPropertyBlock = new();
        
        this.timeHelper = timeHelper;
        trailTop = initData.TrailTop;
        trailBottom = initData.TrailBottom;
        trailData = initData.TrailData;
        gameObject.layer = 12;
    }

    public float OverrideWidth { private get; set; } = 1f;
    public bool UseWidthOverride { private get; set; }
    
    public ITrailData TrailData => trailData;

    public void SetColorScheme(ColorScheme colorScheme)
    {
        foreach (var provider in trailData.ColorProviders) 
            SetColor(provider.GetColorInfo(colorScheme));
    }
    
    public void SetBoostColors(ColorScheme colorScheme, bool isBoostOn)
    {
        foreach (var provider in trailData.ColorProviders) 
            SetColor(provider.GetPropertiesWithBoostColors(colorScheme, isBoostOn));
    }

    public void SetSpecificColor(Color color)
    {
        foreach (var provider in trailData.ColorProviders) 
            SetColor(provider.GetDefault() with { Color = color });
    }
    
    private void SetColor(TrailColorInfo trailColorInfo)
    {
        if (trailColorInfo.ApplyToVertexColor) _color = trailColorInfo.Color;
        materialPropertyBlock.SetColor(trailColorInfo.PropertyName, trailColorInfo.Color);
        _trailRenderer._meshRenderer.SetPropertyBlock(materialPropertyBlock, trailColorInfo.MaterialIndex);
    }
    
    private new void Start()
    {
        // Ignored
    }

    private void Update()
    {
        if (!gameObject.activeInHierarchy) return;

        var topPos = trailTop.position;
        var bottomPos = trailBottom.position;
        
        customTrailMovementData.AddNewData(
            topPos,
            UseWidthOverride ? GetOverrideWidthBottom(OverrideWidth) : bottomPos,
            timeHelper.Time);

        return;
        
        Vector3 GetOverrideWidthBottom(float trailWidth)
        {
            float distance = Vector3.Distance(topPos, bottomPos);
            return distance.Approximately(0) ? bottomPos 
                : Vector3.LerpUnclamped(topPos, bottomPos, trailWidth / distance);
        }
    }
    
    public record InitData(Transform TrailTop, Transform TrailBottom, ITrailData TrailData);
}