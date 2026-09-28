//         DO WHAT THE FUCK YOU WANT TO PUBLIC LICENSE
//                     Version 2, December 2004
//
//  Copyright (C) 2004 Sam Hocevar<sam@hocevar.net>
//
//  Everyone is permitted to copy and distribute verbatim or modified
//  copies of this license document, and changing it is allowed as long
//  as the name is changed.
//
//             DO WHAT THE FUCK YOU WANT TO PUBLIC LICENSE
//    TERMS AND CONDITIONS FOR COPYING, DISTRIBUTION AND MODIFICATION
//
//   0. You just DO WHAT THE FUCK YOU WANT TO.
using MobiusEditor.Interface;
using MobiusEditor.Model;
using MobiusEditor.TiberianDawn;
using MobiusEditor.Utility;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MobiusEditor.SoleSurvivor
{
    public class GamePluginSS : GamePluginTD
    {

        protected const int cratePoints = 4;
        protected const int teamStartPoints = 8;
        private readonly GameInfoSole gameTypeInfo = new GameInfoSole();

        private const string cratesSectionName = "Crates";

        protected static readonly IEnumerable<string> movieTypesSole = new string[]
        {
            "WESTLOGO",
        };

        protected static readonly IEnumerable<string> themeTypesSole = new string[]
        {
            "WORKREMX",
            "CRSHNVOX",
            "DEPTHCHG",
            "DRILL",
            "HELLNVOX",
            "IRONFIST",
            "MERCY98",
            "MUDREMX",
            "CREEPING",
            "MAP1",
        };


        public static new IEnumerable<string> Movies => movieTypesSole;
        public static new IEnumerable<string> Themes => themeTypesSole;

        public override GameInfo GameInfo => gameTypeInfo;
        public override bool IsMegaMap => isMegaMap;

        public static bool CheckForSSmap(INI iniContents)
        {
            return INITools.CheckForIniInfo(iniContents, cratesSectionName);
        }

        protected CratesSection cratesSection;
        public CratesSection CratesSection => cratesSection;

        public GamePluginSS(bool megaMap)
            : this(true, megaMap)
        {
        }

        public GamePluginSS(bool mapImage, bool megaMap)
            : base()
        {
            this.isMegaMap = megaMap;
            IEnumerable<Waypoint> crateWaypoints = Enumerable.Range(0, cratePoints).Select(i => new Waypoint(String.Format("CR{0}", i), WaypointFlag.CrateSpawn));
            IEnumerable<Waypoint> teamWaypoints = Enumerable.Range(cratePoints, teamStartPoints).Select(i => new Waypoint(String.Format("TM{0}", i - cratePoints), WaypointFlag.FootballField | Waypoint.GetFlagForMpId(i - cratePoints)));
            IEnumerable<Waypoint> generalWaypoints = Enumerable.Range(cratePoints + teamStartPoints, totalNumberedPoints - cratePoints - teamStartPoints).Select(i => new Waypoint(i.ToString()));
            Waypoint[] specialWaypoints = new Waypoint[] { new Waypoint("Flare", "Flr.", WaypointFlag.Flare), new Waypoint("Home", WaypointFlag.Home), new Waypoint("Reinf.", "Rnf.", WaypointFlag.Reinforce) };
            Waypoint[] waypoints = crateWaypoints.Concat(teamWaypoints).Concat(generalWaypoints).Concat(specialWaypoints).ToArray();
            TiberianDawn.BasicSection basicSection = new TiberianDawn.BasicSection();
            basicSection.SetDefault();
            basicSection.Player = HouseTypes.Admin.Name;
            // Irrelevant for Sole. Rebuilding options will be disabled in the editor.
            basicSection.BasePlayer = HouseTypes.Admin.Name;
            basicSection.SoloMission = false;
            // Specific to Sole.
            cratesSection = new CratesSection();
            cratesSection.SetDefault();
            // I guess we leave these to the TD defaults.
            string[] cellEventTypes = new[]
            {
                EventTypes.EVENT_PLAYER_ENTERED,
                EventTypes.EVENT_NONE
            };
            string[] unitEventTypes =
            {
                EventTypes.EVENT_DISCOVERED,
                EventTypes.EVENT_ATTACKED,
                EventTypes.EVENT_DESTROYED,
                EventTypes.EVENT_ANY,
                EventTypes.EVENT_NONE
            };
            string[] structureEventTypes = (new[] { EventTypes.EVENT_PLAYER_ENTERED }).Concat(unitEventTypes).ToArray();
            string[] terrainEventTypes =
            {
                EventTypes.EVENT_ATTACKED,
                EventTypes.EVENT_ANY,
                EventTypes.EVENT_NONE
            };
            string[] houseEventTypes =
            {
                EventTypes.EVENT_ATTACKED,
                EventTypes.EVENT_HOUSE_DISCOVERED,
                EventTypes.EVENT_UNITS_DESTROYED,
                EventTypes.EVENT_BUILDINGS_DESTROYED,
                EventTypes.EVENT_ALL_DESTROYED,
                EventTypes.EVENT_CREDITS,
                EventTypes.EVENT_NBUILDINGS_DESTROYED,
                EventTypes.EVENT_NUNITS_DESTROYED,
                EventTypes.EVENT_NOFACTORIES,
                EventTypes.EVENT_EVAC_CIVILIAN,
                EventTypes.EVENT_BUILD,
            };
            string[] cellActionTypes = { };
            string[] unitActionTypes = { };
            string[] structureActionTypes = { };
            string[] terrainActionTypes = { };
            string[] houseActionTypes = { };
            BuildingType[] buildings = Globals.NoOwnedObjectsInSole ? new BuildingType[0] : BuildingTypes.GetTypes(true).ToArray();
            UnitType[] units = Globals.NoOwnedObjectsInSole ? new UnitType[0] : UnitTypes.GetTypes(Globals.DisableAirUnits).ToArray();
            InfantryType[] infantry = Globals.NoOwnedObjectsInSole ? new InfantryType[0] : InfantryTypes.GetTypes().ToArray();
            foreach (BuildingType bld in buildings)
            {
                // Power is irrelevant in SS.
                bld.PowerUsage = 0;
                bld.PowerProduction = 0;
            }
            List<string> movies = movieTypesTD.Concat(movieTypesSole).ToList();
            ExplorerComparer sorter = new ExplorerComparer();
            movies.Sort(sorter);
            Size mapSize = !megaMap ? gameTypeInfo.MapSize : gameTypeInfo.MapSizeMega;
            Map = new Map(basicSection, null, mapSize, typeof(TiberianDawn.House), HouseTypes.GetTypes(),
                null, TheaterTypes.GetTypes(), TemplateTypes.GetTypes(),
                TerrainTypes.GetTypes(), OverlayTypes.GetTypes(), SmudgeTypes.GetTypes(Globals.ConvertCraters),
                EventTypes.GetTypes(), cellEventTypes, unitEventTypes, structureEventTypes, terrainEventTypes, houseEventTypes,
                ActionTypes.GetTypes(), cellActionTypes, unitActionTypes, structureActionTypes, terrainActionTypes, houseActionTypes,
                MissionTypes.GetTypes(), MissionTypes.GetUnassignableTypes(), MissionTypes.MISSION_GUARD, MissionTypes.MISSION_GUARD,
                MissionTypes.MISSION_HARVEST, MissionTypes.MISSION_UNLOAD, DirectionTypes.GetMainTypes(),
                DirectionTypes.GetAllTypes(), infantry, units, buildings, TeamMissionTypes.GetTypes(), TeamMissionTypes.DefaultMission,
                fullTechnoTypes, waypoints, movies, MovieEmpty, themeEmpty.Yield().Concat(themeTypesSole), themeEmpty,
                4, 0, 0, Constants.DefaultResourceValue, 0);
            Map.MapSection.PropertyChanged += MapSection_PropertyChanged;
            // Clean up this mess.
            foreach (Model.House house in Map.Houses)
            {
                if (!house.Type.IsForAlliances)
                {
                    house.Enabled = false;
                }
            }
            if (mapImage)
            {
                Bitmap mapImg = new Bitmap(Map.Metrics.Width * Globals.MapTileWidth, Map.Metrics.Height * Globals.MapTileHeight);
                mapImg.SetResolution(96, 96);
                MapImage = mapImg;
            }
        }

        public override IEnumerable<string> Load(string loadPath, string iniPath, byte[] iniContent, string binPath, byte[] binContent, ref FileType fileType)
        {
            return Load(loadPath, iniPath, iniContent, binPath, binContent, ref fileType, true);
        }

        protected override List<string> LoadINI(INI ini, bool tryCheckSoloMission, bool fromMix, ref bool modified)
        {
            List<string> errors = LoadINI(ini, tryCheckSoloMission, fromMix, true, ref modified);
            // Cleanup of all multi houses in ini. The "overflow houses" are the ones beyond Multi4. They aren't put
            // in the alliances list due to the fact alliances are handled as bit flags and thus can't go beyond 32.
            List<Model.House> overflowHouses = Map.Houses.Where(h => !h.Type.IsForAlliances).ToList();
            bool allEnabled = true;
            // If all of them are enabled this indicates a default map with its default houses spam, so clean it up.
            foreach (Model.House house in overflowHouses)
            {
                if (!house.Enabled)
                {
                    allEnabled = false;
                    break;
                }
            }
            if (allEnabled)
            {
                foreach (Model.House house in overflowHouses)
                {
                    house.Enabled = false;
                }
            }
            INISection cratesIniSection = extraSections.Extract(cratesSectionName);
            if (cratesIniSection != null)
            {
                try
                {
                    INI.ParseSection(new MapContext(Map, false), cratesIniSection, this.cratesSection);
                }
                catch (Exception ex)
                {
                    errors.Add("Parsing of [Crates] section failed: " + ex.Message);
                }
            }
            return errors;
        }

        public override void New(string theater)
        {
            // Nothing changed here.
            base.New(theater);
        }

        public override long Save(string path, FileType fileType)
        {
            return Save(path, fileType, null, false, false);
        }

        public override long Save(string path, FileType fileType, Bitmap customPreview, bool dontResavePreview, bool forSteam)
        {
            return Save(path, fileType, true, customPreview, dontResavePreview, forSteam);
        }

        protected override void SaveINI(INI ini, FileType fileType, string fileName, bool forSteam)
        {
            INISection waypointBackup = null;
            INISection overlayBackup = null;
            if (extraSections != null)
            {
                INISectionCollection extra = extraSections.Clone();
                // Commonly found in official maps as backups of beta versions of the map.
                // If found, place them under their respective original sections.
                waypointBackup = extra.Extract("OldWaypoints");
                overlayBackup = extra.Extract("OldOverlay");
                ini.Sections.AddRange(extra.Clone());
            }
            INISection basicSection = SaveIniBasic(ini, fileName);
            // Not used for SS; not Remaster, and no single play in it.
            basicSection.Keys.Remove("SoloMission");
            SaveIniMap(ini);
            INISection cratesIniSection = ini.Sections.Add("Crates");
            SaveIniWaypoints(ini);
            if (waypointBackup != null)
            {
                ini.Sections.Add(waypointBackup);
            }
            INI.WriteSection(new MapContext(Map, false), cratesIniSection, this.cratesSection);
            SaveIniCellTriggers(ini, true);
            SaveIniTeamTypes(ini, true);
            SaveIniTriggers(ini, true);
            SaveIniHouses(ini);
            //SaveIniBriefing(ini);
            if (!Globals.NoOwnedObjectsInSole)
            {
                SaveIniBase(ini, true);
                SaveIniInfantry(ini);
                SaveIniUnits(ini);
                SaveIniStructures(ini);
                SaveIniAircraft(ini);
            }
            SaveIniTerrain(ini);
            SaveIniOverlay(ini);
            if (overlayBackup != null)
            {
                ini.Sections.Add(overlayBackup);
            }
            SaveIniSmudge(ini);
        }

        public override string Validate(FileType saveType, FileType oldType, bool forResave, bool forWarnings)
        {
            return Validate(saveType, oldType, forResave, forWarnings, true);
        }

        protected override List<string> ResetMissionRules(INI extraIniText, bool forFootprintTest, out bool footPrintsChanged, HashSet<Point> refreshPoints)
        {
            footPrintsChanged = false;
            return new List<string>();
        }

        public override HashSet<string> GetHousesWithProduction()
        {
            // Not applicable. Return empty set.
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public override IEnumerable<string> AssessMapItems()
        {
            ExplorerComparer cmp = new ExplorerComparer();
            List<string> info = new List<string>();
            int numAircraft = Globals.DisableAirUnits ? 0 : Map.Technos.OfType<Unit>().Where(u => u.Occupier.Type.IsAircraft).Count();
            int numBuildings = Map.Buildings.OfType<Building>().Where(x => x.Occupier.IsPrebuilt).Count();
            int numInfantry = Map.Technos.OfType<InfantryGroup>().Sum(item => item.Occupier.Infantry.Count(i => i != null));
            int numTerrain = Map.Technos.OfType<Terrain>().Count();
            int numUnits = Map.Technos.OfType<Unit>().Where(u => u.Occupier.Type.IsGroundUnit).Count();
            const string maximums = "Number of {0}: {1}. Maximum: {2}.";
            GameInfo gi = GameInfo;
            if (!Globals.NoOwnedObjectsInSole)
            {
                if (!Globals.DisableAirUnits)
                {
                    info.Add(String.Format(maximums, "aircraft", numAircraft, gi.MaxAircraft));
                }
                info.Add(String.Format(maximums, "structures", numBuildings, gi.MaxBuildings));
                info.Add(String.Format(maximums, "infantry", numInfantry, gi.MaxInfantry));
            }
            info.Add(String.Format(maximums, "terrain objects", numTerrain, gi.MaxTerrain));
            if (!Globals.NoOwnedObjectsInSole)
            {
                info.Add(String.Format(maximums, "units", numUnits, gi.MaxUnits));
            }
            //info.Add(String.Format(maximums, "team types", Map.TeamTypes.Count, gi.MaxTeamsClassic));
            //info.Add(String.Format(maximums, "triggers", Map.Triggers.Count, gi.MaxTriggersClassic));
            int startPoints = Map.Waypoints.Count(w => w.Cell.HasValue && w.Flags.HasFlag(WaypointFlag.PlayerStart));
            info.Add(String.Format("Number of set starting points: {0}.", startPoints));
            return info;
        }

        public override ITeamColor[] GetFlagColors()
        {
            string[] flagColorNames = new string[] {
                "MULTI2",
                "MULTI5",
                "MULTI4",
                "BAD_UNIT",
                "MULTI1",
                "MULTI3",
                "MULTI7",
                "MULTI8",
            };
            ITeamColor[] flagColors = new ITeamColor[flagColorNames.Length];
            for (int i = 0; i < flagColorNames.Length; ++i)
            {
                string flag = flagColorNames[i];
                flagColors[i] = Globals.TheTeamColorManager[flagColorNames[i]];
            }
            return flagColors;
        }

    }
}
