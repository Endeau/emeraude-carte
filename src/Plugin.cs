// Emeraude Carte — la table de cartographie ne partage plus que l'exploration, sans les épingles,
// et tous les portails du monde s'affichent sur la carte de chaque joueur.
//
// MapTable.cs retire les épingles de ce que la table écrit et lit, Portals.cs envoie la liste des
// portails du serveur aux joueurs et la pose sur leur carte.
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Utils;

namespace EmeraudeCarte
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    [SynchronizationMode(AdminOnlyStrictness.IfOnServer)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "emeraude.carte";
        public const string Name = "Emeraude Carte";
        public const string Version = "1.0.0";

        internal static ConfigEntry<bool> SharePins;
        internal static ConfigEntry<bool> ShowPortals;

        void Awake()
        {
            var adminOnly = new ConfigurationManagerAttributes { IsAdminOnly = true };
            SharePins = Config.Bind("MapTable", "SharePins", false,
                new ConfigDescription("The cartography table also shares pins (vanilla). When off, it only shares the explored " +
                    "map, and reading a table removes the pins received from other players. / La table de cartographie partage " +
                    "aussi les épingles (jeu de base). Désactivé, elle ne partage que la carte explorée, et lire une table retire " +
                    "les épingles reçues des autres joueurs.",
                    null, adminOnly));
            ShowPortals = Config.Bind("Portals", "ShowOnMap", true,
                new ConfigDescription("Every portal of the world shows on every player's map, with its name. / Tous les portails " +
                    "du monde s'affichent sur la carte de chaque joueur, avec leur nom.",
                    null, adminOnly));

            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo($"{Name} {Version} loaded");
        }

        void Update()
        {
            if (ZNet.instance == null || ZRoutedRpc.instance == null) return;
            Portals.Tick();
        }
    }
}
