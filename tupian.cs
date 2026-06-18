using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Modules.Timers;
using Microsoft.Extensions.Logging;

namespace tupian;

public class tupian : BasePlugin, IPluginConfig<tupianConfig>
{
    public override string ModuleName => "Image Display Plugin";
    public override string ModuleAuthor => "Author";
    public override string ModuleVersion => "1.0.0";

    public tupianConfig Config { get; set; } = new();

    private bool _shouldShowImage = false;
    private CounterStrikeSharp.API.Modules.Timers.Timer? _hideTimer = null;

    public void OnConfigParsed(tupianConfig config)
    {
        Config = config;
    }

    public override void Load(bool hotReload)
    {
        Logger.LogInformation("ImageDisplayPlugin loaded.");

        RegisterEventHandler<EventRoundEnd>(OnRoundEnd);
        RegisterEventHandler<EventRoundPrestart>(OnRoundPrestart);

        RegisterListener<Listeners.OnTick>(() =>
        {
            if (!_shouldShowImage)
                return;

            foreach (var player in Utilities.GetPlayers())
            {
                if (!IsPlayerValid(player))
                    continue;

                player.PrintToCenterHtml("<img src='" + Config.ImageUrl + "' width='320px' height='180px'>");
            }
        });

        AddCommand("css_imaged", "Test image display", (player, info) =>
        {
            if (player == null) return;
            player.PrintToCenterHtml("<img src='" + Config.ImageUrl + "' width='320px' height='180px'>");
            AddTimer(Config.DisplayDuration, () =>
            {
                if (player is { IsValid: true })
                    player.PrintToCenterHtml("");
            });
        });
    }

    private HookResult OnRoundEnd(EventRoundEnd e, GameEventInfo info)
    {
        _shouldShowImage = false;
        return HookResult.Continue;
    }

    private HookResult OnRoundPrestart(EventRoundPrestart e, GameEventInfo info)
    {
        if (_shouldShowImage)
            return HookResult.Continue;

        _shouldShowImage = true;
        _hideTimer?.Kill();

        _hideTimer = AddTimer(Config.DisplayDuration, () =>
        {
            _shouldShowImage = false;
            _hideTimer = null;
        });

        return HookResult.Continue;
    }

    private static bool IsPlayerValid(CCSPlayerController? player)
    {
        return player != null
            && player.IsValid
            && !player.IsBot
            && !player.IsHLTV;
    }

    public override void Unload(bool hotReload)
    {
        _shouldShowImage = false;
        _hideTimer?.Kill();
        Logger.LogInformation("ImageDisplayPlugin unloaded.");
    }
}
