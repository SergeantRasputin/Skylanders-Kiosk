using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Shapes;
using System.Windows.Threading;


namespace Com.Skylanders.Kiosk
{
    public partial class statDisplay : Window
    {
        private DispatcherTimer refreshTimer;
        public statDisplay(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            DisplayStats(mySkylanderPortal);
            refreshTimer = new DispatcherTimer();
            refreshTimer.Interval = TimeSpan.FromMilliseconds(200);
            refreshTimer.Tick += (sender, e) => RefreshTimer_Tick(mySkylanderPortal, 50);
            refreshTimer.Start();
        }
        private int lastStatusId = -1;

        private void DisplayStats(SkylanderPortal mySkylanderPortal)
        {
            foreach (var skylander in mySkylanderPortal.skylandersOnPortal)
            {
                Stats.Text = "";
                Stats.Text = "Name: " + SkylandersDatabase.GetName(skylander.characterId, skylander.variantId) + Environment.NewLine +
                             "Nickname: " + skylander.GetNickname() + Environment.NewLine +
                             "Gold: " + skylander.GetMoney() + Environment.NewLine +
                             "Experience: " + skylander.GetExperience() + Environment.NewLine +
                             "Time on the portal: " + skylander.GetCumulativeTime() + Environment.NewLine +
                             "Last place on the portal: " + skylander.GetLastUsedDate() + Environment.NewLine +
                             "PLatform used on: " + skylander.GetPlatform() + Environment.NewLine +
                             Environment.NewLine + Environment.NewLine + Environment.NewLine +
                             "Advanced Information" + Environment.NewLine +
                             "Character ID: " + skylander.characterId + Environment.NewLine +
                             "Variant ID: " + skylander.variantId + Environment.NewLine +
                             "Hat ID: " + skylander.GetHatId() + Environment.NewLine +
                             "Deco ID: " + skylander.GetDecoId() + Environment.NewLine +
                             "Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
                             "Figure name: " + SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId) + Environment.NewLine;

                Challenges.Text = string.Join(Environment.NewLine, skylander.GetCompletedChallenges());

                Debug.WriteLine(SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId));
                string figureName = SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId);
                string PortraitImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "portrait.png");
                string FigureImagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "characters", figureName, "toy.png");

                if (System.IO.File.Exists(PortraitImagePath))
                {
                    PortraitImage.Source = new BitmapImage(new Uri(PortraitImagePath, UriKind.Absolute));
                    FigureImage.Source = new BitmapImage(new Uri(FigureImagePath, UriKind.Absolute));
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Missing image at: {PortraitImagePath}");
                    System.Diagnostics.Debug.WriteLine($"Missing image at: {FigureImagePath}");
                    PortraitImage.Source = null;
                    FigureImage.Source = null;
                }

            }
        }

        private void RefreshTimer_Tick(SkylanderPortal mySkylanderPortal, int number)
        {
            if (mySkylanderPortal == null) return;
            int currentStatusId = mySkylanderPortal.Status();
            if (currentStatusId != lastStatusId)
            {
                lastStatusId = currentStatusId;
                DisplayStats(mySkylanderPortal);
            }
        }
    }
}
