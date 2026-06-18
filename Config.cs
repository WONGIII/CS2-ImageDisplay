using CounterStrikeSharp.API.Core;

namespace tupian;

public class tupianConfig : BasePluginConfig
{
    public override int Version { get; set; } = 1;

    public float DisplayDuration { get; set; } = 5.0f;
    public string ImageUrl { get; set; } = "https://example.com/image.png";
}
