using System;
using System.Buffers.Binary;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Com.Skylanders.Kiosk
{
    public class SkylanderPortal
    {
        static int portalVendorId = 0x1430;
        static int portalProductId = 0x150;

        IPortalTransport transport;
        bool portalConnected = false;

        int lastSkylanderIndex = -1;
        int lastStatusRequest = -1;
        int lastReadSkylandersRequest = 0;

        long lastMonitor = 0;

        static string[] heroicChallenges = [
            "Chompy Chomp-Down",
            "This Bomb's for You",
            "Jump For It!",
            "Where Art Thou, Paintings",
            "Lair of the Giant Spiders",
            "Fight, Teleport, Fight Some More!",
            "The Three Teleporters",
            "Stop, Sheep Thieves!",
            "Mining for Charms",
            "Dungeoness Creeps",
            "Mining is the Key",
            "Mission Achomplished",
            "Pod Gauntlet",
            "Time's A-Wastin'",
            "Save the Purple Chompies!",
            "Spawner Cave",
            "Arachnid Antechamber",
            "Hobson's Choice",
            "Isle of the Automatons",
            "You Break It, You Buy It!",
            "Minefield Mishap",
            "Lobs O' Fun",
            "Spell Punked!",
            "Charm Hunt",
            "Flip the Script",
            "You've Stolen My Hearts!",
            "Bombs to the Walls",
            "Operation: Sheep Freedom",
            "Jailbreak!",
            "Environmentally Unfriendly",
            "Chemical Cleanup",
            "Break the Cats",

            "Flame Pirates on Ice",
            "Skylands Salute",
            "S.A.B.R.I.N.A.",
            "The Sky is Falling",
            "Nort's Winter Classic",
            "Break the Fakes!",
            "Baking with Batterson",
            "Blobber's Folly",
            "empty",
            "empty",
            "empty",
            "empty",
            "empty",
            "empty",
            "Delivery Day",
            "Give a Hoot",
            "Zombie Dance Party",
            "Shepherd's Pie",
            "Watermelon's Eleven",
            "A Real Goat Getter",
            "Wooly Bullies",
            "The Great Pancake Slalom",
            "Shoot First, Shoot Later",
            "The King's Breech"
        ];

        static string[] allVehicleFlags = [
            "Shield level 1",
            "Shield level 2",
            "Shield level 3",
            "Shield level 4",
            "Shield level 5",
            "Weapon level 1",
            "Weapon level 2",
            "Weapon level 3",
            "Weapon level 4",
            "Weapon level 5"
        ];

        internal bool PortalConnected { get { return portalConnected; } }

        private static long NowMillis()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public class SkylanderOnPortal
        {
            internal int characterId = -1;
            internal int variantId = -1;
            internal int index = -1;
            internal int areaOffset = 0;

            internal int GetYearCode() { return (variantId >> 0xC); }
            internal int GetIsReposed() { return ((variantId >> 0xB) & 0x1); }
            internal int GetIsInGameVariant() { return ((variantId >> 0xA) & 0x1); }
            internal int GetHasLightCoreTech() { return ((variantId >> 0x9) & 0x1); }
            internal int GetIsSuperCharger() { return ((variantId >> 0xb) & 0x1); }
            internal int GetDecoId() { return variantId & 0xFF; }

            bool HasBeenReset()
            {
                byte[] decryptedBlockA = decryptedBlocks[0x8];
                byte[] decryptedBlockB = decryptedBlocks[0x24];

                if (decryptedBlockA[9] == decryptedBlockB[9])
                {
                    return true;
                }

                return false;
            }
            internal bool HasRegion2()
            {
                byte[] block = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                return (block[0x06] & 1) != 0;
            }

            internal int GetMoney() //can be used for CYOS and normal figures
            {
                if (HasBeenReset())
                {
                    return 0;
                }

                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                return (decryptedBlock[0x4] << 8) | decryptedBlock[0x3];
            }
            internal int GetExperience()
            {
                if (HasBeenReset())
                {
                    return 0;
                }

                byte[] decryptedBlock2011 = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                byte[] decryptedBlock20122013 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                int total2011 = (decryptedBlock2011[0x2] << 16) | (decryptedBlock2011[0x1] << 8) | (decryptedBlock2011[0x0]);
                int total2012 = (decryptedBlock20122013[0x4] << 8 | decryptedBlock20122013[0x3]);
                int Total2013 = (decryptedBlock20122013[0xB] << 24) | (decryptedBlock20122013[0xA] << 16) | (decryptedBlock20122013[0x9] << 8) | decryptedBlock20122013[0x8];
                return total2011 + total2012 + Total2013;
            }
            internal int GetCumulativeTime() //For vehicles and normal figures and CYOS
            {
                if (HasBeenReset())
                {
                    return 0;
                }

                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                return (((decryptedBlock[0x8] << 8) | decryptedBlock[0x7] << 8) | decryptedBlock[0x6] << 8 | decryptedBlock[0x5]);
            }
            internal int GetPlatform() //needs updating so it uses the other platform fields but then should be able to be used for vehicles and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                return (decryptedBlock[0x3]);
            }
            internal int GetHatId()
            {
                if (HasBeenReset())
                {
                    return 0;
                }

                byte[] decryptedBlock2011 = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                int hatId2011 = (decryptedBlock2011[0x5] << 8 | decryptedBlock2011[0x4]);

                byte[] decryptedBlock2012 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                int hatId2012 = (decryptedBlock2012[0x5]);

                byte[] decryptedBlock20132014 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                int hatId20132014 = (decryptedBlock20132014[0xC]);

                byte[] decryptedBlock2015 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                int hatId2015 = (decryptedBlock2015[0xE]);

                if (hatId2011 > 0)
                {
                    return hatId2011;
                }
                if (!HasRegion2())
                {
                    return 0;
                }
                if (hatId2012 > 0)
                {
                    return hatId2012;
                }
                if (hatId20132014 > 0)
                {
                    return hatId20132014;
                }
                else
                {
                    return hatId2015 > 0 ? hatId2015 + 256 : 0;
                }
            }

            internal string GetNickname()
            {
                byte[] decryptedBlockHalf1 = decryptedBlocks[DetermineBlockToRead(0xA, 0x26)];
                string nickname = System.Text.Encoding.Unicode.GetString(decryptedBlockHalf1);
                return nickname.TrimEnd('\0');
            }
            internal string GetLastUsedDate() //can be used for vehicles and normal figures and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];

                int minute = (decryptedBlock[0x0]);
                int hour = (decryptedBlock[0x1]);
                int day = decryptedBlock[0x2];
                int month = decryptedBlock[0x3];
                int year = (decryptedBlock[0x5] << 8 | decryptedBlock[0x4]);
                return ("Last Used: " + hour + ":" + minute + " - " + day + "/" + month + "/" + year);
            }
            internal string GetRawLastUsedDate() //can be used for vehicles and normal figures and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];

                int minute = (decryptedBlock[0x0]);
                int hour = (decryptedBlock[0x1]);
                int day = decryptedBlock[0x2];
                int month = decryptedBlock[0x3];
                int year = (decryptedBlock[0x5] << 8 | decryptedBlock[0x4]);
                return $"{minute}.{hour}.{day}.{month}.{year}";
            }
            internal int GetHeroPoints()
            {
                if (HasBeenReset())
                {
                    return 0;
                }

                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];
                return (decryptedBlock[0xB] << 8 | decryptedBlock[0xA]);
            }
            internal string GetLastBuildDate() //can be used for vehicles and normal figures
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];
                int year = 2000 + (decryptedBlock[0xC]);
                int month = (decryptedBlock[0xD]);
                int day = (decryptedBlock[0xE]);
                return ("Last Build Date: " + day + "/" + month + "/" + year);
            }
            internal int GetTimesOwnerChanged() //can be used for vehicles and normal figures and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];
                return decryptedBlock[0xF];
            }
            internal string GetLastResetDate() //can be used for vehicles and normal figures and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xE, 0x2A)];
                int minute = (decryptedBlock[0x0]);
                int hour = (decryptedBlock[0x1]);
                int day = decryptedBlock[0x2];
                int month = decryptedBlock[0x3];
                int year = (decryptedBlock[0x5] << 8 | decryptedBlock[0x4]);
                return ("Last Reset: " + hour + ":" + minute + " - " + day + "/" + month + "/" + year);
            }
            internal string GetRawLastResetDate() //can be used for vehicles and normal figures and CYOS
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0xE, 0x2A)];
                int minute = (decryptedBlock[0x0]);
                int hour = (decryptedBlock[0x1]);
                int day = decryptedBlock[0x2];
                int month = decryptedBlock[0x3];
                int year = (decryptedBlock[0x5] << 8 | decryptedBlock[0x4]);
                return $"{minute}.{hour}.{day}.{month}.{year}";
            }
            internal string[] GetCompletedChallenges()
            {
                List<string> completedChallenges = [];
                byte[] decryptedBlockSSA = decryptedBlocks[DetermineBlockToRead(0xD, 0x29)];
                byte[] decryptedBlockSG = decryptedBlocks[DetermineBlockToRead(0x12, 0x2E)];
                byte[] challenges = [decryptedBlockSSA[0x6], decryptedBlockSSA[0x7], decryptedBlockSSA[0x8], decryptedBlockSSA[0x9], decryptedBlockSG[0x4], decryptedBlockSG[0x5], decryptedBlockSG[0x6]];
                BitArray bits = new BitArray(challenges);
                for (int i = 0; i < bits.Length; i++)
                {
                    if (bits[i] == true)
                    {
                        completedChallenges.Add(heroicChallenges[i]);
                    }

                }
                return completedChallenges.ToArray();
            }

            internal bool[] GetUpgrades()
            {
                bool[] upgrades = new bool[14];
                byte[] flags1Block1 = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                byte[] flags2Block1 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                byte[] flags1Upgrades = [flags1Block1[0x0], flags1Block1[0x1]];
                BitArray flag1Bits = new BitArray(flags1Upgrades);
                BitArray flag2Bits = new BitArray(new byte[] {flags2Block1[0x06]});
                for (int i = 0; i < 10; i++)
                {
                    if (flag1Bits[i] == true)
                        upgrades[i] = true;
                    else
                        upgrades[i] = false;
                }
                for (int i = 0; i < 4; i++)
                {
                    if (flag2Bits[i] == true)
                        upgrades[10 + i] = true;
                    else
                        upgrades[10 + i] = false;
                }
                return upgrades;
            }

            internal int GetTrinketID()
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                return decryptedBlock[0xD];
            }



            //Traps
            internal int GetIsVillainVariant()
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                return decryptedBlock[0x0];
            }

            internal int GetNumberCaptured()
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                return decryptedBlock[0x1];
            }
            internal int GetVillainVariantID()
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                return decryptedBlock[0x7];
            }

            internal ArrayList GetVillain(byte block1, byte block2)
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(block1, block2)];
                byte[] nameBlock1 = decryptedBlocks[DetermineBlockToRead((byte)(block1 + 0x1), (byte)(block2 + 0x1))];
                byte[] nameBlock2 = decryptedBlocks[DetermineBlockToRead((byte)(block1 + 0x3), (byte)(block2 + 0x3))];
                int villainID = decryptedBlock[0x0];
                int isEvolved = decryptedBlock[0x1];
                int hatID = decryptedBlock[0x2];
                int trinketID = decryptedBlock[0x3];

                byte[] fullNameBytes = [
                ..decryptedBlock[0x4..0x10],
                ..nameBlock1,
                ..nameBlock2[0x0..0x4]
                ];
                string nickname = System.Text.Encoding.Unicode.GetString(fullNameBytes).TrimEnd('\0');
                return new ArrayList() { nickname, villainID, isEvolved, hatID, trinketID };
            }


            //Vehicle
            internal ArrayList GetVehicle()
            {
                byte[] SSCRBlock = decryptedBlocks[DetermineBlockToRead(0x8, 0x24)];
                byte[] vehicleModsBlock = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                byte[] gearbitsBlock = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];

                int SSCRXP = (SSCRBlock[0x3] << 24) | (SSCRBlock[0x2] << 16) | (SSCRBlock[0x1] << 8) | (SSCRBlock[0x0]);
                int vehicleDecoration = vehicleModsBlock[0x8];
                int vehicleTopper = vehicleModsBlock[0x9];
                int vehicleNeon = vehicleModsBlock[0xA];
                int vehicleShout = vehicleModsBlock[0xB];
                int gearbits = (gearbitsBlock[0x9] << 8) | (gearbitsBlock[0x8]);
                return new ArrayList() { SSCRXP, vehicleDecoration, vehicleTopper, vehicleNeon, vehicleShout, gearbits };
            }

            internal bool[] GetVehicleFlags()
            {
                bool[] purchasedUpgrades = new bool[10];
                byte[] vehicleModsBlock = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                byte[] vehicleFlags = [vehicleModsBlock[0x0], vehicleModsBlock[0x1]];
                BitArray bits = new BitArray(vehicleFlags);
                for (int i = 0; i < bits.Length; i++)
                {
                    if (bits[i] == true)
                    {
                        purchasedUpgrades[i] = true;
                    }

                }
                return purchasedUpgrades;
            }


            //CYOS

            internal String GetCYOSName()
            {
                byte[] decryptedBlockHalf1 = decryptedBlocks[DetermineBlockToRead(0xA, 0x26)];
                byte[] decryptedBlockHalf2 = decryptedBlocks[DetermineBlockToRead(0xC, 0x28)];
                byte[] fullNameBytes = [
                ..decryptedBlockHalf1,
                ..decryptedBlockHalf2,
                ];
                return System.Text.Encoding.UTF8.GetString(fullNameBytes).TrimEnd('\0');
            }

            internal int GetCYOSElement()
            {
                byte[] decryptedBlock = decryptedBlocks[DetermineBlockToRead(0x9, 0x25)];
                int element = decryptedBlock[0x9];

                return decryptedBlock[0x9];
            }

            internal int[] GetCYOSData()
            {
                byte[] decryptedBlockData1 = decryptedBlocks[DetermineBlockToRead(0x11, 0x2D)];
                byte[] decryptedBlockData2 = decryptedBlocks[DetermineBlockToRead(0x12, 0x2E)];
                byte[] decryptedBlockData3 = decryptedBlocks[DetermineBlockToRead(0x14, 0x30)];
                byte[] decryptedBlockData4 = decryptedBlocks[DetermineBlockToRead(0x15, 0x31)];
                byte[] decryptedBlockData5 = decryptedBlocks[DetermineBlockToRead(0x16, 0x32)];
                byte[] decryptedBlockData6 = decryptedBlocks[DetermineBlockToRead(0x18, 0x34)];

                byte[] cyosStream = [
                .. decryptedBlockData1[0xC..],
                .. decryptedBlockData2,
                .. decryptedBlockData3,
                .. decryptedBlockData4,
                .. decryptedBlockData5,
                decryptedBlockData6[0x0],
                0, 0, 0];

                int shift = 0;

                ushort ReadNextBits(int bitCount = 10)
                {
                    int byteIdx = shift / 8;
                    int bitShift = shift % 8;
                    shift += bitCount;

                    uint window = BinaryPrimitives.ReadUInt32LittleEndian(cyosStream.AsSpan(byteIdx, 4));
                    uint mask = (1u << bitCount) - 1;
                    return (ushort)((window >> bitShift) & mask);
                }
                int primaryWeapon = ReadNextBits();
                int secondaryWeapon = ReadNextBits();
                int backpack = ReadNextBits();
                int headgear = ReadNextBits();
                int legGuards = ReadNextBits();
                int armGuards = ReadNextBits();
                int shoulderGuards = ReadNextBits();
                int ears = ReadNextBits();
                int lowerBodyScale = ReadNextBits(4);
                int upperBodyScale = ReadNextBits(4);
                int height = ReadNextBits(4);
                int muscleScale = ReadNextBits(4);
                int headScale = ReadNextBits(4);
                int tailWidth = ReadNextBits(4);
                int head = ReadNextBits();
                int torso = ReadNextBits();
                int arms = ReadNextBits();
                int legs = ReadNextBits();
                int tail = ReadNextBits(7);
                int headColour1 = ReadNextBits(7);
                int headColour2 = ReadNextBits(7);
                int headColour3 = ReadNextBits(7);
                int headColour4 = ReadNextBits(7);
                int headColour5 = ReadNextBits(7);
                int earColourUnused = ReadNextBits(7);
                int armColour1 = ReadNextBits(7);
                int armColour2 = ReadNextBits(7);
                int armColour3 = ReadNextBits(7);
                int armColour4 = ReadNextBits(7);
                int armColour5 = ReadNextBits(7);
                int torsoColour1 = ReadNextBits(7);
                int torsoColour2 = ReadNextBits(7);
                int torsoColour3 = ReadNextBits(7);
                int torsoColour4 = ReadNextBits(7);
                int torsoColour5 = ReadNextBits(7);
                int legColour1 = ReadNextBits(7);
                int legColour2 = ReadNextBits(7);
                int legColour3 = ReadNextBits(7);
                int legColour4 = ReadNextBits(7);
                int legColour5 = ReadNextBits(7);
                int eyeColour1 = ReadNextBits(7);
                int eyeColour2 = ReadNextBits(7);
                int tailColour1 = ReadNextBits(7);
                int tailColour2 = ReadNextBits(7);
                int earColour1 = ReadNextBits(7);
                int earColour2 = ReadNextBits(7);
                int earColour3 = ReadNextBits(7);
                int headgearColour1 = ReadNextBits(7);
                int headgearColour2 = ReadNextBits(7);
                int headgearColour3 = ReadNextBits(7);
                int armGuardsColour1 = ReadNextBits(7);
                int armGuardsColour2 = ReadNextBits(7);
                int armGuardsColour3 = ReadNextBits(7);
                int shoulderGuardsColour1 = ReadNextBits(7);
                int shoulderGuardsColour2 = ReadNextBits(7);
                int shoulderGuardsColour3 = ReadNextBits(7);
                int backpackColour1 = ReadNextBits(7);
                int backpackColour2 = ReadNextBits(7);
                int backpackColour3 = ReadNextBits(7);
                int legGuardsColour1 = ReadNextBits(7);
                int legGuardsColour2 = ReadNextBits(7);
                int legGuardsColour3 = ReadNextBits(7);
                int secondPowerFlags = ReadNextBits(10);
                int tertiaryPowerFlags = ReadNextBits(10);
                int battleClass = ReadNextBits(7);
                int aura = ReadNextBits(6);
                int soundEffects = ReadNextBits(8);
                int eyes = ReadNextBits(6);
                int catchphrase1 = ReadNextBits(8);
                int catchphrase2 = ReadNextBits(8);
                int music = ReadNextBits(8);
                int voice = ReadNextBits(8);
                int voiceFilter = ReadNextBits(7);
                int primaryPowerFlags = ReadNextBits(9);




                return new int[]
                {
                    primaryWeapon, secondaryWeapon, backpack, headgear, legGuards, armGuards, shoulderGuards, ears, //0, 1, 2, 3, 4, 5, 6, 7
                    lowerBodyScale, upperBodyScale, height, muscleScale, headScale, tailWidth, //8, 9, 10, 11, 12, 13
                    head, torso, arms, legs, tail, //14, 15, 16, 17, 18
                    headColour1, headColour2, headColour3, headColour4, headColour5, earColourUnused, //19, 20, 21, 22, 23, 24
                    armColour1, armColour2, armColour3, armColour4, armColour5, //25, 26, 27, 28, 29
                    torsoColour1, torsoColour2, torsoColour3, torsoColour4, torsoColour5, //30, 31, 32, 33, 34
                    legColour1, legColour2, legColour3, legColour4, legColour5, //35, 36, 37, 38, 39
                    eyeColour1, eyeColour2, //40, 41
                    tailColour1, tailColour2, //42, 43
                    earColour1, earColour2, earColour3, //44, 45, 46
                    headgearColour1, headgearColour2, headgearColour3, //47, 48, 49
                    armGuardsColour1, armGuardsColour2, armGuardsColour3, //50, 51, 52
                    shoulderGuardsColour1, shoulderGuardsColour2, shoulderGuardsColour3, //53, 54, 55
                    backpackColour1, backpackColour2, backpackColour3, //56, 57, 58
                    legGuardsColour1, legGuardsColour2, legGuardsColour3, //59, 60, 61
                    secondPowerFlags, tertiaryPowerFlags, battleClass, aura, soundEffects, eyes, //62, 63, 64, 65, 66, 67
                    catchphrase1, catchphrase2, music, voice, voiceFilter, primaryPowerFlags //68, 69, 70, 71, 72
                };
            }

            public void EditGold(ushort newGold)
            {
                int blockToUse = DetermineBlockToRead(0x8, 0x24);
                BinaryPrimitives.WriteUInt16LittleEndian(decryptedBlocks[blockToUse].AsSpan(0x03, 2), newGold);
            }



            internal byte DetermineAreaInUse(byte blockRange)
            {
                byte areaSequence1 = 0;
                byte areaSequence2 = 0;
                byte blockElement = 0;

                if (blockRange <= 0x10)
                {
                    areaSequence1 = 0x8;
                    areaSequence2 = 0x24;
                    blockElement = 0x9;
                }
                else
                {
                    areaSequence1 = 0x11;
                    areaSequence2 = 0x2D;
                    blockElement = 0x2;
                }

                byte[] decryptedBlock1 = decryptedBlocks[areaSequence1];
                byte[] decryptedBlock2 = decryptedBlocks[areaSequence2];

                if (decryptedBlock1[blockElement] == 255 && decryptedBlock2[blockElement] == 0)
                {
                    return areaSequence2;
                }
                if (decryptedBlock1[blockElement] == 0 && decryptedBlock2[blockElement] == 255)
                {
                    return areaSequence1;
                }
                if (decryptedBlock1[blockElement] > decryptedBlock2[blockElement])
                {
                    return areaSequence1;
                }
                else
                {
                    return areaSequence2;
                }
            }
            internal byte DetermineBlockToRead(byte block1, byte block2)
            {
                if (DetermineAreaInUse(block1) <= block1)
                {
                    return block1;
                }
                else
                {
                    return block2;
                }
            }

            internal byte[][] dataBlocks = CreateBlocks();

            internal byte[][] decryptedBlocks = CreateBlocks();

            internal static bool IsEncryptedBlock(int block)
            {
                return block >= 0x08 && block % 4 != 3;
            }

            internal void DecryptAllBlocks()
            {
                for (int block = 0; block < 64; block++)
                    UpdateDecryptedBlock(block);
            }

            internal void UpdateDecryptedBlock(int block)
            {
                if (!IsEncryptedBlock(block) || IsAllZero(dataBlocks[block]))
                    Array.Copy(dataBlocks[block], decryptedBlocks[block], 16);
                else
                    Array.Copy(DecryptBlock(block), decryptedBlocks[block], 16);
            }

            private static byte[][] CreateBlocks()
            {
                byte[][] b = new byte[64][];
                for (int i = 0; i < 64; i++) b[i] = new byte[16];
                return b;
            }

            internal byte[] DecryptBlock(int block)
            {
                using (Aes cipher = Aes.Create())
                {
                    cipher.Mode = CipherMode.ECB;
                    cipher.Padding = PaddingMode.None;
                    cipher.Key = DeriveBlockKey(block);

                    using (ICryptoTransform dec = cipher.CreateDecryptor())
                    {
                        return dec.TransformFinalBlock(dataBlocks[block], 0, 16);
                    }
                }
            }

            internal byte[] EncryptBlock(int block, byte[] decryptedData)
            {
                if (decryptedData == null || decryptedData.Length != 16)
                    throw new ArgumentException("Data must be 16 bytes.", nameof(decryptedData));

                using (Aes cipher = Aes.Create())
                {
                    cipher.Mode = CipherMode.ECB;
                    cipher.Padding = PaddingMode.None;
                    cipher.Key = DeriveBlockKey(block);

                    using (ICryptoTransform enc = cipher.CreateEncryptor())
                    {
                        return enc.TransformFinalBlock(decryptedData, 0, 16);
                    }
                }
            }

            private byte[] DeriveBlockKey(int block)
            {
                byte[] key = new byte[86];

                byte[] hashConst = new byte[] {
                    0x20, 0x43, 0x6F, 0x70, 0x79, 0x72, 0x69, 0x67, 0x68, 0x74, 0x20, 0x28, 0x43, 0x29, 0x20, 0x32, // " Copyright (C) 2"
                    0x30, 0x31, 0x30, 0x20, 0x41, 0x63, 0x74, 0x69, 0x76, 0x69, 0x73, 0x69, 0x6F, 0x6E, 0x2E, 0x20, // "010 Activision. "
                    0x41, 0x6C, 0x6C, 0x20, 0x52, 0x69, 0x67, 0x68, 0x74, 0x73, 0x20, 0x52, 0x65, 0x73, 0x65, 0x72, // "All Rights Reser"
                    0x76, 0x65, 0x64, 0x2E, 0x20                                                                  // "ved. "
    };

                Array.Copy(dataBlocks[0], 0, key, 0, 16);
                Array.Copy(dataBlocks[1], 0, key, 16, 16);
                key[32] = (byte)block;
                Array.Copy(hashConst, 0, key, 33, 53);

                using (MD5 md = MD5.Create())
                {
                    return md.ComputeHash(key);
                }
            }
        }


        public List<SkylanderOnPortal> skylandersOnPortal = new List<SkylanderOnPortal>();


        public delegate bool ReadPortalCheckOperation(byte[] write, byte[] read);

        ReadPortalCheckOperation defaultCheckOperation =
            (write, read) => (write[0] == read[0]);

        public UsbLibrary Library { get; private set; }

        public SkylanderPortal(UsbLibrary library = UsbLibrary.HidApi)
        {
            transport = CreateTransport(library);
            Library = library;
        }

        private static IPortalTransport CreateTransport(UsbLibrary library)
        {
            return library == UsbLibrary.LibUsbK ? new LibUsbKTransport() : new HidApiTransport();
        }

        public void SwitchLibrary(UsbLibrary library)
        {
            if (library == Library)
                return;

            IPortalTransport next = CreateTransport(library);

            transport.Dispose();
            transport = next;
            Library = library;

            portalConnected = false;
            skylandersOnPortal = new List<SkylanderOnPortal>();
            lastSkylanderIndex = -1;
            lastStatusRequest = -1;
            lastReadSkylandersRequest = 0;
            lastMonitor = 0;

            if (Connect())
            {
                Reset();
                Activate();
            }
        }

        public bool Connect()
        {
            if (portalConnected == true)
                return true;

            if (transport.Open(portalVendorId, portalProductId))
            {
                portalConnected = true;

                Debug.WriteLine("Portal::Connected (" + Library + ")");
                return portalConnected;
            }

            Debug.WriteLine("Portal::Connect (No Portal Found)");
            return false;
        }

        public void Disconnect()
        {
            transport.Close();
            portalConnected = false;
        }

        public void Shutdown()
        {
            transport.Dispose();
        }

        private void HandleDeviceError()
        {
        }

        bool WriteCommand(byte[] writeCommand, byte[] readCommand, ReadPortalCheckOperation checkOperation, int maxTries)
        {
            int tries = 0;

            if (portalConnected)
            {
                while (!checkOperation(writeCommand, readCommand))
                {
                    if (tries > maxTries)
                    {
                        return false;
                    }

                    byte[] outReport = new byte[0x21];
                    outReport[0] = 0x00;
                    Array.Copy(writeCommand, 0, outReport, 1, 0x20);
                    int w = transport.Write(outReport);
                    if (w < 0)
                    {
                        tries++;
                        continue;
                    }

                    int n = transport.Read(readCommand);
                    if (n < 0)
                    {
                        HandleDeviceError();
                        return false;
                    }

                    tries++;
                }

                return true;
            }

            Debug.Write("Write Failed For Command: ");
            foreach (byte b in writeCommand)
            {
                Debug.Write(string.Format("{0:X2} ", b));
            }
            Debug.WriteLine("");

            return false;
        }

        public bool Activate()
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'A';
            writeCommand[1] = 0x1;

            return WriteCommand(writeCommand, readCommand, defaultCheckOperation, 500);
        }

        public bool Deactivate()
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'A';
            writeCommand[1] = 0x0;

            return WriteCommand(writeCommand, readCommand, defaultCheckOperation, 500);
        }

        public bool Reset()
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'R';

            return WriteCommand(writeCommand, readCommand, defaultCheckOperation, 500);
        }

        public bool UpdateStatus()
        {
            if (portalConnected == false)
            {
                return false;
            }

            int status = Status();

            bool changed = status != lastStatusRequest;

            lastStatusRequest = status;

            return changed;
        }

        public int UpdateSkylandersOnPortal()
        {
            int changes = lastReadSkylandersRequest ^ lastStatusRequest;
            int[] dataBlocks = {
                0, 1, 0x08, 0x09, 0x0A, 0x0C, 0x0D, 0x0E, 0x10, 0x11, 0x12,
                0x14, 0x15, 0x16, 0x18, 0x19, 0x1A, 0x1C, 0x1D, 0x1E,
                0x20, 0x21, 0x22,

                0x24, 0x25, 0x26, 0x28, 0x29, 0x2A, 0x2C, 0x2D, 0x2E,
                0x30, 0x31, 0x32, 0x34, 0x35, 0x36, 0x38, 0x39, 0x3A,
                0x3C, 0x3D, 0x3E
            };

            for (int i = 0; i < 16; i++)
            {
                int bitmask = 1 << (i * 2);
                if ((changes & bitmask) == bitmask)
                {
                    SkylanderOnPortal skylanderToRemove = null;

                    if ((lastReadSkylandersRequest & bitmask) == bitmask)
                    {
                        foreach (SkylanderOnPortal skylander in skylandersOnPortal)
                        {
                            if (skylander.index == i)
                            {
                                skylanderToRemove = skylander;
                            }
                        }

                        if (skylanderToRemove != null)
                        {
                            skylandersOnPortal.Remove(skylanderToRemove);
                        }
                    }
                    else
                    {
                        //reading a figure
                        SkylanderOnPortal skylander = new SkylanderOnPortal();
                        for (int j = 0; j < dataBlocks.Length; j++)
                        {
                            ReadSkylander(i, dataBlocks[j], skylander.dataBlocks[dataBlocks[j]]);
                            Thread.Sleep(50);
                        }

                        skylander.DecryptAllBlocks();

                        int money = skylander.GetMoney();

                        byte[] character = new byte[4];
                        character[0] = 0;
                        character[1] = 0;
                        character[2] = skylander.dataBlocks[1][1];
                        character[3] = skylander.dataBlocks[1][0];

                        int characterIdOnPortal = (character[2] << 8) | character[3];

                        byte[] variant = new byte[4];
                        variant[0] = 0;
                        variant[1] = 0;
                        variant[2] = skylander.dataBlocks[1][13];
                        variant[3] = skylander.dataBlocks[1][12];

                        int variantIdOnPortal = (variant[2] << 8) | variant[3];

                        skylander.index = i;
                        skylander.characterId = characterIdOnPortal;
                        skylander.variantId = variantIdOnPortal;

                        int game = skylander.GetYearCode();
                        int decoId = skylander.GetDecoId();

                        byte[] nameBlock1 = skylander.decryptedBlocks[0xA];
                        byte[] nameBlock2 = skylander.decryptedBlocks[0xC];

                        byte[] all = new byte[30];
                        Array.Copy(nameBlock1, 0, all, 0, 16);
                        Array.Copy(nameBlock2, 0, all, 16, 14);

                        string name = Encoding.Unicode.GetString(all);

                        byte[] firstUsedBlock = skylander.decryptedBlocks[0xE];

                        Debug.WriteLine("Name (Block 0xA) = " + name);

                        skylandersOnPortal.Add(skylander);
                    }
                }
            }

            if (skylandersOnPortal.Count != 0)
            {
                lastSkylanderIndex = skylandersOnPortal[0].index;
            }

            lastReadSkylandersRequest = lastStatusRequest;

            return skylandersOnPortal.Count;
        }

        bool ReadSkylander(int index, int block, byte[] blockData)
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'Q';
            writeCommand[1] = (byte)(0x10 + index);
            writeCommand[2] = (byte)(block);

            ReadPortalCheckOperation characterReadCheckOperation =
                (write, read) => ((read[0] == write[0] && (read[1] == write[1] || read[1] == 0x01) && read[2] == write[2]));

            if (WriteCommand(writeCommand, readCommand, characterReadCheckOperation, 500))
            {
                Debug.WriteLine("");

                foreach (byte b in readCommand)
                    Debug.Write(string.Format("{0:X2} ", b));

                Debug.WriteLine("");

                Array.Copy(readCommand, 3, blockData, 0, 16);

                return true;
            }

            return false;
        }

        public int Status()
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'S';

            if (WriteCommand(writeCommand, readCommand, defaultCheckOperation, 500))
            {
                byte[] id = new byte[4];
                id[0] = readCommand[4];
                id[1] = readCommand[3];
                id[2] = readCommand[2];
                id[3] = readCommand[1];

                int index = (id[0] << 24) | (id[1] << 16) | (id[2] << 8) | id[3];
                return index;
            }

            Debug.WriteLine("Portal Status Request FAILED");
            return -1;
        }

        public bool Colour(byte r, byte g, byte b)
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'C';
            writeCommand[1] = r;
            writeCommand[2] = g;
            writeCommand[3] = b;

            return WriteCommand(writeCommand, readCommand, defaultCheckOperation, 500);
        }
        public void MonitorConnection()
        {
            long now = NowMillis();
            if (now - lastMonitor < 1000)
                return;
            lastMonitor = now;

            bool present = IsDevicePresent();

            if (present && portalConnected == false)
            {
                Connect();
                Reset();
                Activate();
            }
            else if (!present && portalConnected)
            {
                Debug.WriteLine("Portal::Disconnected");
                transport.Close();
                portalConnected = false;
                skylandersOnPortal.Clear();
            }
        }

        private bool IsDevicePresent()
        {
            return transport.IsDevicePresent(portalVendorId, portalProductId);
        }

        public static ushort ComputeCrc16CcittFalse(ReadOnlySpan<byte> data)
        {
            ushort crc = 0xFFFF;

            foreach (byte b in data)
            {
                crc ^= (ushort)(b << 8);

                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ 0x1021);
                    else
                        crc <<= 1;
                }
            }

            return crc;
        }

        static readonly int[] region1BlockOffsets = { 0x0, 0x1, 0x2, 0x4, 0x5, 0x6, 0x8 };

        public static void GenerateRegion1Checksums(byte[][] region1Blocks)
        {
            byte[] region = new byte[0x70];
            for (int i = 0; i < 7; i++)
                Array.Copy(region1Blocks[i], 0, region, i * 16, 16);

            byte[] crcAData = new byte[0x30 + 0xE0];
            Array.Copy(region, 0x40, crcAData, 0, 0x30);
            BinaryPrimitives.WriteUInt16LittleEndian(region1Blocks[0].AsSpan(0x0A, 2), ComputeCrc16CcittFalse(crcAData));

            BinaryPrimitives.WriteUInt16LittleEndian(region1Blocks[0].AsSpan(0x0C, 2), ComputeCrc16CcittFalse(region.AsSpan(0x10, 0x30)));

            byte[] headerData = new byte[16];
            Array.Copy(region1Blocks[0], headerData, 0x0E);
            headerData[0x0E] = 0x05;
            headerData[0x0F] = 0x00;
            BinaryPrimitives.WriteUInt16LittleEndian(region1Blocks[0].AsSpan(0x0E, 2), ComputeCrc16CcittFalse(headerData));
        }

        public static void GenerateRegion2Checksum(byte[][] region2Blocks)
        {
            byte[] covered = new byte[2 + 0x3E];
            covered[0] = 0x06;
            covered[1] = 0x01;
            byte[] region = new byte[0x40];
            for (int i = 0; i < 4; i++)
                Array.Copy(region2Blocks[i], 0, region, i * 16, 16);
            Array.Copy(region, 0x02, covered, 2, 0x3E);
            BinaryPrimitives.WriteUInt16LittleEndian(region2Blocks[0].AsSpan(0x00, 2), ComputeCrc16CcittFalse(covered));
        }

        private static bool IsAllZero(byte[] block)
        {
            foreach (byte b in block)
                if (b != 0) return false;
            return true;
        }

        static readonly int[] region2BlockOffsets = { 0x0, 0x1, 0x3, 0x4 };

        private static byte[] BlockAsRead(SkylanderOnPortal skylander, int block)
        {
            return IsAllZero(skylander.dataBlocks[block]) ? new byte[16] : skylander.DecryptBlock(block);
        }

        private static int AreaInUseAsRead(SkylanderOnPortal skylander, int areaA, int areaB, int sequenceOffset)
        {
            byte sequenceA = BlockAsRead(skylander, areaA)[sequenceOffset];
            byte sequenceB = BlockAsRead(skylander, areaB)[sequenceOffset];
            byte difference = (byte)(sequenceA - sequenceB);
            return (difference > 0 && difference < 0x80) ? areaA : areaB;
        }

        internal static (bool success, int[] blocks, byte[][] data) BuildRegion1Write(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            int targetArea = activeArea == 0x8 ? 0x24 : 0x8;
            int[] blocks = new int[7];
            byte[][] data = new byte[7][];
            bool success = true;

            skylander.decryptedBlocks[targetArea][0x9] = (byte)(skylander.decryptedBlocks[activeArea][0x9] + 1);

            byte[][] asRead = new byte[7][];
            for (int i = 0; i < 7; i++)
                asRead[i] = BlockAsRead(skylander, activeArea + region1BlockOffsets[i]);
            ushort storedA = BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0x0A, 2));
            GenerateRegion1Checksums(asRead);
            if (BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0x0A, 2)) != storedA)
            {
                success = false;
                MessageBox.Show("Region 1 does not match the standard checksum layout. Nothing written. Either change your values to be within bounds or try again.");
            }
            else
            {
                byte[][] plain = new byte[7][];
                for (int i = 0; i < 7; i++)
                    plain[i] = (byte[])skylander.decryptedBlocks[activeArea + region1BlockOffsets[i]].Clone();

                plain[0][0x09] = (byte)(asRead[0][0x09] + 1);

                GenerateRegion1Checksums(plain);

                for (int i = 0; i < 7; i++)
                {
                    int source = (i + 1) % 7;
                    blocks[i] = targetArea + region1BlockOffsets[source];
                    data[i] = skylander.EncryptBlock(blocks[i], plain[source]);
                }
            }

            return (success, blocks, data);
        }

        internal static (bool success, int[] blocks, byte[][] data) BuildRegion2Write(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x11, 0x2D, 0x02);
            int targetArea = activeArea == 0x11 ? 0x2D : 0x11;
            int[] blocks = new int[4];
            byte[][] data = new byte[4][];
            bool success = true;

            byte[][] asRead = new byte[4][];
            for (int i = 0; i < 4; i++)
                asRead[i] = BlockAsRead(skylander, activeArea + region2BlockOffsets[i]);
            ushort storedChecksum = BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0x00, 2));
            GenerateRegion2Checksum(asRead);
            if (BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0x00, 2)) != storedChecksum)
            {
                success = false;
                MessageBox.Show("The region 2 area in use does not have a valid checksum. Nothing written. Either change your values to be within bounds or try again. If the figure being edited is from SSA please check the README.");
            }
            else
            {
                byte[][] plain = new byte[4][];
                for (int i = 0; i < 4; i++)
                    plain[i] = (byte[])skylander.decryptedBlocks[activeArea + region2BlockOffsets[i]].Clone();
                plain[0][0x02] = (byte)(asRead[0][0x02] + 1);
                GenerateRegion2Checksum(plain);

                for (int i = 0; i < 4; i++)
                {
                    int source = (i + 1) % 4;
                    blocks[i] = targetArea + region2BlockOffsets[source];
                    data[i] = skylander.EncryptBlock(blocks[i], plain[source]);
                }
            }
            return (success,blocks, data);
        }

        private bool WriteRegionBlocks(SkylanderOnPortal skylander, int[] blocks, byte[][] data, int sourceArea, int[] offsets, string name)
        {
            bool written = true;
            for (int i = 0; i < blocks.Length; i++)
            {
                if (!WriteSkylander(skylander.index, blocks[i], data[i]))
                {
                    Debug.WriteLine(string.Format("{0}: write to block 0x{1:X2} failed; the figure still uses its previous data.", name, blocks[i]));
                    written = false;
                    break;
                }
                Array.Copy(data[i], skylander.dataBlocks[blocks[i]], 16);
                skylander.UpdateDecryptedBlock(blocks[i]);
            }

            foreach (int offset in offsets)
                skylander.UpdateDecryptedBlock(sourceArea + offset);
            return written;
        }

        public bool WriteRegion1(SkylanderOnPortal skylander)
        {
            int sourceArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            var (buildSuccess, blocks, data) = BuildRegion1Write(skylander);
            return buildSuccess ? WriteRegionBlocks(skylander, blocks, data, sourceArea, region1BlockOffsets, "WriteRegion1") : false;
        }

        public static byte[][] GetRegion1Blocks(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            byte[][] blocks = new byte[7][];
            for (int i = 0; i < 7; i++)
                blocks[i] = (byte[])skylander.decryptedBlocks[activeArea + region1BlockOffsets[i]].Clone();
            return blocks;
        }

        public bool WriteRegion1(SkylanderOnPortal skylander, byte[][] editedRegion1Blocks)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            for (int i = 0; i < 7; i++)
                Array.Copy(editedRegion1Blocks[i], skylander.decryptedBlocks[activeArea + region1BlockOffsets[i]], 16);

            try
            {
                return WriteRegion1(skylander);
            }
            catch
            {
                foreach (int offset in region1BlockOffsets)
                    skylander.UpdateDecryptedBlock(activeArea + offset);
                throw;
            }
        }

        public bool WriteRegion2(SkylanderOnPortal skylander)
        {
            int sourceArea = AreaInUseAsRead(skylander, 0x11, 0x2D, 0x02);
            var (buildSuccess,blocks, data) = BuildRegion2Write(skylander);
            return buildSuccess ? WriteRegionBlocks(skylander, blocks, data, sourceArea, region2BlockOffsets, "WriteRegion2") : false;
        }

        public static byte[][] GetRegion2Blocks(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x11, 0x2D, 0x02);
            byte[][] blocks = new byte[4][];
            for (int i = 0; i < 4; i++)
                blocks[i] = (byte[])skylander.decryptedBlocks[activeArea + region2BlockOffsets[i]].Clone();
            return blocks;
        }

        public bool WriteRegion2(SkylanderOnPortal skylander, byte[][] editedRegion2Blocks)
        {
            if (editedRegion2Blocks == null || editedRegion2Blocks.Length != 4)
                throw new ArgumentException("Region 2 is exactly 4 blocks.", nameof(editedRegion2Blocks));
            foreach (byte[] block in editedRegion2Blocks)
                if (block == null || block.Length != 16)
                    throw new ArgumentException("Each region 2 block must be exactly 16 bytes.", nameof(editedRegion2Blocks));

            int activeArea = AreaInUseAsRead(skylander, 0x11, 0x2D, 0x02);
            for (int i = 0; i < 4; i++)
                Array.Copy(editedRegion2Blocks[i], skylander.decryptedBlocks[activeArea + region2BlockOffsets[i]], 16);

            try
            {
                return WriteRegion2(skylander);
            }
            catch
            {
                foreach (int offset in region2BlockOffsets)
                    skylander.UpdateDecryptedBlock(activeArea + offset);
                throw;
            }
        }

        public bool WriteSkylander(int index, int block, byte[] blockData)
        {
            byte[] writeCommand = new byte[0x20];
            byte[] readCommand = new byte[0x20];

            writeCommand[0] = (byte)'W';
            writeCommand[1] = (byte)(0x10 + index);
            writeCommand[2] = (byte)(block);

            Array.Copy(blockData, 0, writeCommand, 3, 16);

            ReadPortalCheckOperation characterWriteCheckOperation =
                (write, read) => ((read[0] == write[0] && (read[1] == write[1] || read[1] == 0x01) && read[2] == write[2]));

            if (WriteCommand(writeCommand, readCommand, characterWriteCheckOperation, 50000))
            {
                byte[] tmpBlockData = new byte[16];

                // Wait before reading the block as sometimes the portal can return a false positive and you get a block full of zeros!
                Thread.Sleep(50);

                ReadSkylander(index, block, tmpBlockData);

                {

                }
                Debug.WriteLine("");

                foreach (byte b in tmpBlockData)
                    Debug.Write(string.Format("{0:X2} ", b));

                Debug.WriteLine("");

                return true;
            }

            return false;
        }

        private static readonly int[] TrapBlockOffsets =
        [
            0x00,
            0x01, 0x02, 0x04,
            0x05, 0x06,
            0x08, 0x09, 0x0A,
            0x0C, 0x0D, 0x0E,
            0x10, 0x11, 0x12,
            0x14, 0x15, 0x16,
            0x18, 0x19, 0x1A
        ];

        public static void GenerateTrapChecksums(byte[][] trapBlocks)
        {
            byte[] region = new byte[0x140];
            for (int i = 0; i < 20; i++)
                Array.Copy(trapBlocks[i], 0, region, i * 16, 16);
            
            BinaryPrimitives.WriteUInt16LittleEndian(trapBlocks[0].AsSpan(0x0C, 2), ComputeCrc16CcittFalse(region.AsSpan(0x10, 0x30)));

            byte[] crc40Data = new byte[0x110];
            Array.Copy(region, 0x40, crc40Data, 0, 0x100);
            BinaryPrimitives.WriteUInt16LittleEndian(trapBlocks[0].AsSpan(0x0A, 2), ComputeCrc16CcittFalse(crc40Data));

            byte[] headerData = new byte[16];
            Array.Copy(trapBlocks[0], headerData, 0x0E);
            headerData[0x0E] = 0x05;
            headerData[0x0F] = 0x00;
            BinaryPrimitives.WriteUInt16LittleEndian(trapBlocks[0].AsSpan(0x0E, 2), ComputeCrc16CcittFalse(headerData));


        }

        internal static (bool success, int[] blocks, byte[][] data) BuildTrapWrite(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x9);
            int targetArea = activeArea == 0x8 ? 0x24 : 0x8;
            int[] blocks = new int[20];
            byte[][] data = new byte[20][];
            bool success = true;

            skylander.decryptedBlocks[targetArea][0x9] = (byte)(skylander.decryptedBlocks[activeArea][0x9] + 1);

            byte[][] asRead = new byte[20][];
            for (int i = 0; i < 20; i++)
                asRead[i] = skylander.DecryptBlock(activeArea + TrapBlockOffsets[i]);

            ushort storedA = BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0xA, 2));
            ushort storedC = BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0xC, 2));
            ushort storedE = BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0x0E, 2));
            GenerateTrapChecksums(asRead);

            if (BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0xA, 2)) != storedA ||
                BinaryPrimitives.ReadUInt16LittleEndian(asRead[0].AsSpan(0xC, 2)) != storedC)
            {
                success = false;
                MessageBox.Show("Trap checksum verification failed. Nothing written. Either change your values to be within bounds or try again.");
            }

            byte[][] plain = new byte[TrapBlockOffsets.Length][];
            for (int i = 0; i < TrapBlockOffsets.Length; i++)
                plain[i] = (byte[])skylander.decryptedBlocks[activeArea + TrapBlockOffsets[i]].Clone();

            plain[0][0x9] = (byte)(asRead[0][0x9] + 1);
            GenerateTrapChecksums(plain);
            for (int i = 0; i < 20; i++)
            {
                int source = (i + 1) % 20;
                blocks[i] = targetArea + TrapBlockOffsets[source];
                data[i] = skylander.EncryptBlock(blocks[i], plain[source]);
            }

            return (success, blocks, data);
        }

        public static byte[][] GetTrapBlocks(SkylanderOnPortal skylander)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            byte[][] blocks = new byte[20][];
            for (int i = 0; i < 20; i++)
                blocks[i] = (byte[])skylander.decryptedBlocks[activeArea + TrapBlockOffsets[i]].Clone();
            return blocks;
        }

        public bool WriteTrap(SkylanderOnPortal skylander)
        {
            int sourceArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            var (success, blocks, data) = BuildTrapWrite(skylander);
            return success ? WriteRegionBlocks(skylander, blocks, data, sourceArea, TrapBlockOffsets, "WriteTrap") : false;
        }

        public bool WriteTrap(SkylanderOnPortal skylander, byte[][] editedTrapBlocks)
        {
            int activeArea = AreaInUseAsRead(skylander, 0x8, 0x24, 0x09);
            for (int i = 0; i < 20; i++)
                Array.Copy(editedTrapBlocks[i], skylander.decryptedBlocks[activeArea + TrapBlockOffsets[i]], 16);

            try
            {
                return WriteTrap(skylander);
            }
            catch
            {
                foreach (int offset in TrapBlockOffsets)
                    skylander.UpdateDecryptedBlock(activeArea + offset);
                throw;
            }
        }
    }
}
