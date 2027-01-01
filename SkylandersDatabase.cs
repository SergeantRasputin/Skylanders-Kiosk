using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using static Com.Skylanders.Kiosk.SkylanderCollectionTracker;

public class SkylandersDatabase
{
    public class SkylanderListRoot
    {
        public List<GameEntry> Games { get; set; }
    }

    public class GameEntry
    {
        public int Year { get; set; }
        public List<SkylanderFigure> NormalFigures { get; set; }
        public List<SkylanderFigure> Variants { get; set; }
    }

    public class SkylanderFigure
    {
        public int CharacterId { get; set; }
        public int VariantId { get; set; }
        public string Figure { get; set; }
        public string Name { get; set; }
        public string Element { get; set; }
        public string Variant { get; set; }
        public string GameOfOrigin { get; set; }
        public string Gimmick { get; set; }
        
    }


    

    public class Hats
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Trinkets
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Decorations
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Neons
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Toppers
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Shouts
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Villains
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    private static List<Hats> hatData;
    private static List<Trinkets> trinketData;
    private static List<Decorations> decorationData;
    private static List<Neons> neonData;
    private static List<Toppers> topperData;
    private static List<Shouts> shoutData;
    private static List<Villains> villainData;
    private static SkylanderListRoot skylanderData;

    static SkylandersDatabase()
    {
        string characterListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "SkylanderList.json");
        string characterJsonString = File.ReadAllText(characterListFilePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        skylanderData = JsonSerializer.Deserialize<SkylanderListRoot>(characterJsonString, options);

        string hatListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "HatList.json");
        string hatJsonString = File.ReadAllText(hatListFilePath);
        hatData = JsonSerializer.Deserialize<List<Hats>>(hatJsonString, options);

        string trinketListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "TrinketList.json");
        string trinketJsonString = File.ReadAllText(trinketListFilePath);
        trinketData = JsonSerializer.Deserialize<List<Trinkets>>(trinketJsonString, options);

        string decorationListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "VehicleDecorations.json");
        string decorationJsonString = File.ReadAllText(decorationListFilePath);
        decorationData = JsonSerializer.Deserialize<List<Decorations>>(decorationJsonString, options);

        string neonListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "VehicleNeons.json");
        string neonJsonString = File.ReadAllText(neonListFilePath);
        neonData = JsonSerializer.Deserialize<List<Neons>>(neonJsonString, options);

        string topperListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "VehicleToppers.json");
        string topperJsonString = File.ReadAllText(topperListFilePath);
        topperData = JsonSerializer.Deserialize<List<Toppers>>(topperJsonString, options);

        string shoutListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "VehicleShouts.json");
        string shoutJsonString = File.ReadAllText(shoutListFilePath);
        shoutData = JsonSerializer.Deserialize<List<Shouts>>(shoutJsonString, options);

        string villainListFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "Villains.json");
        string villainJsonString = File.ReadAllText(villainListFilePath);
        villainData = JsonSerializer.Deserialize<List<Villains>>(villainJsonString, options);
    }

    public static string GetFigureName(int characterId, int variantId)
    {
        if (characterId >= 1000 && characterId <= 1015)
        {
            characterId += 1000;
        }
        foreach (GameEntry game in skylanderData.Games)
        {
            foreach (SkylanderFigure figure in game.NormalFigures)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Figure;
                }
            }

            foreach (SkylanderFigure figure in game.Variants)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Figure;
                }
            }
        }

        return "No figure with this character and variant ID were found";
    }
    public static string GetName(int characterId, int variantId)
    {
        if(characterId >= 1000 && characterId <= 1015)
        {
            characterId += 1000;
        }
        foreach (GameEntry game in skylanderData.Games)
        {
            foreach (SkylanderFigure figure in game.NormalFigures)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Name;
                }
            }

            foreach (SkylanderFigure figure in game.Variants)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Name;
                }
            }
        }

        return "No figure with this character and variant ID were found";
    }

    public static string GetGimmick(int characterId, int variantId)
    {
        foreach (GameEntry game in skylanderData.Games)
        {
            foreach (SkylanderFigure figure in game.NormalFigures)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Gimmick;
                }
            }

            foreach (SkylanderFigure figure in game.Variants)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Gimmick;
                }
            }
        }

        return "No figure with this character and variant ID were found";
    }

    public static string GetElement(int characterId, int variantId)
    {
        foreach (GameEntry game in skylanderData.Games)
        {
            foreach (SkylanderFigure figure in game.NormalFigures)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Element;
                }
            }

            foreach (SkylanderFigure figure in game.Variants)
            {
                if (figure.CharacterId == characterId && figure.VariantId == variantId)
                {
                    return figure.Element;
                }
            }
        }

        return "No figure with this character and variant ID were found";
    }

    public static String GetHatName(int hatID)
    {
        foreach (Hats hat in hatData)
        {
            if (hat.id == hatID )
            {
                return hat.name;
            }
        }

        return "no hat with the ID " + hatID + " has been found";
    }

    public static String GetTrinketName(int trinketID)
    {
        foreach (Trinkets trinket in trinketData)
        {
            if (trinket.id == trinketID)
            {
                return trinket.name;
            }
        }

        return "no trinket with the ID " + trinketID + " has been found";
    }

    public static List<Hats> GetAllHats()
    {
        return hatData;
    }

    public static List<Trinkets> GetAllTrinkets()
    {
        return trinketData;
    }

    public static List<Decorations> GetAllDecorations()
    {
        return decorationData;
    }

    public static String GetDecorationName(int decorationID)
    {
        foreach (Decorations decoration in decorationData)
        {
            if (decoration.id == decorationID)
            {
                return decoration.name;
            }
        }

        return "no decoration with the ID " + decorationID + " has been found";
    }

    public static List<Neons> GetAllNeons()
    {
        return neonData;
    }

    public static String GetNeonName(int neonID)
    {
        foreach (Neons neon in neonData)
        {
            if (neon.id == neonID)
            {
                return neon.name;
            }
        }

        return "no neon with the ID " + neonID + " has been found";
    }

    public static List<Toppers> GetAllToppers()
    {
        return topperData;
    }

    public static String GetTopperName(int topperID)
    {
        foreach (Toppers topper in topperData)
        {
            if (topper.id == topperID)
            {
                return topper.name;
            }
        }

        return "no topper with the ID " + topperID + " has been found";
    }

    public static List<Shouts> GetAllShouts()
    {
        return shoutData;
    }

    public static String GetShoutName(int shoutID)
    {
        foreach (Shouts shout in shoutData)
        {
            if (shout.id == shoutID)
            {
                return shout.name;
            }
        }

        return "no shout with the ID " + shoutID + " has been found";
    }

    public static List<Villains> GetAllVillains()
    {
        return villainData;
    }

    public static String GetVillainName(int villainID)
    {
        foreach (Villains villain in villainData)
        {
            if (villain.id == villainID)
            {
                return villain.name;
            }
        }

        return "no villain with the ID " + villainID + " has been found";
    }
}
