# Emeraude Carte

A cleaner shared map: the cartography table shares what you explored, not everyone's pins, and portals show for everyone.

## Cartography table

- **Write** saves the explored map only, no pins.
- **Read** adds the explored map of the others and removes from your map the pins you received from other players earlier. Your own pins stay.

## Portals

Every portal of the world shows on every player's map and minimap with its portal icon and its name, wherever it is. The list comes from the server: a new, renamed or destroyed portal updates within a few seconds. These pins are not saved in your map, not written to a table, and can't be deleted by hand.

## Installation

Requires [Jötunn](https://thunderstore.io/c/valheim/p/ValheimModding/Jotunn/). Install it on the **server and every player's game**.

## Configuration

`BepInEx/config/emeraude.carte.cfg`, set on the server and pushed to the players.

| Setting | Default | Effect |
|---|---|---|
| `MapTable.SharePins` | `false` | `true` brings back the vanilla table, pins included. |
| `Portals.ShowOnMap` | `true` | Shows every portal on every player's map. |
