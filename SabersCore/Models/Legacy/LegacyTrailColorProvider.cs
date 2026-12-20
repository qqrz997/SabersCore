using CustomSaber;
using UnityEngine;
using TrailColorType = CustomSaber.ColorType;

namespace SabersCore.Models;

public class LegacyTrailColorProvider : ITrailColorProvider
{
    private readonly Material material;
    private readonly TrailColorType colorType;
    private readonly Color trailColor;
    private readonly Color multiplierColor;
    
    private readonly TrailColorInfo defaultColorInfo;

    public LegacyTrailColorProvider(Material material, TrailColorType colorType, Color trailColor, Color multiplierColor)
    {
        this.material = material;
        this.colorType = colorType;
        this.trailColor = trailColor;
        this.multiplierColor = multiplierColor;

        defaultColorInfo = new(material, 0, "_Color", Color.white, true);
    }
    
    public TrailColorInfo GetColorInfo(ColorScheme colorScheme)
    {
        var color = colorType switch
        {
            TrailColorType.LeftSaber => colorScheme.saberAColor,
            TrailColorType.RightSaber => colorScheme.saberBColor,
            _ => trailColor
        };

        return new(material, 0, "_Color", color * multiplierColor, true);
    }

    public TrailColorInfo GetPropertiesWithBoostColors(ColorScheme colorScheme, bool boost) => 
        GetColorInfo(colorScheme);

    public TrailColorInfo GetDefault() =>
        defaultColorInfo;
}