using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Com.Skylanders.Kiosk
{
    public class SkylanderCollectionTracker
    {
        public class SkylanderData
        {
            [JsonPropertyName("characterId")]
            public int CharacterId { get; set; }

            [JsonPropertyName("variantId")]
            public int VariantId { get; set; }

            [JsonPropertyName("xp")]
            public int Xp { get; set; }

            [JsonPropertyName("gold")]
            public int Gold { get; set; }

            [JsonPropertyName("hatId")]
            public int HatId { get; set; }

            [JsonPropertyName("decoId")]
            public int decoId { get; set; }

            [JsonPropertyName("cumulativeTime")]
            public int cumulativeTime { get; set; }

            [JsonPropertyName("areaSequence")]
            public byte areaSequence { get; set; }

            [JsonPropertyName("platform")]
            public int platform { get; set; }

            [JsonPropertyName("nickname")]
            public string nickname { get; set; }

            [JsonPropertyName("LastUsedDate")]
            public string LastUsedDate { get; set; }

            [JsonPropertyName("completedHeroics")]
            public string[] completedHeroics { get; set; }

            [JsonPropertyName("trinketId")]
            public int trinketId { get; set; }

            [JsonPropertyName("numberOFTimesOWnerChanged")]
            public int numberOFTimesOWnerChanged { get; set; }

            [JsonPropertyName("LastResetDate")]
            public string LastResetDate { get; set; }

            [JsonPropertyName("Character")]
            public string Character { get; set; }

        }

        public class Vehicle : SkylanderData
        {
            [JsonPropertyName("SSCRXP")]
            public int SSCRXP { get; set; }

            [JsonPropertyName("vehicle flags")]
            public string[] vehicleFlags { get; set; }

            [JsonPropertyName("vehicle decoration")]
            public int vehicleDecoration { get; set; }

            [JsonPropertyName("vehicle Topper")]
            public int vehicleTopper { get; set; }

            [JsonPropertyName("vehicle Neon")]
            public int vehicleNeon { get; set; }

            [JsonPropertyName("vehicle Shout")]
            public int vehicleShout { get; set; }

            [JsonPropertyName("mod Flags")]
            public int modFlags { get; set; }

            [JsonPropertyName("gearbits")]
            public int gearbits { get; set; }
        }

        public class  Trap : SkylanderData
        {
            [JsonPropertyName("isEvolved")]
            public int isEvolved { get; set; }

            [JsonPropertyName("villainId")]
            public int villainId { get; set; }
        }

        public class CYOS : SkylanderData
        {
            [JsonPropertyName("primaryweapon")]
            public int primaryWeapon { get; set; }

            [JsonPropertyName("secondaryweapon")]
            public int secondaryWeapon { get; set; }

            [JsonPropertyName("backpack")]
            public int backpack { get; set; }

            [JsonPropertyName("headgear")]
            public int headgear { get; set; }

            [JsonPropertyName("legguards")]
            public int legGuards { get; set; }

            [JsonPropertyName("armguards")]
            public int armGuards { get; set; }

            [JsonPropertyName("shoulderguards")]
            public int shoulderGuards { get; set; }

            [JsonPropertyName("ears")]
            public int ears { get; set; }

            [JsonPropertyName("lowerbodyscale")]
            public int lowerBodyScale { get; set; }

            [JsonPropertyName("upperbodyscale")]
            public int upperBodyScale { get; set; }

            [JsonPropertyName("height")]
            public int height { get; set; }

            [JsonPropertyName("musclescale")]
            public int muscleScale { get; set; }

            [JsonPropertyName("headscale")]
            public int headScale { get; set; }

            [JsonPropertyName("tailwidth")]
            public int tailWidth { get; set; }

            [JsonPropertyName("head")]
            public int head { get; set; }

            [JsonPropertyName("torso")]
            public int torso { get; set; }

            [JsonPropertyName("arms")]
            public int arms { get; set; }

            [JsonPropertyName("legs")]
            public int legs { get; set; }

            [JsonPropertyName("tail")]
            public int tail { get; set; }

            [JsonPropertyName("headcolour1")]
            public int headColour1 { get; set; }

            [JsonPropertyName("headcolour2")]
            public int headColour2 { get; set; }

            [JsonPropertyName("headcolour3")]
            public int headColour3 { get; set; }

            [JsonPropertyName("headcolour4")]
            public int headColour4 { get; set; }

            [JsonPropertyName("headcolour5")]
            public int headColour5 { get; set; }

            [JsonPropertyName("earcolourunused")]
            public int earColourUnused { get; set; }

            [JsonPropertyName("armcolour1")]
            public int armColour1 { get; set; }

            [JsonPropertyName("armcolour2")]
            public int armColour2 { get; set; }

            [JsonPropertyName("armcolour3")]
            public int armColour3 { get; set; }

            [JsonPropertyName("armcolour4")]
            public int armColour4 { get; set; }

            [JsonPropertyName("armcolour5")]
            public int armColour5 { get; set; }

            [JsonPropertyName("torsocolour1")]
            public int torsoColour1 { get; set; }

            [JsonPropertyName("torsocolour2")]
            public int torsoColour2 { get; set; }

            [JsonPropertyName("torsocolour3")]
            public int torsoColour3 { get; set; }

            [JsonPropertyName("torsocolour4")]
            public int torsoColour4 { get; set; }

            [JsonPropertyName("torsocolour5")]
            public int torsoColour5 { get; set; }

            [JsonPropertyName("legcolour1")]
            public int legColour1 { get; set; }

            [JsonPropertyName("legcolour2")]
            public int legColour2 { get; set; }

            [JsonPropertyName("legcolour3")]
            public int legColour3 { get; set; }

            [JsonPropertyName("legcolour4")]
            public int legColour4 { get; set; }

            [JsonPropertyName("legcolour5")]
            public int legColour5 { get; set; }

            [JsonPropertyName("eyecolour1")]
            public int eyeColour1 { get; set; }

            [JsonPropertyName("eyecolour2")]
            public int eyeColour2 { get; set; }

            [JsonPropertyName("tailcolour1")]
            public int tailColour1 { get; set; }

            [JsonPropertyName("tailcolour2")]
            public int tailColour2 { get; set; }

            [JsonPropertyName("earcolour1")]
            public int earColour1 { get; set; }

            [JsonPropertyName("earcolour2")]
            public int earColour2 { get; set; }

            [JsonPropertyName("earcolour3")]
            public int earColour3 { get; set; }

            [JsonPropertyName("headgearcolour1")]
            public int headgearColour1 { get; set; }

            [JsonPropertyName("headgearcolour2")]
            public int headgearColour2 { get; set; }

            [JsonPropertyName("headgearcolour3")]
            public int headgearColour3 { get; set; }

            [JsonPropertyName("armguardscolour1")]
            public int armGuardsColour1 { get; set; }

            [JsonPropertyName("armguardscolour2")]
            public int armGuardsColour2 { get; set; }

            [JsonPropertyName("armguardscolour3")]
            public int armGuardsColour3 { get; set; }

            [JsonPropertyName("shoulderguardscolour1")]
            public int shoulderGuardsColour1 { get; set; }

            [JsonPropertyName("shoulderguardscolour2")]
            public int shoulderGuardsColour2 { get; set; }

            [JsonPropertyName("shoulderguardscolour3")]
            public int shoulderGuardsColour3 { get; set; }

            [JsonPropertyName("backpackcolour1")]
            public int backpackColour1 { get; set; }

            [JsonPropertyName("backpackcolour2")]
            public int backpackColour2 { get; set; }

            [JsonPropertyName("backpackcolour3")]
            public int backpackColour3 { get; set; }

            [JsonPropertyName("legguardscolour1")]
            public int legGuardsColour1 { get; set; }

            [JsonPropertyName("legguardscolour2")]
            public int legGuardsColour2 { get; set; }

            [JsonPropertyName("legguardscolour3")]
            public int legGuardsColour3 { get; set; }

            [JsonPropertyName("secondpowerflags")]
            public int secondPowerFlags { get; set; }

            [JsonPropertyName("tertiarypowerflags")]
            public int tertiaryPowerFlags { get; set; }

            [JsonPropertyName("battleclass")]
            public int battleClass { get; set; }

            [JsonPropertyName("aura")]
            public int aura { get; set; }

            [JsonPropertyName("soundeffects")]
            public int soundEffects { get; set; }

            [JsonPropertyName("eyes")]
            public int eyes { get; set; }

            [JsonPropertyName("catchphrase1")]
            public int catchphrase1 { get; set; }

            [JsonPropertyName("catchphrase2")]
            public int catchphrase2 { get; set; }

            [JsonPropertyName("music")]
            public int music { get; set; }

            [JsonPropertyName("voice")]
            public int voice { get; set; }

            [JsonPropertyName("voicefilter")]
            public int voiceFilter { get; set; }

            [JsonPropertyName("primarypowerflags")]
            public int primaryPowerFlags { get; set; }

            [JsonPropertyName("element")]
            public int element { get; set; }
        }
        public class GameEntry
        {
            [JsonPropertyName("year")]
            public int Year { get; set; }

            [JsonPropertyName("normalFigures")]
            public List<SkylanderData> NormalFigures { get; set; } = new();

            [JsonPropertyName("variants")]
            public List<SkylanderData> Variants { get; set; } = new();

            [JsonPropertyName("traps")]
            public List<SkylanderData> Traps { get; set; } = new();

            [JsonPropertyName("vehicles")]
            public List<SkylanderData> Vehicles { get; set; } = new();

            [JsonPropertyName("CYOS")]
            public List<CYOS> CYOS { get; set; } = new();
        }
        public class SkylandersCollectionRoot
        {
            [JsonPropertyName("games")]
            public List<GameEntry> Games { get; set; } = new();
        }



        public static async Task SaveFigureData( int targetYear, int decoId, SkylanderData readSkylander, int gimmick)
        {
            int trapHash = String.GetHashCode("Trap");
            int vehicleHash = String.GetHashCode("Vehicle");
            int CYOSHash = String.GetHashCode("CYOS");
            var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
            SkylandersCollectionRoot root;
            using (FileStream filestream = new FileStream(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "OwnedSkylanders.json"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            {
                if (filestream.Length > 0)
                {
                    root = await JsonSerializer.DeserializeAsync<SkylandersCollectionRoot>(filestream) ?? new SkylandersCollectionRoot();
                }
                else
                {
                    root = new SkylandersCollectionRoot();
                }
                var targetGame = root.Games.FirstOrDefault(g => g.Year == targetYear);
                if (decoId != 0 && decoId != 1 && decoId != 9 && decoId != 10 && decoId != 11 && gimmick != trapHash && gimmick != vehicleHash && gimmick != CYOSHash)
                {
                    bool alreadyExists = targetGame.Variants.Any(skylander =>
                    skylander.CharacterId == readSkylander.CharacterId &&
                    skylander.VariantId == readSkylander.VariantId);
                    if (alreadyExists == false)
                    {
                        targetGame.Variants.Add(readSkylander);
                    }
                }
                else if (gimmick == trapHash)
                {
                    bool alreadyExists = targetGame.Traps.Any(skylander =>
                    skylander.CharacterId == readSkylander.CharacterId);
                    if (alreadyExists == false)
                    {
                        targetGame.Traps.Add(readSkylander);
                    }
                }
                else if (gimmick == vehicleHash)
                {
                    bool alreadyExists = targetGame.Vehicles.Any(skylander =>
                    skylander.CharacterId == readSkylander.CharacterId);
                    if (alreadyExists == false)
                    {
                        targetGame.Vehicles.Add(readSkylander);
                    }
                }
                else if (gimmick == CYOSHash && readSkylander is CYOS CYOSData)
                {
                    bool alreadyExists = targetGame.CYOS.Any(skylander =>
                    skylander.CharacterId == CYOSData.CharacterId);
                    if (alreadyExists == false)
                    {
                        targetGame.CYOS.Add(CYOSData);
                    }
                }
                else
                {
                    bool alreadyExists = targetGame.NormalFigures.Any(skylander =>
                    skylander.CharacterId == readSkylander.CharacterId);
                    Console.WriteLine(alreadyExists);
                    if (alreadyExists == false)
                    {
                        targetGame.NormalFigures.Add(readSkylander);
                    }
                }
                filestream.SetLength(0);
                await JsonSerializer.SerializeAsync(filestream, root, options);
            }
        }
    }
}
