using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Com.Skylanders.Kiosk
{
    public partial class ChallengeDisplay : UserControl
    {
        private string selectedFile;
        private SkylanderPortal onPortal;

        byte[][] region1;
        byte[][] region2;
        public ChallengeDisplay(string selectedRunFile)
        {
            InitializeComponent();
            selectedFile = selectedRunFile;
        }

        private void Menu(object sender, RoutedEventArgs e)
        {
            if (ChallengeMenu.FindHost(this) is ChallengeMenu parentWindow)
            {
                parentWindow.MainContentArea.Content = new ChallengeMainMenu();
            }
        }

        private void Roll(object sender, RoutedEventArgs e)
        {
            if (ChallengeMenu.FindHost(this) is ChallengeMenu parentWindow)
            {
                onPortal = parentWindow.myPortal;
            }
            region1 = SkylanderPortal.GetRegion1Blocks(onPortal.skylandersOnPortal[0]);
            JsonNode root = JsonNode.Parse(File.ReadAllText(selectedFile));
            JsonArray unobtained = root["unobtainedFigures"].AsArray();
            JsonArray obtained = root["obtainedFigures"].AsArray();

            if (obtained.Count == 0)
            {
                MessageBox.Show("free roll");
            }
            else
            {
                foreach (var skylander in onPortal.skylandersOnPortal)
                {
                    if (skylander.GetMoney() >= 500)
                    {
                        BinaryPrimitives.WriteUInt16LittleEndian(region1[0].AsSpan(0x03, 2), (ushort)(skylander.GetMoney() - 500));
                        onPortal.WriteRegion1(onPortal.skylandersOnPortal[0], region1);
                    }
                    else
                    {
                        MessageBox.Show("Go get more gold");
                        return;
                    }
                }
            }

            if (unobtained.Count == 0)
            {
                MessageBox.Show("You've obtained everything, go collect more figures");
                return;
            }

            int randomIndex = Random.Shared.Next(unobtained.Count);
            JsonNode chosenFigure = unobtained[randomIndex];
            unobtained.RemoveAt(randomIndex);
            obtained.Add(chosenFigure);
            var collected = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(selectedFile, root.ToJsonString(collected));
            string figureName = chosenFigure["figureName"]?.GetValue<string>();
            string characterName = chosenFigure["characterName"]?.GetValue<string>();
            string figureImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "toy.png");
            if (System.IO.File.Exists(figureImagePath))
            {
                figureImage.Source = new BitmapImage(new Uri(figureImagePath, UriKind.Absolute));
            }
            reward.Text = "You got: " + characterName;
            obtainedList.Text = string.Join(Environment.NewLine, obtained.Select(item => item["characterName"]?.ToString()));
        }
    }
}
