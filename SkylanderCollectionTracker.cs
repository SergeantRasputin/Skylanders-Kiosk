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

            [JsonPropertyName("isEvolved")]
            public int isEvolved { get; set; }

            [JsonPropertyName("villainId")]
            public int villainId { get; set; }

            [JsonPropertyName("trinketId")]
            public int trinketId { get; set; }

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
            public List<SkylanderData> CYOS { get; set; } = new();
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
            var options = new JsonSerializerOptions { WriteIndented = true };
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
                else if (gimmick == CYOSHash)
                {
                    bool alreadyExists = targetGame.CYOS.Any(skylander =>
                    skylander.CharacterId == readSkylander.CharacterId);
                    if (alreadyExists == false)
                    {
                        targetGame.CYOS.Add(readSkylander);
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
