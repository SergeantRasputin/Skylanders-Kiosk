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
using System.Windows.Interop;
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
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        private static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
        IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        public statDisplay(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            DisplayStats(mySkylanderPortal);
            refreshTimer = new DispatcherTimer();
            refreshTimer.Interval = TimeSpan.FromMilliseconds(200);
            refreshTimer.Tick += (sender, e) => RefreshTimer_Tick(mySkylanderPortal, 50);
            refreshTimer.Start();
            this.Activated += OnWindowActivated;
            this.Deactivated += OnWindowDeactivated;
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
                Challenges.Text = "";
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
                                 //"Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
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
                                 //"Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
                                 "Figure name: " + SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId) + Environment.NewLine;
                }
                else if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == CYOSHash)
                {
                    int[] CYOSData = skylander.GetCYOSData();
                    Stats.Text = "Name: " + SkylandersDatabase.GetName(skylander.characterId, skylander.variantId) + Environment.NewLine +
                                 "Time on the portal: " + skylander.GetCumulativeTime() + Environment.NewLine +
                                 "Last place on the portal: " + skylander.GetLastUsedDate() + Environment.NewLine +
                                 "PLatform used on: " + skylander.GetPlatform() + Environment.NewLine +
                                 "Nickname: " + skylander.GetCYOSName() + Environment.NewLine +
                                 "Element: " + SkylandersDatabase.GetElement(skylander.characterId, skylander.variantId) + Environment.NewLine +
                                 "Primary Weapon: " + CYOSData[0] + Environment.NewLine + //0
                                 "Secondary Weapon: " + CYOSData[1] + Environment.NewLine + //1
                                 "Backpack: " + CYOSData[2] + Environment.NewLine + //2
                                 "Headgear: " + CYOSData[3] + Environment.NewLine + //3
                                 "Leg Guards: " + CYOSData[4] + Environment.NewLine + //4
                                 "Arm Guards: " + CYOSData[5] + Environment.NewLine + //5
                                 "Shoulder Guards: " + CYOSData[6] + Environment.NewLine + //6
                                 "Ears: " + CYOSData[7] + Environment.NewLine + //7
                                 "Lower Body Scale: " + CYOSData[8] + Environment.NewLine + 
                                 "Upper Body Scale: " + CYOSData[9] + Environment.NewLine +
                                 "Height: " + CYOSData[10] + Environment.NewLine +
                                 "Muscle Scale: " + CYOSData[11] + Environment.NewLine +
                                 "Head Scale: " + CYOSData[12] + Environment.NewLine +
                                 "Tail Width: " + CYOSData[13] + Environment.NewLine +
                                 "Head: " + CYOSData[14] + Environment.NewLine +
                                 "Torso: " + CYOSData[15] + Environment.NewLine +
                                 "Arms: " + CYOSData[16] + Environment.NewLine +
                                 "Legs: " + CYOSData[17] + Environment.NewLine +
                                 "Tail: " + CYOSData[18] + Environment.NewLine +
                                 "Head Colours: " + CYOSData[19] + ", " + CYOSData[20] + ", " + CYOSData[21] + ", " + CYOSData[22] + ", " + CYOSData[23] + ", " + Environment.NewLine +
                                 "Arm Colours: " + CYOSData[25] + ", " + CYOSData[26] + ", " + CYOSData[27] + ", " + CYOSData[28] + ", " + CYOSData[29] + ", " + Environment.NewLine +
                                 "Torso Colours: " + CYOSData[30] + ", " + CYOSData[31] + ", " + CYOSData[32] + ", " + CYOSData[33] + ", " + CYOSData[34] + ", " + Environment.NewLine +
                                 "Leg Colours: " + CYOSData[35] + ", " + CYOSData[36] + ", " + CYOSData[37] + ", " + CYOSData[38] + ", " + CYOSData[39] + ", " + Environment.NewLine +
                                 "Eye Colours: " + CYOSData[40] + ", " + CYOSData[41] + Environment.NewLine +
                                 "Tail Colours: " + CYOSData[42] + ", " + CYOSData[43] + Environment.NewLine +
                                 "Ear Colours: " + CYOSData[44] + ", " + CYOSData[45] + ", " + CYOSData[46] + Environment.NewLine +
                                 "Headgear Colour: " + CYOSData[47] + ", " + CYOSData[48] + ", " + CYOSData[49] + Environment.NewLine +
                                 "Arm Guards Colour: " + CYOSData[50] + ", " + CYOSData[51] + ", " + CYOSData[52] + Environment.NewLine +
                                 "Shoulder Guards Colour: " + CYOSData[53] + ", " + CYOSData[54] + ", " + CYOSData[55] + Environment.NewLine +
                                 "Backpack Colour: " + CYOSData[56] + ", " + CYOSData[57] + ", " + CYOSData[58] + Environment.NewLine +
                                 "Leg Guards Colour: " + CYOSData[59] + ", " + CYOSData[60] + ", " + CYOSData[61] + Environment.NewLine +
                                 "Second Power Flags: " + CYOSData[62] + Environment.NewLine +
                                 "Tertiary Power Flags: " + CYOSData[63] + Environment.NewLine +
                                 "Battle Class: " + CYOSData[64] + Environment.NewLine +
                                 "Aura Colour: " + CYOSData[65] + Environment.NewLine +
                                 "Sound Effects: " + CYOSData[66] + Environment.NewLine +
                                 "Eyes: " + CYOSData[67] + Environment.NewLine +
                                 "Catchphrase 1: " + CYOSData[68] + Environment.NewLine +
                                 "Catchphrase 2: " + CYOSData[69] + Environment.NewLine +
                                 "Music: " + CYOSData[70] + Environment.NewLine +
                                 "Voice: " + CYOSData[71] + Environment.NewLine +
                                 "Voice Filter: " + CYOSData[72] + Environment.NewLine +
                                 "Primary Power Flags: " + CYOSData[73] + Environment.NewLine;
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
                                 //"Area Sequence: " + skylander.DetermineAreaInUse() + Environment.NewLine +
                                 "Figure name: " + SkylandersDatabase.GetFigureName(skylander.characterId, skylander.variantId) + Environment.NewLine;
                    Challenges.Text = string.Join(Environment.NewLine, skylander.GetCompletedChallenges());
                }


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
        private void OnWindowActivated(object? sender, EventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        private void OnWindowDeactivated(object? sender, EventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowPos(hwnd, HWND_NOTOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            SetWindowPos(hwnd, HWND_BOTTOM, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
    }
}
