using System.Collections.Generic;
using System.Linq;
using AssetComponents.Components.Sabers;
using SabersCore.Utilities.Extensions;
using UnityEngine;

namespace SabersCore.Models;

internal class LegacyCustomSaber : ISaber
{
    private record ColorableMaterial(Renderer Renderer, int Index);

    private readonly ColorableMaterial[] colorableMaterials;   
    private readonly SaberType saberType;
    private readonly MaterialPropertyBlock materialPropertyBlock = new();
    
    public GameObject GameObject { get; }
    public EventManager EventManager { get; }
    
    public LegacyCustomSaber(GameObject gameObject, SaberType saberType)
    {
        GameObject = gameObject;
        GameObject.SetLayerRecursively(12);
        EventManager = gameObject.TryGetComponentOrAdd<EventManager>();
        colorableMaterials = GetColorableSaberMaterials(gameObject).ToArray();
        this.saberType = saberType;
    }

    public void SetColorScheme(ColorScheme colorScheme) => 
        SetColor(saberType == SaberType.SaberA ? colorScheme.saberAColor : colorScheme.saberBColor);

    public void SetBoostColors(ColorScheme colorScheme, bool isBoostOn) { }

    public void SetSpecificColor(Color color) => 
        SetColor(color);

    public void SetParent(Transform parent)
    {
        GameObject.transform.SetParent(parent, false);
        GameObject.transform.position = parent.position;
        GameObject.transform.rotation = parent.rotation;
    }

    public void SetLength(float length) =>
        GameObject.transform.localScale = GameObject.transform.localScale with { z = length };

    public void SetWidth(float width) =>
        GameObject.transform.localScale = GameObject.transform.localScale with { x = width, y = width };

    public void Destroy()
    {
        if (GameObject != null)
        {
            GameObject.Destroy();
        }
    }

    private void SetColor(Color color)
    {
        foreach (var material in colorableMaterials)
        {
            materialPropertyBlock.Clear();
            material.Renderer.GetPropertyBlock(materialPropertyBlock, material.Index);
            materialPropertyBlock.SetColor(Color, color);
            material.Renderer.SetPropertyBlock(materialPropertyBlock, material.Index);
        }
    }
    
    private static IEnumerable<ColorableMaterial> GetColorableSaberMaterials(GameObject saberObject)
    {
        foreach (var renderer in saberObject.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer == null) continue;

            var materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                if (IsColorable(materials[i])) yield return new(renderer, i);
            }
        }
    }
    
    private static bool IsColorable(Material material) =>
        material != null && material.HasProperty(Color) && SupportsCustomColors(material);

    private static bool SupportsCustomColors(Material material) =>
        material.HasProperty(CustomColors) ? material.GetFloat(CustomColors) > 0
            : HasGlowOrBloom(material);

    private static bool HasGlowOrBloom(Material material) =>
        material.HasProperty(Glow) && material.GetFloat(Glow) > 0
        || material.HasProperty(Bloom) && material.GetFloat(Bloom) > 0;
    
    private static readonly int Color = Shader.PropertyToID("_Color");
    private static readonly int CustomColors = Shader.PropertyToID("_CustomColors");
    private static readonly int Glow = Shader.PropertyToID("_Glow");
    private static readonly int Bloom = Shader.PropertyToID("_Bloom");
}