using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EmeraudeCarte
{
    // Le serveur connaît tous les portails (ZDOMan.GetPortalList), même dans les zones non chargées.
    // Il envoie la liste à un joueur qui arrive, puis à tout le monde quand elle change.
    // Le joueur la pose sur sa carte en épingles non sauvegardées : ni écrites sur la table,
    // ni gardées dans sa carte, ni supprimables au clic.
    static class Portals
    {
        const string List = "EC_Portals";       // serveur -> joueurs : (paquet des portails)
        const string Request = "EC_PortalsAsk"; // joueur -> serveur : demande la liste à l'arrivée
        const float ScanSeconds = 5f;

        static readonly List<Minimap.PinData> pins = new List<Minimap.PinData>();
        static ZPackage received;
        static string lastSent = "";
        static float nextScan;

        internal static void Register()
        {
            pins.Clear();
            received = null;
            lastSent = "";
            ZRoutedRpc.instance.Register<ZPackage>(List, OnList);
            ZRoutedRpc.instance.Register(Request, OnRequest);
        }

        internal static void AskServer()
        {
            if (!ZNet.instance.IsServer())
                ZRoutedRpc.instance.InvokeRoutedRPC(ZNet.instance.GetServerPeer()?.m_uid ?? 0L, Request);
            else
                received = Snapshot(out _);
        }

        internal static void Tick()
        {
            if (ZNet.instance.IsServer() && Time.time >= nextScan)
            {
                nextScan = Time.time + ScanSeconds;
                var package = Snapshot(out string signature);
                if (signature != lastSent)
                {
                    lastSent = signature;
                    ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, List, package);
                }
            }
            if (received != null && Minimap.instance != null) Show();
        }

        static ZPackage Snapshot(out string signature)
        {
            var portals = ZDOMan.instance.GetPortalList();
            var package = new ZPackage();
            var text = new System.Text.StringBuilder();
            package.Write(portals.Count);
            foreach (var zdo in portals)
            {
                var position = zdo.GetPosition();
                string tag = zdo.GetString(ZDOVars.s_tag);
                package.Write(zdo.GetPrefab());
                package.Write(position);
                package.Write(tag);
                text.Append(zdo.GetPrefab()).Append(position).Append(tag).Append('|');
            }
            signature = text.ToString();
            return package;
        }

        static void OnRequest(long sender)
        {
            if (ZNet.instance.IsServer())
                ZRoutedRpc.instance.InvokeRoutedRPC(sender, List, Snapshot(out _));
        }

        static void OnList(long sender, ZPackage package)
        {
            if (ZNet.instance.IsServer() && sender != ZNet.GetUID()) return;
            if (!ZNet.instance.IsServer() && sender != (ZNet.instance.GetServerPeer()?.m_uid ?? 0L)) return;
            received = package;
        }

        static void Show()
        {
            var package = received;
            received = null;
            foreach (var pin in pins) Minimap.instance.RemovePin(pin);
            pins.Clear();
            if (!Plugin.ShowPortals.Value) return;

            package.SetPos(0);
            int count = package.ReadInt();
            for (int i = 0; i < count; i++)
            {
                int prefab = package.ReadInt();
                Vector3 position = package.ReadVector3();
                string tag = package.ReadString();
                var pin = Minimap.instance.AddPin(position, Minimap.PinType.Icon4, tag, false, false);
                var piece = ZNetScene.instance ? ZNetScene.instance.GetPrefab(prefab) : null;
                var icon = piece ? piece.GetComponent<Piece>() : null;
                if (icon && icon.m_icon) pin.m_icon = icon.m_icon;
                pins.Add(pin);
            }
        }
    }

    [HarmonyPatch(typeof(Game), "Start")]
    static class GameStartPatch
    {
        static void Postfix() => Portals.Register();
    }

    [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
    static class SpawnPatch
    {
        static void Postfix(Player __instance)
        {
            if (__instance == Player.m_localPlayer) Portals.AskServer();
        }
    }
}
