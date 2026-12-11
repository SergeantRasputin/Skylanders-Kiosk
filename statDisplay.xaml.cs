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
            int trapHash = String.GetHashCode("Trap");
            int vehicleHash = String.GetHashCode("Vehicle");
            int CYOSHash = String.GetHashCode("CYOS");
            foreach (var skylander in mySkylanderPortal.skylandersOnPortal)
            {
                Stats.Text = "";
                if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == trapHash)
                {
                    Stats.Text = "Name: " + SkylandersDatabase.GetName(skylander.characterId, skylander.variantId) + Environment.NewLine +
                                 "Nickname: " + skylander.GetVillain(0x9, 0x25)[0] + Environment.NewLine +
                                 "Is this villain evolved: " + skylander.GetVillain(0x9, 0x25)[2] + Environment.NewLine +
                                 "Trapped Villain: " + skylander.GetVillain(0x9, 0x25)[1] + Environment.NewLine +
                                 "Equiped Trinket: " + skylander.GetVillain(0x9, 0x25)[4] + Environment.NewLine +
                                 "Equiped Hat" + skylander.GetVillain(0x9, 0x25)[3] + Environment.NewLine +
                                 Environment.NewLine + Environment.NewLine + Environment.NewLine +
                                 "Advanced Information" + Environment.NewLine +
                                 "Character ID: " + skylander.characterId + Environment.NewLine +
                                 "Variant ID: " + skylander.variantId + Environment.NewLine +
                                 "Deco ID: " + skylander.GetDecoId() + Environment.NewLine +
                                 "Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
                                 "Figure name: " + SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId) + Environment.NewLine;
                }
                else if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == vehicleHash)
                {
                    Stats.Text = "Name: " + SkylandersDatabase.GetName(skylander.characterId, skylander.variantId) + Environment.NewLine +
                                 "Time on the portal: " + skylander.GetCumulativeTime() + Environment.NewLine +
                                 "Last place on the portal: " + skylander.GetLastUsedDate() + Environment.NewLine +
                                 "PLatform used on: " + skylander.GetPlatform() + Environment.NewLine +
                                 "SuperChargers Racing experience " + skylander.GetVehicle()[0] + Environment.NewLine +
                                 "Vehicle flags: " + string.Join(", ", skylander.GetVehicleFlags()) + Environment.NewLine +
                                 "Vehicle decoration: " + skylander.GetVehicle()[1] + Environment.NewLine +
                                 "Vehicle topper: " + skylander.GetVehicle()[2] + Environment.NewLine +
                                 "Vehicle neon: " + skylander.GetVehicle()[3] + Environment.NewLine +
                                 "Vehicle shout: " + skylander.GetVehicle()[4] + Environment.NewLine +
                                 "Gearbits: " + skylander.GetVehicle()[5] + Environment.NewLine +
                                 Environment.NewLine + Environment.NewLine + Environment.NewLine +
                                 "Advanced Information" + Environment.NewLine +
                                 "Character ID: " + skylander.characterId + Environment.NewLine +
                                 "Variant ID: " + skylander.variantId + Environment.NewLine +
                                 "Deco ID: " + skylander.GetDecoId() + Environment.NewLine +
                                 "Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
                                 "Figure name: " + SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId) + Environment.NewLine;
                }
                else if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == CYOSHash)
                {
                    
                }
                else
                {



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
                }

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
