namespace FZScout.Scouting;

/// <summary>Turns the zone name in the log into the site's zone name. See InternalDocumentation/Zones.md.</summary>
static class ZoneNames
{
    public static readonly Dictionary<string, string> LogToSite = new()
    {
        ["Cabilis East"] = "Cabilis",
        ["Cabilis West"] = "Cabilis",
        ["Chardok: The Halls of Betrayal"] = "Halls of Betrayal",
        ["Clan Crushbone"] = "Crushbone",
        ["Deepest Guk: Ritualist of Hate"] = "Deepest Guk",
        ["Deepest Guk: The Curse Reborn"] = "Deepest Guk",
        ["Deepest Guk: The Rescue"] = "Deepest Guk",
        ["Doomfire, the Burning Lands"] = "Plane of Fire",
        ["Drunder, the Fortress of Zek"] = "Plane of Tactics",
        ["Eryslai, the Kingdom of Wind"] = "Plane of Air",
        ["Kael Drakkel"] = "Kael Drakkal",
        ["Neriak - Commons"] = "Neriak",
        ["Neriak - Foreign Quarter"] = "Neriak",
        ["Neriak - Third Gate"] = "Neriak",
        ["Miragul's Menagerie: Frozen Nightmare"] = "Miragul's Menagerie",
        ["Miragul's Menagerie: Synarcana"] = "Miragul's Menagerie",
        ["Mistmoore Catacombs: Scion Lair of Fury"] = "Mistmoore Catacombs",
        ["Mistmoore Catacombs: The Asylum of Invoked Stone"] = "Mistmoore Catacombs",
        ["Nagafen's Lair"] = "Nagafen's Lair (SolB)",
        ["Natimbi, the Broken Shores"] = "Natimbi, The Broken Shores",
        ["North Desert of Ro"] = "North Ro",
        ["North Kaladim"] = "Kaladim",
        ["Northern Felwithe"] = "Felwithe",
        ["Riftseekers' Sanctum"] = "Riftseeker's Sanctum",
        ["Ruins of Lxanvom"] = "Crypt of Decay",
        ["Rujarkin Hills: Prison Break"] = "Rujarkin Hills",
        ["Rujarkin Hills: The Hidden Vale"] = "Rujarkin Hills",
        ["South Desert of Ro"] = "South Ro",
        ["South Kaladim"] = "Kaladim",
        ["Southern Felwithe"] = "Felwithe",
        ["Takish-Hiz: Sunken Library"] = "Takish-Hiz",
        ["Takish-Hiz: The Palace Grounds"] = "Takish-Hiz",
        ["Takish-Hiz: Within the Compact"] = "Takish-Hiz",
        ["Temple of Cazic-Thule"] = "Temple of Cazic-Thule (2.0)",
        ["The Castle of Mistmoore"] = "Castle Mistmoore",
        ["The City of Guk"] = "Upper Guk",
        ["The City of Thurgadin"] = "Thurgadin",
        ["The Crypt of Dalnir"] = "Dalnir",
        ["The Eastern Plains of Karana"] = "East Karana",
        ["The Liberated Citadel of Runnyeye"] = "Clan Runnyeye",
        ["The Northern Plains of Karana"] = "North Karana",
        ["The Reef of Coirnav"] = "Plane of Water",
        ["The Ruins of Old Guk"] = "Lower Guk",
        ["The Ruins of Old Paineel"] = "The Hole",
        ["The Ruins of Sebilis"] = "Old Sebilis",
        ["The Plane of Storms"] = "Plane of Storm",
        ["The Qeynos Aqueduct System"] = "Qeynos Catacombs",
        ["The Southern Plains of Karana"] = "South Karana",
        ["The Tower of Solusek Ro"] = "Solusek Ro's Tower",
        ["The Warsliks Woods"] = "Warsliks Wood",
        ["The Western Plains of Karana"] = "West Karana",
        ["Torden, the Bastion of Thunder"] = "Bastion of Thunder",
        ["Torment, the Plane of Pain"] = "Plane of Torment",
        ["Vegarlson, The Earthen Badlands"] = "Plane of Earth",
    };

    public static Zone Resolve(string logZone, IReadOnlySet<string>? siteZones)
    {
        if (siteZones is null)
        {
            return new UnresolvedZone(logZone);
        }

        var siteName = SiteName(logZone, siteZones);
        if (siteName is null && !LogToSite.ContainsKey(logZone))
        {
            var endOfParentZoneNameInInstanceName = logZone.IndexOf(':');
            if (endOfParentZoneNameInInstanceName > 0)
            {
                var parentZoneOfInstance = logZone[..endOfParentZoneNameInInstanceName];
                siteName = SiteName(parentZoneOfInstance, siteZones);
            }
        }

        if (siteName is null)
        {
            return new UnknownZone(logZone);
        }

        return new KnownZone(siteName);
    }

    /// <summary>
    /// Prefers the mapped name, but falls back to the log name when the site doesn't list the mapped one.
    /// For example, Fangbreaker lists "Temple of Cazic-Thule (2.0)" but Frostreaver lists "Temple of Cazic-Thule".
    /// </summary>
    static string? SiteName(string logZone, IReadOnlySet<string> siteZones)
    {
        IEnumerable<string> candidates = [LogToSite.GetValueOrDefault(logZone, logZone), logZone];
        return candidates.SelectMany(AddOrRemoveThePrefix).FirstOrDefault(siteZones.Contains);
    }

    /// <summary>A leading "The " is optional: "The Burning Woods" in the log is "Burning Woods" on the site, and the other way around.</summary>
    static IEnumerable<string> AddOrRemoveThePrefix(string name)
    {
        const string The = "The ";

        yield return name;
        if (name.StartsWith(The, StringComparison.Ordinal))
        {
            yield return name[The.Length..];
        }
        else
        {
            yield return $"{The}{name}";
        }
    }
}
