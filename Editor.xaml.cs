using System;
using System.Buffers.Binary;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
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
using System.Windows.Shapes;
using System.Windows.Threading;


namespace Com.Skylanders.Kiosk
{
    public partial class Editor : UserControl
    {
        private DispatcherTimer refreshTimer;
        private SkylanderPortal mySkylanderPortal;

        private byte[][] region1;
        private byte[][] region2;
        private readonly SkylanderPortal.SkylanderOnPortal figure;
        private byte[][] trap;

        private int lastStatusId = -1;




        public Editor(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            this.mySkylanderPortal = mySkylanderPortal;
            DataContext = this;
            figure = mySkylanderPortal.skylandersOnPortal[0];
            region1 = SkylanderPortal.GetRegion1Blocks(mySkylanderPortal.skylandersOnPortal[0]);
            region2 = SkylanderPortal.GetRegion2Blocks(mySkylanderPortal.skylandersOnPortal[0]);
            trap = SkylanderPortal.GetTrapBlocks(mySkylanderPortal.skylandersOnPortal[0]);
            refreshTimer = new DispatcherTimer();
            refreshTimer.Interval = TimeSpan.FromMilliseconds(200);
            refreshTimer.Tick += (sender, e) => RefreshTimer_Tick(mySkylanderPortal);
            Loaded += (_, _) => refreshTimer.Start();
            Unloaded += (_, _) => refreshTimer.Stop();
            determineFigureType();
            writingTo.Text = "Currently editing " + SkylandersDatabase.GetName(mySkylanderPortal.skylandersOnPortal[0].characterId, mySkylanderPortal.skylandersOnPortal[0].variantId);
        }
        private void RefreshTimer_Tick(SkylanderPortal mySkylanderPortal)
        {
            if (mySkylanderPortal == null) return;
            int currentStatusId = mySkylanderPortal.Status();
            if (currentStatusId != lastStatusId)
            {
                lastStatusId = currentStatusId;
                //if (!IsOriginalFigurePresent()) return;
                if (mySkylanderPortal.skylandersOnPortal == null || mySkylanderPortal.skylandersOnPortal.Count <= 0)
                    return;
                region1 = SkylanderPortal.GetRegion1Blocks(mySkylanderPortal.skylandersOnPortal[0]);
                region2 = SkylanderPortal.GetRegion2Blocks(mySkylanderPortal.skylandersOnPortal[0]);
                trap = SkylanderPortal.GetTrapBlocks(mySkylanderPortal.skylandersOnPortal[0]);
                writingTo.Text = "Currently editing " + SkylandersDatabase.GetName(mySkylanderPortal.skylandersOnPortal[0].characterId, mySkylanderPortal.skylandersOnPortal[0].variantId);
                determineFigureType();
            }
        }

        public void SaveEdits(String goldValue, String experienceValue, String cumulativeTimeValue, String hatValue, String nicknameValue, String lastUsedValue, String heroPointsValue, String timesOwnerChangedValue, String lastResetValue, String trinketValue,
                              bool[] upgrades)
        {
            //gold
            if (ushort.TryParse(goldValue, out ushort goldToBeWritten))
            {
                BinaryPrimitives.WriteUInt16LittleEndian(region1[0].AsSpan(0x03, 2), goldToBeWritten);
            }

            //xp
            if (int.TryParse(experienceValue, out int experienceToBeWritten))
            {
                if (experienceToBeWritten <= 33000)
                {
                    Span<byte> temp = stackalloc byte[4];
                    BinaryPrimitives.WriteUInt32LittleEndian(temp, (ushort)experienceToBeWritten);
                    temp.Slice(0, 3).CopyTo(region1[0]);
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x03, 2), (0));
                    BinaryPrimitives.WriteUInt32LittleEndian(region2[0].AsSpan(0x08, 4), (0));
                }
                else if (experienceToBeWritten <= 96500)
                {
                    Span<byte> temp = stackalloc byte[4];
                    BinaryPrimitives.WriteUInt32LittleEndian(temp, 33000);
                    temp.Slice(0, 3).CopyTo(region1[0]);
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x03, 2), (ushort)(experienceToBeWritten - 33000));
                    BinaryPrimitives.WriteUInt32LittleEndian(region2[0].AsSpan(0x08, 4), (0));
                    region1[1][0x06] = 0x01;
                }
                else if (experienceToBeWritten <= 197500)
                {
                    Span<byte> temp = stackalloc byte[4];
                    BinaryPrimitives.WriteUInt32LittleEndian(temp, 33000);
                    temp.Slice(0, 3).CopyTo(region1[0]);
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x03, 2), (63500));
                    BinaryPrimitives.WriteUInt32LittleEndian(region2[0].AsSpan(0x08, 4), (uint)(experienceToBeWritten - 96500));
                    region1[1][0x06] = 0x01;
                }

            }

            //hat
            if (ushort.TryParse(cumulativeTimeValue, out ushort timeToBeWritten))
            {
                BinaryPrimitives.WriteUInt32LittleEndian(region1[0].AsSpan(0x05, 4), timeToBeWritten);
            }
            if (ushort.TryParse(hatValue, out ushort hatToBeWritten))
            {
                if (hatToBeWritten <= 45)
                {
                    region1[1][0x04] = (byte)hatToBeWritten;
                    region2[0][0x05] = (byte)0;
                    region2[0][0x0C] = (byte)0;
                }
                else if (hatToBeWritten <= 89)
                {
                    region2[0][0x05] = (byte)hatToBeWritten;
                    region1[1][0x04] = (byte)0;
                    region2[0][0x0C] = (byte)0;
                    region1[1][0x06] = 0x01;
                }
                else
                {
                    region2[0][0x0C] = (byte)hatToBeWritten;
                    region2[0][0x05] = (byte)0;
                    region1[1][0x04] = (byte)0;
                    region1[1][0x06] = 0x01;
                }
            }

            //nickname
            if (nicknameValue != "")
            {
                byte[] emptyNickname = new byte[32];
                Encoding.Unicode.GetBytes(nicknameValue, 0, nicknameValue.Length, emptyNickname, 0);
                emptyNickname.AsSpan(0, 16).CopyTo(region1[2].AsSpan(0x0, 16));
                emptyNickname.AsSpan(16, 16).CopyTo(region1[3].AsSpan(0x0, 16));
            }

            //lastUsedDate
            if (lastUsedValue != "")
            {
                string[] dateParts = lastUsedValue.Split('.');
                byte minute = byte.Parse(dateParts[0]);
                byte hour = byte.Parse(dateParts[1]);
                byte day = byte.Parse(dateParts[2]);
                byte month = byte.Parse(dateParts[3]);
                ushort year = ushort.Parse(dateParts[4]);
                region1[4][0x0] = minute;
                region1[4][0x1] = hour;
                region1[4][0x2] = day;
                region1[4][0x3] = month;
                BinaryPrimitives.WriteUInt16LittleEndian(region1[4].AsSpan(0x04, 2), year);
            }

            //heroPoints
            if (ushort.TryParse(heroPointsValue, out ushort heroPointsToBeWritten))
            {
                BinaryPrimitives.WriteUInt16LittleEndian(region1[4].AsSpan(0x0A, 2), heroPointsToBeWritten);
            }

            //NumberOfTimesTheOwnerHasChanged
            if (ushort.TryParse(timesOwnerChangedValue, out ushort timesOwnerChangedToBeWritten))
            {
                region1[4][0xF] = (byte)timesOwnerChangedToBeWritten;
            }

            //lastResetdate
            if (lastResetValue != "")
            {
                string[] dateParts = lastResetValue.Split('.');
                byte minute = byte.Parse(dateParts[0]);
                byte hour = byte.Parse(dateParts[1]);
                byte day = byte.Parse(dateParts[2]);
                byte month = byte.Parse(dateParts[3]);
                ushort year = ushort.Parse(dateParts[4]);
                region1[5][0x0] = minute;
                region1[5][0x1] = hour;
                region1[5][0x2] = day;
                region1[5][0x3] = month;
                BinaryPrimitives.WriteUInt16LittleEndian(region1[5].AsSpan(0x04, 2), year);
            }

            //trinket
            if (ushort.TryParse(trinketValue, out ushort trinketToBeWritten))
            {
                region2[0][0xD] = (byte)trinketToBeWritten;
            }

            //upgrades
            ushort upgradeMask = 0;
            for (int i = 0; i < 14; i++)
            {
                if (upgrades[i])
                {
                    upgradeMask |= (ushort)(1 << i);
                }
            }
            region1[1][0x00] = (byte)(upgradeMask & 0xFF);
            region1[1][0x01] = (byte)((region1[1][0x01] & 0xFC) | ((upgradeMask >> 8) & 0x03));
            region2[0][0x06] = (byte)((region2[1][0x06] & 0xF0) | ((upgradeMask >> 10) & 0x0F));

            //region identifier
            region1[1][0x06] = 1;
        }

        public void SaveVehicleEdits(String gearbitsValue, int neonValue, int decorationValue, int topperValue, int shoutValue, bool[] upgrades)
        {
            if (ushort.TryParse(gearbitsValue, out ushort gearbitsToBeWritten))
            {
                BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x08, 2), (gearbitsToBeWritten));
            }
            region1[1][0xA] = (byte)neonValue;
            region1[1][0x8] = (byte)decorationValue;
            region1[1][0x9] = (byte)topperValue;
            region1[1][0xB] = (byte)shoutValue;

            ushort upgradeMask = 0;
            for (int i = 0; i < 10; i++)
            {
                if (upgrades[i])
                {
                    upgradeMask |= (ushort)(1 << i);
                }
            }
            region1[1][0x00] = (byte)(upgradeMask & 0xFF);
            region1[1][0x01] = (byte)((region1[1][0x01] & 0xFC) | ((upgradeMask >> 8) & 0x03));
            region1[1][0x02] = 0x00;
        }

        public void SaveTrapEdits(int VillainID0, int HatID0, int TrinketID0, String Nickname0, bool evolved0,
                                 int VillainID1, int HatID1, int TrinketID1, String Nickname1, bool evolved1,
                                 int VillainID2, int HatID2, int TrinketID2, String Nickname2, bool evolved2,
                                 int VillainID3, int HatID3, int TrinketID3, String Nickname3, bool evolved3,
                                 int VillainID4, int HatID4, int TrinketID4, String Nickname4, bool evolved4,
                                 int VillainID5, int HatID5, int TrinketID5, String Nickname5, bool evolved5,
                                 String numberCaptured, int variantID)
        {
            //All Villain IDs
            trap[1][0x0] = (byte)VillainID0;
            trap[4][0x0] = (byte)VillainID1;
            trap[7][0x0] = (byte)VillainID2;
            trap[10][0x0] = (byte)VillainID3;
            trap[13][0x0] = (byte)VillainID4;
            trap[16][0x0] = (byte)VillainID5;

            //All Hat IDs
            trap[1][0x2] = (byte)HatID0;
            trap[4][0x2] = (byte)HatID1;
            trap[7][0x2] = (byte)HatID2;
            trap[10][0x2] = (byte)HatID3;
            trap[13][0x2] = (byte)HatID4;
            trap[16][0x2] = (byte)HatID5;

            //All Trinket IDs
            trap[1][0x3] = (byte)TrinketID0;
            trap[4][0x3] = (byte)TrinketID1;
            trap[7][0x3] = (byte)TrinketID2;
            trap[10][0x3] = (byte)TrinketID3;
            trap[13][0x3] = (byte)TrinketID4;
            trap[16][0x3] = (byte)TrinketID5;

            //All Evolved Status
            trap[1][0x1] = Convert.ToByte(evolved0);
            trap[4][0x1] = Convert.ToByte(evolved1);
            trap[7][0x1] = Convert.ToByte(evolved2);
            trap[10][0x1] = Convert.ToByte(evolved3);
            trap[13][0x1] = Convert.ToByte(evolved4);
            trap[16][0x1] = Convert.ToByte(evolved5);

            //All Villain Nicknames
            SaveVillainNickname(Nickname0, 1, 2, 3);
            SaveVillainNickname(Nickname1, 4, 5, 6);
            SaveVillainNickname(Nickname2, 7, 8, 9);
            SaveVillainNickname(Nickname3, 10, 11, 12);
            SaveVillainNickname(Nickname4, 13, 14, 15);
            SaveVillainNickname(Nickname5, 16, 17, 18);

            //Villain Variant and number captured
            if (ushort.TryParse(numberCaptured, out ushort numberCapturedToBeWritten))
            {
                trap[0][0x1] = (byte)numberCapturedToBeWritten;
            }
            
            trap[0][0x7] = (byte)variantID;

        }
        private void SaveVillainNickname(String Nickname, int block1, int block2, int block3)
        {
            if (Nickname.Length > 16)
                Nickname = Nickname.Substring(0, 16);
            byte[] buffer = new byte[32];
            Encoding.Unicode.GetBytes(Nickname, 0, Nickname.Length, buffer, 0);
            Array.Copy(buffer, 0, trap[block1], 4, 12);
            Array.Copy(buffer, 12, trap[block2], 0, 16);
            Array.Copy(buffer, 28, trap[block3], 0, 4);
        }


        private void sendWriteCommand(object sender, RoutedEventArgs e)
        {
            if (mySkylanderPortal.skylandersOnPortal == null || mySkylanderPortal.skylandersOnPortal.Count <= 0)
                return;
            DetermineHowToWrite();
        }

        private bool IsOriginalFigurePresent()
        {
            if (mySkylanderPortal.skylandersOnPortal.Count == 1 && mySkylanderPortal.skylandersOnPortal[0] == figure)
                return true;

            writeStatus.Text = "Figure changed. Reopen the Editor tab.";
            determineFigureType();
            return false;
        }

        private void Refresh(object sender, RoutedEventArgs e)
        {
            RefreshTimer_Tick(mySkylanderPortal);
        }

        private void determineFigureType()
        {
            int trapHash = String.GetHashCode("Trap");
            int vehicleHash = String.GetHashCode("Vehicle");
            int CYOSHash = String.GetHashCode("CYOS");
            if (mySkylanderPortal.skylandersOnPortal == null || mySkylanderPortal.skylandersOnPortal.Count <= 0)
                return;
                int figureOnPortalHash = String.GetHashCode(SkylandersDatabase.GetGimmick(mySkylanderPortal.skylandersOnPortal[0].characterId, mySkylanderPortal.skylandersOnPortal[0].variantId));
            if (figureOnPortalHash == trapHash)
            {
                MainContentArea.Content = new TrapEditor();
            }
            else if (figureOnPortalHash == CYOSHash)
            {
                //MainContentArea.Content = new NormalFigureEditor();
            }
            else if (figureOnPortalHash == vehicleHash)
            {
                MainContentArea.Content = new VehicleEditor();
            }
            else
            {
                MainContentArea.Content = new NormalFigureEditor();
            }
        }

        private void DetermineHowToWrite()
        {
            int trapHash = String.GetHashCode("Trap");
            int vehicleHash = String.GetHashCode("Vehicle");
            int CYOSHash = String.GetHashCode("CYOS");
            int figureOnPortalHash = String.GetHashCode(SkylandersDatabase.GetGimmick(mySkylanderPortal.skylandersOnPortal[0].characterId, mySkylanderPortal.skylandersOnPortal[0].variantId));
            if (figureOnPortalHash == trapHash)
            {
                if (mySkylanderPortal.WriteTrap(mySkylanderPortal.skylandersOnPortal[0], trap) == true)
                {
                    trap = SkylanderPortal.GetTrapBlocks(mySkylanderPortal.skylandersOnPortal[0]);
                    writeStatus.Text = "Trap write successful";
                }
                else
                {
                    writeStatus.Text = "Region 1 write failure";
                }
            }
            else if (figureOnPortalHash == CYOSHash)
            {

            }
            else
            {
                if (mySkylanderPortal.WriteRegion1(mySkylanderPortal.skylandersOnPortal[0], region1) == true)
                {
                    region1 = SkylanderPortal.GetRegion1Blocks(mySkylanderPortal.skylandersOnPortal[0]);
                    writeStatus.Text = "Region 1 write successful";
                }
                else
                {
                    writeStatus.Text = "Region 1 write failure";
                }
                if (mySkylanderPortal.WriteRegion2(mySkylanderPortal.skylandersOnPortal[0], region2) == true)
                {
                    region2 = SkylanderPortal.GetRegion2Blocks(mySkylanderPortal.skylandersOnPortal[0]);
                    writeStatus.Text = "Region 2 write successful";
                }
                else
                {
                    writeStatus.Text = "Region 2 write failure";
                }
            }
        }

        public bool[] GetIsTrueTrap()
        {
            bool[] isEvolvedOrIsVariant = new bool[7];
            isEvolvedOrIsVariant[0] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x9, 0x25)[2]) == 1);
            isEvolvedOrIsVariant[1] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0xD, 0x29)[2]) == 1);
            isEvolvedOrIsVariant[2] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x11, 0x2D)[2]) == 1);
            isEvolvedOrIsVariant[3] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x15, 0x32)[2]) == 1);
            isEvolvedOrIsVariant[4] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x19, 0x35)[2]) == 1);
            isEvolvedOrIsVariant[5] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x1D, 0x39)[2]) == 1);
            isEvolvedOrIsVariant[6] = (Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetIsVillainVariant()) == 1);
            return isEvolvedOrIsVariant;
        }

        public int[] GetVillainIDs()
        {
            int[] IDs = new int[6];
            IDs[0] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x9, 0x25)[1]);
            IDs[1] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0xD, 0x29)[1]);
            IDs[2] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x11, 0x2D)[1]);
            IDs[3] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x15, 0x32)[1]);
            IDs[4] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x19, 0x35)[1]);
            IDs[5] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x1D, 0x39)[1]);
            return IDs;
        }

        public int[] GetVillainHatIDs()
        {
            int[] IDs = new int[6];
            IDs[0] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x9, 0x25)[3]);
            IDs[1] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0xD, 0x29)[3]);
            IDs[2] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x11, 0x2D)[3]);
            IDs[3] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x15, 0x32)[3]);
            IDs[4] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x19, 0x35)[3]);
            IDs[5] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x1D, 0x39)[3]);
            return IDs;
        }

        public int[] GetVillainTrinketIDs()
        {
            int[] IDs = new int[6];
            IDs[0] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x9, 0x25)[4]);
            IDs[1] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0xD, 0x29)[4]);
            IDs[2] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x11, 0x2D)[4]);
            IDs[3] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x15, 0x32)[4]);
            IDs[4] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x19, 0x35)[4]);
            IDs[5] = Convert.ToInt32(mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x1D, 0x39)[4]);
            return IDs;
        }

        public String[] GetVillainNicknames()
        {
            String[] IDs = new String[6];
            IDs[0] = mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x9, 0x25)[0].ToString();
            IDs[1] = (mySkylanderPortal.skylandersOnPortal[0].GetVillain(0xD, 0x29)[0]).ToString();
            IDs[2] = (mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x11, 0x2D)[0]).ToString();
            IDs[3] = (mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x15, 0x32)[0]).ToString();
            IDs[4] = (mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x19, 0x35)[0]).ToString();
            IDs[5] = (mySkylanderPortal.skylandersOnPortal[0].GetVillain(0x1D, 0x39)[0]).ToString();
            return IDs;
        }

        public int GetNumberCaptured ()
        {
           return mySkylanderPortal.skylandersOnPortal[0].GetNumberCaptured();
        }

        public int GetVillainVariantID()
        {
            return mySkylanderPortal.skylandersOnPortal[0].GetVillainVariantID();
        }

        public bool[] GetAllUpgrades()
        {
            return mySkylanderPortal.skylandersOnPortal[0].GetUpgrades();
        }

        public String[] GetNormalFigureData()
        {
            String[] figure = new string[10];
            figure[0] = mySkylanderPortal.skylandersOnPortal[0].GetMoney().ToString();
            figure[1] = mySkylanderPortal.skylandersOnPortal[0].GetExperience().ToString();
            figure[2] = mySkylanderPortal.skylandersOnPortal[0].GetCumulativeTime().ToString();
            figure[3] = mySkylanderPortal.skylandersOnPortal[0].GetHatId().ToString();
            figure[4] = mySkylanderPortal.skylandersOnPortal[0].GetNickname().ToString();
            figure[5] = mySkylanderPortal.skylandersOnPortal[0].GetRawLastUsedDate().ToString();
            figure[6] = mySkylanderPortal.skylandersOnPortal[0].GetHeroPoints().ToString();
            figure[7] = mySkylanderPortal.skylandersOnPortal[0].GetTimesOwnerChanged().ToString();
            figure[8] = mySkylanderPortal.skylandersOnPortal[0].GetRawLastResetDate().ToString();
            figure[9] = mySkylanderPortal.skylandersOnPortal[0].GetTrinketID().ToString();
            return figure;
        }

        public ArrayList GetVehicleData()
        {
           return mySkylanderPortal.skylandersOnPortal[0].GetVehicle();
        }

        public bool[] GetVehicleFlags()
        {
            return mySkylanderPortal.skylandersOnPortal[0].GetVehicleFlags();
        }
    }
}
