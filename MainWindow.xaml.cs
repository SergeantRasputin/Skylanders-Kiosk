using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Com.Skylanders.Kiosk
{
    public partial class MainWindow : Window
    {
        public enum MediaState
        {
            PORTAL_INIT,
            PORTAL_IDLE,
            PORTAL_CHARACTER
        }

        private MediaState currentMediaState = MediaState.PORTAL_INIT;

        TextBlock[] skylanderNames = new TextBlock[16];
        bool displaySkylanderNames = true;

        string configFile = "KioskConfig.ini";

        int trapHash = String.GetHashCode("Trap");
        int vehicleHash = String.GetHashCode("Vehicle");
        int CYOSHash = String.GetHashCode("CYOS");

        long lastTime = NowMillis();
        public static SkylanderPortal mySkylanderPortal;
        SkylanderPortal.SkylanderOnPortal currentSkylanderPlayingMedia = null;

        int lastIdleVideo = -1;
        Random rand = new Random();

        SkylanderNameDatabase skylanderNameDatabase = new SkylanderNameDatabase("SkylanderIDs.txt");
        KioskConfig config = new KioskConfig();

        DispatcherTimer animator;

        string currentMediaSourceString = null;
        bool mediaReady = false;
        bool currentIsIdle = false;

        private static long NowMillis()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            config = new KioskConfig();
            config.LoadConfig(configFile);

            if (config.GetConfigItemString(KioskConfig.videoDirectoryConfig).GetValue().Length == 0)
            {
                config.SelectConfigVideoFolder(this);
                config.SaveConfig();
            }

            skylanderNameDatabase.CheckForVideoFiles(config.GetConfigItemString(KioskConfig.videoDirectoryConfig).GetValue());

            KioskConfig.ConfigValueInteger cfgItm = config.GetConfigItemInteger(KioskConfig.windowFullScreen);

            if (cfgItm != null)
            {
                SetFullScreen(cfgItm.GetValue() == 1);
            }

            cfgItm = config.GetConfigItemInteger(KioskConfig.displaySkylnaderNames);

            if (cfgItm != null)
            {
                displaySkylanderNames = (cfgItm.GetValue() == 1);
            }

            Width = config.GetConfigItemInteger(KioskConfig.windowSizeXConfig).GetValue();
            Height = config.GetConfigItemInteger(KioskConfig.windowSizeYConfig).GetValue();

            Title = "Kiosk";

            mySkylanderPortal = CreatePortal();
            ShowUsbLibrary();
            mySkylanderPortal.Connect();
            mySkylanderPortal.Activate();

            for (int i = 0; i < skylanderNames.Length; i++)
            {
                skylanderNames[i] = new TextBlock();
                skylanderNames[i].FontFamily = new FontFamily("Verdana");
                skylanderNames[i].FontWeight = FontWeights.Bold;
                skylanderNames[i].FontSize = 20;
                skylanderNames[i].TextAlignment = TextAlignment.Center;
                skylanderNames[i].HorizontalAlignment = HorizontalAlignment.Center;
                skylanderNames[i].Foreground = Brushes.White;
                namesStack.Children.Add(skylanderNames[i]);
            }

            animator = new DispatcherTimer(DispatcherPriority.Render);
            animator.Interval = TimeSpan.FromMilliseconds(15);
            animator.Tick += (s, args) =>
            {
                try
                {
                    Update(NowMillis());
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);
                }
            };
            animator.Start();
        }

        private SkylanderPortal CreatePortal()
        {
            Enum.TryParse(config.GetConfigItemString(KioskConfig.usbLibraryConfig).GetValue(), true, out UsbLibrary library);

            try
            {
                return new SkylanderPortal(library);
            }
            catch (Exception ex) when (library == UsbLibrary.LibUsbK && IsDllLoadError(ex))
            {
                MessageBox.Show("Could not load libusbK, using HidApi instead.\n\n" + ex.Message);
                return new SkylanderPortal(UsbLibrary.HidApi);
            }
        }

        private static bool IsDllLoadError(Exception ex)
        {
            return ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is BadImageFormatException;
        }

        private void ShowUsbLibrary()
        {
            UsbHidApi.IsChecked = mySkylanderPortal.Library == UsbLibrary.HidApi;
            UsbLibUsbK.IsChecked = mySkylanderPortal.Library == UsbLibrary.LibUsbK;
        }

        private void UsbLibrary_Click(object sender, RoutedEventArgs e)
        {
            UsbLibrary library = sender == UsbLibUsbK ? UsbLibrary.LibUsbK : UsbLibrary.HidApi;

            if (mySkylanderPortal == null || library == mySkylanderPortal.Library)
                return;

            Navigation.SelectedIndex = 0;

            try
            {
                mySkylanderPortal.SwitchLibrary(library);
                currentSkylanderPlayingMedia = null;
                config.GetConfigItemString(KioskConfig.usbLibraryConfig).SetValue(mySkylanderPortal.Library.ToString());
                config.SaveConfig();
            }
            catch (Exception ex) when (IsDllLoadError(ex))
            {
                ShowUsbLibrary();
                MessageBox.Show("Could not switch to " + library + ".\n\n" + ex.Message);
            }

            ShowUsbLibrary();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                config.GetConfigItemInteger(KioskConfig.windowFullScreen).SetValue(IsFullScreen() ? 1 : 0);
                config.GetConfigItemInteger(KioskConfig.displaySkylnaderNames).SetValue(IsFullScreen() ? 1 : 0);
                config.SaveConfig();
            }
            catch (IOException ex)
            {
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                if (mySkylanderPortal != null)
                {
                    mySkylanderPortal.Shutdown();
                }
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs keyEvent)
        {
            if (Navigation.SelectedIndex != 0) 
                return;
            if (keyEvent.Key == Key.Space)
            {
                if (mediaReady)
                {
                    Debug.WriteLine(currentMediaSourceString);
                    Debug.WriteLine(mediaView.Position);
                    Debug.WriteLine(mediaView.NaturalDuration);

                    MessageBox.Show("Portal Status = " + mySkylanderPortal.Status() + " either wait or restart the kiosk");

                    mediaView.Position = TimeSpan.Zero;
                }
            }
            else if (keyEvent.Key == Key.C) //allows you to change the video directory
            {
                config.SelectConfigVideoFolder(this);
                skylanderNameDatabase.CheckForVideoFiles(config.GetConfigItemString(KioskConfig.videoDirectoryConfig).GetValue());
            }
            else if (keyEvent.Key == Key.F) // toggles full screen
            {
                SetFullScreen(!IsFullScreen());
            }
            else if (keyEvent.Key == Key.Add) //raises the volume
            {
                KioskConfig.ConfigValueDouble cfgItm = config.GetConfigItemDouble(KioskConfig.mediaVolumeConfig);
                if (cfgItm != null)
                {
                    cfgItm.SetValue(Math.Min(1.0, cfgItm.GetValue() + 0.1));
                    mediaView.Volume = cfgItm.GetValue();
                }
            }
            else if (keyEvent.Key == Key.Subtract) //loweres the volume
            {
                KioskConfig.ConfigValueDouble cfgItm = config.GetConfigItemDouble(KioskConfig.mediaVolumeConfig);
                if (cfgItm != null)
                {
                    cfgItm.SetValue(Math.Max(0, cfgItm.GetValue() - 0.1));
                    mediaView.Volume = cfgItm.GetValue();
                }
            }
            else if (keyEvent.Key == Key.T)
            {
                Navigation.Visibility = Navigation.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
            }
            else if (keyEvent.Key == Key.Tab) // toggles the list of figure currently on the portal
            {
                displaySkylanderNames = !displaySkylanderNames;
                keyEvent.Handled = true; 
            }
            else if (keyEvent.Key == Key.Down) // goes down the list
            {
                int index = mySkylanderPortal.skylandersOnPortal.IndexOf(currentSkylanderPlayingMedia);
                if (index != -1)
                {
                    index = (index + 1) % mySkylanderPortal.skylandersOnPortal.Count;
                    currentSkylanderPlayingMedia = mySkylanderPortal.skylandersOnPortal[index];
                    UpdateDisplaySkylander(true);
                }
            }
            else if (keyEvent.Key == Key.Up) //goes up the list
            {
                int index = mySkylanderPortal.skylandersOnPortal.IndexOf(currentSkylanderPlayingMedia);
                if (index != -1)
                {
                    index = (index - 1);
                    if (index < 0)
                        index = mySkylanderPortal.skylandersOnPortal.Count - 1;

                    currentSkylanderPlayingMedia = mySkylanderPortal.skylandersOnPortal[index];
                    UpdateDisplaySkylander(false);
                }
            }
            
        }

        void UpdateDisplayNames()
        {
            for (int textIndex = 0; textIndex < skylanderNames.Length; textIndex++)
            {
                skylanderNames[textIndex].Foreground = Brushes.White;
                if (textIndex < mySkylanderPortal.skylandersOnPortal.Count)
                {
                    SkylanderPortal.SkylanderOnPortal skylander = mySkylanderPortal.skylandersOnPortal[textIndex];

                    if (skylander != null)
                    {
                        SkylanderNameDatabase.SkylanderEntry nameEntry =
                            skylanderNameDatabase.GetSkylanderEntry(skylander.characterId, skylander.variantId);

                        if (nameEntry != null)
                        {
                            skylanderNames[textIndex].Text = SkylandersDatabase.GetName(skylander.characterId, skylander.variantId) + " " + skylander.GetMoney();
                            skylanderNames[textIndex].Foreground =
                                (nameEntry.GetHasVideo() == SkylanderNameDatabase.SkylanderEntry.VideoFileStatus.MISSING
                                    ? Brushes.IndianRed : Brushes.LimeGreen);
                        }
                        else
                        {
                            skylanderNames[textIndex].Text = "Unknown Skylander " + skylander.characterId + " " + skylander.variantId;
                        }

                        if (skylander == currentSkylanderPlayingMedia)
                        {
                            skylanderNames[textIndex].Foreground = Brushes.Green;
                        }
                    }
                    else
                    {
                        skylanderNames[textIndex].Text = "";
                    }
                }
                else
                {
                    skylanderNames[textIndex].Text = "";
                }
            }
        }

        async Task Update(long time)
        {
            long currentTime = NowMillis();

            mySkylanderPortal.MonitorConnection();

            if (mediaReady)
            {
                mediaView.Volume = config.GetConfigItemDouble(KioskConfig.mediaVolumeConfig).GetValue();

                mediaView.Play();
            }

            groupDisplayName.Visibility = displaySkylanderNames ? Visibility.Visible : Visibility.Hidden;

            if (!mySkylanderPortal.PortalConnected)
            {
                Title = "Skylanders Kiosk " + "(Portal Not Connected)";
                Idle();
            }

            if (currentTime - lastTime < 50)
            {
                return;
            }

            foreach (var skylander in mySkylanderPortal.skylandersOnPortal)
            {
                if(String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == trapHash)
                {
                    var newEntry = new SkylanderCollectionTracker.Trap { CharacterId = skylander.characterId,
                        VariantId = skylander.variantId,
                        nickname = (string)skylander.GetVillain(0x9, 0x25)[0],
                        HatId = (int)(skylander.GetVillain(0x9, 0x25)[3]),
                        trinketId = (int)(skylander.GetVillain(0x9, 0x25)[4]),
                        villainId = (int)(skylander.GetVillain(0x9, 0x25)[1]),
                        isEvolved = (int)(skylander.GetVillain(0x9, 0x25)[2]),
                        decoId = skylander.GetDecoId(),
                        Character = SkylandersDatabase.GetName(skylander.characterId, skylander.variantId)};

                    await SkylanderCollectionTracker.SaveFigureData(skylander.GetYearCode(),
                        skylander.GetDecoId(),
                        newEntry,
                        String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)));
                }
                else if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == vehicleHash)
                {
                    var newEntry = new SkylanderCollectionTracker.Vehicle { CharacterId = skylander.characterId,
                        VariantId = skylander.variantId,
                        vehicleFlags = skylander.GetVehicleFlags(),
                        SSCRXP = (int)skylander.GetVehicle()[0], vehicleDecoration = (int)skylander.GetVehicle()[1],
                        vehicleTopper = (int)skylander.GetVehicle()[2], vehicleNeon = (int)skylander.GetVehicle()[3],
                        vehicleShout = (int)skylander.GetVehicle()[4], gearbits = (int)skylander.GetVehicle()[5],
                        Character = SkylandersDatabase.GetName(skylander.characterId, skylander.variantId)};

                    await SkylanderCollectionTracker.SaveFigureData(skylander.GetYearCode(), skylander.GetDecoId(), newEntry, String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)));
                }
                else if (String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)) == CYOSHash)
                {
                    int[] CYOSData = skylander.GetCYOSData();
                    var newEntry = new SkylanderCollectionTracker.CYOS
                    {
                        CharacterId = skylander.characterId,
                        VariantId = skylander.variantId,
                        Gold = skylander.GetMoney(),
                        cumulativeTime = skylander.GetCumulativeTime(),
                        platform = skylander.GetPlatform(),
                        element = skylander.GetCYOSElement(),
                        nickname = skylander.GetCYOSName(),
                        LastUsedDate = skylander.GetLastUsedDate(),
                        numberOFTimesOWnerChanged = skylander.GetTimesOwnerChanged(),
                        LastResetDate = skylander.GetLastResetDate(),
                        primaryWeapon = CYOSData[0],
                        secondaryWeapon = CYOSData[1],
                        backpack = CYOSData[2],
                        headgear = CYOSData[3],
                        legGuards = CYOSData[4],
                        armGuards = CYOSData[5],
                        shoulderGuards = CYOSData[6],
                        ears = CYOSData[7],
                        lowerBodyScale = CYOSData[8],
                        upperBodyScale = CYOSData[9],
                        height = CYOSData[10],
                        muscleScale = CYOSData[11],
                        headScale = CYOSData[12],
                        tailWidth = CYOSData[13],
                        head = CYOSData[14],
                        torso = CYOSData[15],
                        arms = CYOSData[16],
                        legs = CYOSData[17],
                        tail = CYOSData[18],
                        headColour1 = CYOSData[19],
                        headColour2 = CYOSData[20],
                        headColour3 = CYOSData[21],
                        headColour4 = CYOSData[22],
                        headColour5 = CYOSData[23],
                        earColourUnused = CYOSData[24],
                        armColour1 = CYOSData[25],
                        armColour2 = CYOSData[26],
                        armColour3 = CYOSData[27],
                        armColour4 = CYOSData[28],
                        armColour5 = CYOSData[29],
                        torsoColour1 = CYOSData[30],
                        torsoColour2 = CYOSData[31],
                        torsoColour3 = CYOSData[32],
                        torsoColour4 = CYOSData[33],
                        torsoColour5 = CYOSData[34],
                        legColour1 = CYOSData[35],
                        legColour2 = CYOSData[36],
                        legColour3 = CYOSData[37],
                        legColour4 = CYOSData[38],
                        legColour5 = CYOSData[39],
                        eyeColour1 = CYOSData[40],
                        eyeColour2 = CYOSData[41],
                        tailColour1 = CYOSData[42],
                        tailColour2 = CYOSData[43],
                        earColour1 = CYOSData[44],
                        earColour2 = CYOSData[45],
                        earColour3 = CYOSData[46],
                        headgearColour1 = CYOSData[47],
                        headgearColour2 = CYOSData[48],
                        headgearColour3 = CYOSData[49],
                        armGuardsColour1 = CYOSData[50],
                        armGuardsColour2 = CYOSData[51],
                        armGuardsColour3 = CYOSData[52],
                        shoulderGuardsColour1 = CYOSData[53],
                        shoulderGuardsColour2 = CYOSData[54],
                        shoulderGuardsColour3 = CYOSData[55],
                        backpackColour1 = CYOSData[56],
                        backpackColour2 = CYOSData[57],
                        backpackColour3 = CYOSData[58],
                        legGuardsColour1 = CYOSData[59],
                        legGuardsColour2 = CYOSData[60],
                        legGuardsColour3 = CYOSData[61],
                        secondPowerFlags = CYOSData[62],
                        tertiaryPowerFlags = CYOSData[63],
                        battleClass = CYOSData[64],
                        aura = CYOSData[65],
                        soundEffects = CYOSData[66],
                        eyes = CYOSData[67],
                        catchphrase1 = CYOSData[68],
                        catchphrase2 = CYOSData[69],
                        music = CYOSData[70],
                        voice = CYOSData[71],
                        primaryPowerFlags = CYOSData[72],
                        Character = SkylandersDatabase.GetName(skylander.characterId, skylander.variantId)
                    };
                    await SkylanderCollectionTracker.SaveFigureData(skylander.GetYearCode(), skylander.GetDecoId(), newEntry, String.GetHashCode(SkylandersDatabase.GetGimmick(skylander.characterId, skylander.variantId)));
                }
                else
                {
                    var newEntry = new SkylanderCollectionTracker.SkylanderData { CharacterId = skylander.characterId,
                        VariantId = skylander.variantId,
                        Xp = skylander.GetExperience(),
                        Gold = skylander.GetMoney(),
                        HatId = skylander.GetHatId(),
                        decoId = skylander.GetDecoId(),
                        cumulativeTime = skylander.GetCumulativeTime(),
                        //areaSequence = skylander.DetermineAreaInUse(),
                        platform = skylander.GetPlatform(),
                        nickname = skylander.GetNickname(),
                        LastUsedDate = skylander.GetLastUsedDate(),
                        completedHeroics = skylander.GetCompletedChallenges(),
                        Character = SkylandersDatabase.GetName(skylander.characterId, skylander.variantId)
                    };

                    await SkylanderCollectionTracker.SaveFigureData(skylander.GetYearCode(), skylander.GetDecoId(), newEntry, 0);
                }
            }

            if (!mySkylanderPortal.UpdateStatus())
            {
                return;
            }

            int numOnPortal = mySkylanderPortal.UpdateSkylandersOnPortal();

            lastTime = currentTime;

            if (numOnPortal == 0 || !mySkylanderPortal.PortalConnected)
            {
                if (currentMediaState != MediaState.PORTAL_IDLE)
                {
                    Idle();
                }
            }
            else
            {
                SelectMedia();
            }

            Title = "Skylanders Kiosk " + "(Portal Connected (" + numOnPortal + "))";
        }

        void SetupMediaPlayer(string mediaURL)
        {
            currentMediaSourceString = mediaURL;
            mediaReady = false;

            mediaView.Stop();
            mediaView.Close();

            mediaView.Source = new Uri(mediaURL);
            mediaView.Stretch = Stretch.Fill;
            mediaView.Play();
        }

        void UpdateDisplaySkylander(bool searchDown)
        {
            if (!mySkylanderPortal.skylandersOnPortal.Contains(currentSkylanderPlayingMedia))
            {
                currentSkylanderPlayingMedia = null;
            }

            if (mySkylanderPortal.skylandersOnPortal.Count != 0)
            {
                SkylanderPortal.SkylanderOnPortal startSkylander =
                    (currentSkylanderPlayingMedia == null ? mySkylanderPortal.skylandersOnPortal[0] : currentSkylanderPlayingMedia);
                SkylanderPortal.SkylanderOnPortal currentSkylander = null;
                int index = mySkylanderPortal.skylandersOnPortal.IndexOf(startSkylander);

                while (startSkylander != currentSkylander)
                {
                    if (currentSkylander == null)
                    {
                        currentSkylander = startSkylander;
                    }

                    FileInfo videoFile = GetVideoFileForSkylander(currentSkylander);

                    if (videoFile != null)
                    {
                        string url = new Uri(videoFile.FullName).ToString();

                        if (currentSkylander == currentSkylanderPlayingMedia
                            && currentMediaSourceString != null
                            && currentMediaSourceString.Contains(url))
                            break;

                        currentIsIdle = false;
                        SetupMediaPlayer(url);

                        currentSkylanderPlayingMedia = currentSkylander;
                        currentMediaState = MediaState.PORTAL_CHARACTER;

                        break;
                    }

                    if (searchDown)
                    {
                        index = (index + 1) % mySkylanderPortal.skylandersOnPortal.Count;
                    }
                    else
                    {
                        index = index - 1;
                        if (index < 0)
                        {
                            index = mySkylanderPortal.skylandersOnPortal.Count - 1;
                        }
                    }
                    currentSkylander = mySkylanderPortal.skylandersOnPortal[index];
                }
            }

            UpdateDisplayNames();
        }

        FileInfo GetVideoFileForSkylander(SkylanderPortal.SkylanderOnPortal skylander)
        {
            SkylanderNameDatabase.SkylanderEntry se =
                skylanderNameDatabase.GetSkylanderEntry(skylander.characterId, skylander.variantId);

            if (se == null || se.GetHasVideo() == SkylanderNameDatabase.SkylanderEntry.VideoFileStatus.MISSING)
            {
                return null;
            }

            FileInfo selectedFile = new FileInfo(
                config.GetConfigItemString(KioskConfig.videoDirectoryConfig).GetValue() + "\\" + se.GetVideoFilename());

            if (!selectedFile.Exists)
            {
                return null;
            }

            return selectedFile;
        }

        void SelectMedia()
        {
            UpdateDisplaySkylander(true);
        }

        void Idle()
        {
            if (currentMediaState == MediaState.PORTAL_IDLE)
                return;

            UpdateDisplayNames();

            currentMediaState = MediaState.PORTAL_IDLE;

            int nextVideo = rand.Next(3) + 1;
            while (nextVideo == lastIdleVideo)
            {
                nextVideo = rand.Next(3) + 1;
            }

            lastIdleVideo = nextVideo;
            string file = "\\" + nextVideo + ".mp4";

            FileInfo selectedFile = new FileInfo(
                config.GetConfigItemString(KioskConfig.videoDirectoryConfig).GetValue() + file);

            string url = new Uri(selectedFile.FullName).ToString();

            currentIsIdle = true;
            SetupMediaPlayer(url);
        }


        private void MediaView_MediaOpened(object sender, RoutedEventArgs e)
        {
            mediaReady = true;
            mediaView.Play();

            Debug.WriteLine(currentMediaSourceString);
            Debug.WriteLine(mediaView.Position);
            Debug.WriteLine(mediaView.NaturalDuration);
        }

        private void MediaView_MediaEnded(object sender, RoutedEventArgs e)
        {
            if (currentIsIdle)
            {
                currentMediaState = MediaState.PORTAL_INIT;
                Idle();
            }
            else
            {
                mediaView.Position = TimeSpan.Zero;
                mediaView.Play();
            }
        }

        private void MediaView_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            Debug.WriteLine("OnError:" + (e.ErrorException != null ? e.ErrorException.Message : "unknown"));
            if (currentMediaSourceString != null)
            {
                SetupMediaPlayer(currentMediaSourceString);
            }
        }


        private bool IsFullScreen()
        {
            return WindowStyle == WindowStyle.None && WindowState == WindowState.Maximized;
        }

        private void SetFullScreen(bool full)
        {
            if (full)
            {
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
                Topmost = true;
            }
            else
            {
                Topmost = false;
                WindowStyle = WindowStyle.SingleBorderWindow;
                WindowState = WindowState.Normal;
                ResizeMode = ResizeMode.NoResize;
            }
        }

        private ChallengeMenu challenges;

        private void Navigate(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (Page == null || e.OriginalSource != Navigation) 
                return;

            bool portal = Navigation.SelectedIndex == 0;
            PortalView.Visibility = portal ? Visibility.Visible : Visibility.Collapsed;
            Page.Visibility = portal ? Visibility.Collapsed : Visibility.Visible;
            Page.Child = Navigation.SelectedIndex switch
            {
                1 => new statDisplay(mySkylanderPortal),
                2 when mySkylanderPortal.skylandersOnPortal.Count == 1 => new Editor(mySkylanderPortal),
                2 => new System.Windows.Controls.TextBlock
                {
                    Text = "Place one figure on the portal, then reopen the Editor tab.",
                    Margin = new Thickness(20)
                },
                3 => new CollectionViewer(),
                4 => challenges ??= new ChallengeMenu(mySkylanderPortal),
                _ => null
            };
        }
    }
}
