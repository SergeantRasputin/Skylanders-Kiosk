using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Com.Skylanders.Kiosk
{
    public partial class Editor : Window
    {
        private DispatcherTimer refreshTimer;
        private SkylanderPortal mySkylanderPortal;

        private byte[][] region1;
        private byte[][] region2;




        public Editor(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            this.mySkylanderPortal = mySkylanderPortal;
            region1 = SkylanderPortal.GetRegion1Blocks(mySkylanderPortal.skylandersOnPortal[0]);
            region2 = SkylanderPortal.GetRegion2Blocks(mySkylanderPortal.skylandersOnPortal[0]);
        }

        private void GoldWrite(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(goldValue.Text, out ushort goldToBeWritten))
            {
                BinaryPrimitives.WriteUInt16LittleEndian(region1[0].AsSpan(0x03, 2), goldToBeWritten);
            }
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void ExperienceSave(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(experienceValue.Text, out int experienceToBeWritten))
            {
                if (experienceToBeWritten <= 33000)
                {
                    Span<byte> temp = stackalloc byte[4];
                    BinaryPrimitives.WriteUInt32LittleEndian(temp, (ushort)experienceToBeWritten);
                    temp.Slice(0, 3).CopyTo(region1[0]);
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x03, 2), (0));
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x08, 2), (0));
                }
                else if ( experienceToBeWritten <= 96500)
                {
                    Span<byte> temp = stackalloc byte[4];
                    BinaryPrimitives.WriteUInt32LittleEndian(temp, 33000);
                    temp.Slice(0, 3).CopyTo(region1[0]);
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x03, 2), (ushort)(experienceToBeWritten - 33000));
                    BinaryPrimitives.WriteUInt16LittleEndian(region2[0].AsSpan(0x08, 2), (0));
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
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void CumulativeTimeSave(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(cumulativeTimeValue.Text, out ushort timeToBeWritten))
            {
                BinaryPrimitives.WriteUInt32LittleEndian(region1[0].AsSpan(0x05, 4), timeToBeWritten);
            }
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void HatValueSave(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(hatValue.Text, out ushort hatToBeWritten))
            {
                if(hatToBeWritten <= 45)
                {
                    region1[1][0x04] = (byte)hatToBeWritten;
                    region2[0][0x05] = (byte)0;
                    region2[0][0x0C] = (byte)0;
                }
                else if(hatToBeWritten <= 89)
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
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void NicknameSave(object sender, RoutedEventArgs e)
        {
            byte[] emptyNickname = new byte[32];
            Encoding.Unicode.GetBytes(nicknameValue.Text, 0, nicknameValue.Text.Length, emptyNickname, 0);
            emptyNickname.AsSpan(0, 16).CopyTo(region1[2].AsSpan(0x0, 16));
            emptyNickname.AsSpan(16, 16).CopyTo(region1[3].AsSpan(0x0, 16));

        }

        private void LastUsedValueSave(object sender, RoutedEventArgs e)
        {
            string[] dateParts = lastUsedValue.Text.Split('.');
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

        private void HeroPointsValueSave(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(heroPointsValue.Text, out ushort heroPointsToBeWritten))
            {
                BinaryPrimitives.WriteUInt16LittleEndian(region1[4].AsSpan(0x0A, 2), heroPointsToBeWritten);
            }
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void TimesOwnerChangedValueSave(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(timesOwnerChangedValue.Text, out ushort timesOwnerChangedToBeWritten))
            {
                region1[4][0xF] =(byte)timesOwnerChangedToBeWritten;
            }
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void LastResetValueSave(object sender, RoutedEventArgs e)
        {
            string[] dateParts = lastResetValue.Text.Split('.');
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

        private void TrinketValueSave(object sender, RoutedEventArgs e)
        {
            if (ushort.TryParse(trinketValue.Text, out ushort trinketToBeWritten))
            {
                region2[0][0xD] = (byte)trinketToBeWritten;
            }
            else
            {
                MessageBox.Show("Enter an integer");
            }
        }

        private void sendWriteCommand(object sender, RoutedEventArgs e)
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

        private void Refresh(object sender, RoutedEventArgs e)
        {
            region1 = SkylanderPortal.GetRegion1Blocks(mySkylanderPortal.skylandersOnPortal[0]);
            region2 = SkylanderPortal.GetRegion2Blocks(mySkylanderPortal.skylandersOnPortal[0]);
        }
    }
}
