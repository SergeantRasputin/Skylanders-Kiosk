using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Com.Skylanders.Kiosk
{
    
    public partial class ChallengeMainMenu : UserControl
    {
        private int SSAYear = -1;
        private int SGYear = -1;
        private int SSFYear = -1;
        private int STTYear = -1;
        private int SSCYear = -1;
        private int SIYear = -1;

        public ChallengeMainMenu()
        {
            InitializeComponent();
            RefreshList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            HashSet<int> selectedYears = new HashSet<int>
            {
                SSAYear,
                SGYear,
                SSFYear,
                STTYear,
                SSCYear,
                SIYear
            };
            selectedYears.Remove(-1);
            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "OwnedSkylanders.json");
            JsonNode root = JsonNode.Parse(File.ReadAllText(filePath));


            string[] categories = { "normalFigures", "variants", "traps", "vehicles", "CYOS" };
            JsonArray obtainedFigures = new JsonArray();
            JsonArray unobtainedFigures = new JsonArray();

            foreach (JsonNode game in root["games"].AsArray())
            {

                int year = game["year"].GetValue<int>();
                if (!(selectedYears).Contains(year)) continue;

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

                        JsonObject figureObj = new JsonObject
                        {
                            ["figureName"] = figureName,
                            ["characterName"] = characterName
                        };

                        unobtainedFigures.Add(figureObj);
                    }
                }
            }
            JsonObject outputJson = new JsonObject
            {
                ["obtainedFigures"] = obtainedFigures,
                ["unobtainedFigures"] = unobtainedFigures
            };

            string enteredName = fileName.Text.Trim();

            if (string.IsNullOrWhiteSpace(enteredName))
            {
                MessageBox.Show("Please enter a file name");
            }
            else
            {
                foreach (char invalidChar in System.IO.Path.GetInvalidFileNameChars())
                {
                    enteredName = enteredName.Replace(invalidChar.ToString(), "");
                }
                if (!enteredName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    enteredName += ".json";
                }

                string outputPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "challengeRuns", enteredName);
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(outputPath, outputJson.ToJsonString(options));
            }
            RefreshList();



        }
        

        private void WithSSA(object sender, RoutedEventArgs e)
        {
            SSAYear = 0;
        }

        private void WithSG(object sender, RoutedEventArgs e)
        {
            SGYear = 1;
        }

        private void WithSSF(object sender, RoutedEventArgs e)
        {
            SSFYear = 2;
        }

        private void WithSTT(object sender, RoutedEventArgs e)
        {
            STTYear = 3;
        }

        private void WithSSC(object sender, RoutedEventArgs e)
        {
            SSCYear = 4;
        }

        private void WithSI(object sender, RoutedEventArgs e)
        {
            SIYear = 5;
        }

        private void WithoutSSA(object sender, RoutedEventArgs e)
        {
            SSAYear = -1;
        }

        private void WithoutSG(object sender, RoutedEventArgs e)
        {
            SGYear = -1;
        }

        private void WithoutSSF(object sender, RoutedEventArgs e)
        {
            SSFYear = -1;
        }

        private void WithoutSTT(object sender, RoutedEventArgs e)
        {
            STTYear = -1;
        }

        private void WithoutSSC(object sender, RoutedEventArgs e)
        {
            SSCYear = -1;
        }

        private void WithoutSI(object sender, RoutedEventArgs e)
        {
            SIYear = -1;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedFile = "";
            if (existingRuns.SelectedItem is string selectedName)
            {
                selectedFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Resources", "challengeRuns", selectedName + ".json");
                if (Window.GetWindow(this) is ChallengeMenu parentWindow)
                {
                    parentWindow.MainContentArea.Content = new ChallengeDisplay(selectedFile);
                }
            }
        }

        private void RefreshList()
        {
            string folderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "challengeRuns");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            existingRuns.Items.Clear();

            string[] jsonFiles = Directory.GetFiles(folderPath, "*.json");

            foreach (string file in jsonFiles)
            {
                string fileName = System.IO.Path.GetFileNameWithoutExtension(file);
                if (fileName.Equals("OwnedSkylanders", StringComparison.OrdinalIgnoreCase))
                    continue;

                existingRuns.Items.Add(fileName);
            }
        }
    }
}
