using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Utils;
using System.Text.Json.Serialization;

namespace GiveWeapons
{
    public class GiveWeaponsConfig : BasePluginConfig
    {
        [JsonPropertyName("GiveWeapons")]
        public List<string> GiveWeapons { get; set; } = new List<string> { "weapon_awp", "weapon_deagle", "weapon_hegrenade", "weapon_smokegrenade", "weapon_molotov", "weapon_taser", "weapon_knife" };

        [JsonPropertyName("GiveToBots")]
        public bool GiveToBots { get; set; } = false;
    }

    public class GiveWeaponsPlugin : BasePlugin, IPluginConfig<GiveWeaponsConfig>
    {
        public override string ModuleName => "GiveWeapons";
        public override string ModuleVersion => "1.0.0";
        public override string ModuleAuthor => "Tonyha7";

        public GiveWeaponsConfig Config { get; set; } = new GiveWeaponsConfig();

        public void OnConfigParsed(GiveWeaponsConfig config)
        {
            Config = config;
        }

        public override void Load(bool hotReload)
        {
            RegisterEventHandler<EventPlayerSpawn>(OnPlayerSpawn);
        }

        private HookResult OnPlayerSpawn(EventPlayerSpawn @event, GameEventInfo info)
        {
            var player = @event.Userid;

            if (player == null || !player.IsValid || !player.PlayerPawn.IsValid || player.Connected != PlayerConnectedState.PlayerConnected)
                return HookResult.Continue;

            if (player.IsBot && !Config.GiveToBots)
                return HookResult.Continue;

            if (player.PlayerPawn.Value?.LifeState != (byte)LifeState_t.LIFE_ALIVE)
                return HookResult.Continue;

            CheckAndGiveWeapon(player);

            return HookResult.Continue;
        }

        private void CheckAndGiveWeapon(CCSPlayerController player)
        {
            if (Config.GiveWeapons == null || Config.GiveWeapons.Count == 0)
                return;

            var weapons = player.PlayerPawn.Value?.WeaponServices?.MyWeapons;

            foreach (var weaponToGive in Config.GiveWeapons)
            {
                bool hasWeapon = false;

                if (weapons != null)
                {
                    foreach (var weapon in weapons)
                    {
                        if (weapon.Value != null && weapon.Value.DesignerName == weaponToGive)
                        {
                            hasWeapon = true;
                            break;
                        }
                    }
                }

                if (!hasWeapon)
                {
                    player.GiveNamedItem(weaponToGive);
                }
            }
        }
    }
}
