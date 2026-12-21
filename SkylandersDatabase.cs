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

    private static SkylanderListRoot skylanderData;

    static SkylandersDatabase()
    {
        string listFilePath = Path.Combine(AppContext.BaseDirectory, "Resources", "SkylanderList.json");
        string jsonString = File.ReadAllText(listFilePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        skylanderData = JsonSerializer.Deserialize<SkylanderListRoot>(jsonString, options);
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

    
}
