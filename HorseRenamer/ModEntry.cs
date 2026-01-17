using GenericModConfigMenu;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace HorseRenamer
{
    public class ModEntry : Mod
    {
        public ModConfig Config = new();

        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            Helper.Events.GameLoop.GameLaunched += (_sender, _e) => OnGameLaunched(_sender, _e);
            Helper.Events.Input.ButtonsChanged += (_sender, _e) => ButtonsChanged(_sender, _e);
        }

        private void OnGameLaunched(object? _sender, GameLaunchedEventArgs _e)
        {
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
            {
                return;
            }

            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            configMenu.AddKeybindList(
                mod: this.ModManifest,
                getValue: () => this.Config.HorseRenamerKeypress,
                setValue: value => this.Config.HorseRenamerKeypress = value,
                name: () => Helper.Translation.Get("Options_RenameHorseKey")
            );
        }

        private void ButtonsChanged(object? _sender, ButtonsChangedEventArgs _e)
        {
            if (!Config.HorseRenamerKeypress.JustPressed())
            {
                return;
            }

            if (!Game1.hasStartedDay)
            {
                return;
            }

            var horse = Utility.findHorseForPlayer(Game1.player.UniqueMultiplayerID);
            if (horse == null)
            {
                return;
            }

            var horseName = horse.getName();
            Monitor.Log($"[Horse Renamer] Renaming horse - current name {horseName}", LogLevel.Debug);
            Game1.player.horseName.Value = null;
            Game1.activeClickableMenu = (IClickableMenu)new NamingMenu(
                b: new NamingMenu.doneNamingBehavior(horse.nameHorse),
                title: Game1.content.LoadString("Strings\\Characters:NameYourHorse"),
                defaultName: string.IsNullOrWhiteSpace(horseName)
                    ? Game1.content.LoadString("Strings\\Characters:DefaultHorseName")
                    : horseName
            );
        }
    }
}