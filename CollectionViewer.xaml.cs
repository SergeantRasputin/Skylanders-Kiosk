using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json.Nodes;

namespace Com.Skylanders.Kiosk
{
    public partial class CollectionViewer : Window
    {

        public class SkylanderButton
        {
            public int Year { get; set; }
            public string GameName { get; set; }
            public string CharacterName { get; set; }
            public string FigureName { get; set; }
            public string ImagePath { get; set; }
            public int CharacterId { get; set; }
            public int VariantId { get; set; }
            public string Nickname { get; set; }
            public int Gold { get; set; }
            public int Xp { get; set; }
            public string DisplayTitle => !string.IsNullOrWhiteSpace(Nickname) ? Nickname : CharacterName;
        }

        public CollectionViewer()
        {
            
            InitializeComponent();
            GetImageButtons();
        }

        public void GetImageButtons()
            {
            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "OwnedSkylanders.json");
            JsonNode root = JsonNode.Parse(File.ReadAllText(filePath));


            string[] categories = { "normalFigures", "variants", "traps", "vehicles", "CYOS" };
            var buttonList = new List<SkylanderButton>();

            foreach (JsonNode game in root["games"].AsArray())
            {

                int year = game["year"].GetValue<int>();
                string gameTitle = GetGameTitle(year);

                foreach (string category in categories)
                {
                    JsonArray items = game[category]?.AsArray();
                    if (items == null) continue;

                    foreach (JsonNode figure in items)
                    {
                        int characterId = figure["characterId"].GetValue<int>();
                        int variantId = figure["variantId"].GetValue<int>();
                        string figureName = SkylandersDatabase.GetFigureName(characterId, variantId);
                        string characterName = SkylandersDatabase.GetName(characterId, variantId);
                        string fullImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "hero-mobile.jpg");
                        string nickname = figure["nickname"]?.GetValue<string>() ?? "";
                        int gold = figure["gold"]?.GetValue<int>() ?? 0;
                        int xp = figure["xp"]?.GetValue<int>() ?? 0;

                        if (characterId < 1000 || characterId >= 1015)
                        {
                            if (!File.Exists(fullImagePath))
                            {
                                fullImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "portrait.png");
                                if (!File.Exists(fullImagePath))
                                {
                                    fullImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "toy.png");
                                }
                            }


                            buttonList.Add(new SkylanderButton
                            {
                                Year = year,
                                CharacterName = characterName,
                                GameName = gameTitle,
                                FigureName = figureName,
                                ImagePath = fullImagePath,
                                CharacterId = characterId,
                                VariantId = variantId,
                                Nickname = nickname,
                                Gold = gold,
                                Xp = xp
                            });
                        }

                        

                    }
                }
            }

            var sortedList = buttonList
            .OrderBy(b => b.Year)
            .ThenBy(b => b.CharacterId)
            .ThenBy(b => b.VariantId)
            .ToList();
            var sortedByGame = System.Windows.Data.CollectionViewSource.GetDefaultView(sortedList);
            sortedByGame.GroupDescriptions.Add(new System.Windows.Data.PropertyGroupDescription("GameName"));

            
            Collection.ItemsSource = sortedByGame;
        }

        private string GetGameTitle(int year) => year switch
        {
            0 => "Skylanders: Spyro's Adventure",
            1 => "Skylanders: Giants",
            2 => "Skylanders: SWAP Force",
            3 => "Skylanders: Trap Team",
            4 => "Skylanders: SuperChargers",
            5 => "Skylanders: Imaginators",
            _ => "Other Skylanders"
        };

        private void SkylanderButton_Click(object sender, RoutedEventArgs e)
        {
           
        }

    }
}
