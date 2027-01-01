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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Com.Skylanders.Kiosk
{
    /// <summary>
    /// Interaction logic for TrapEditor.xaml
    /// </summary>
    public partial class TrapEditor : UserControl
    {
        private bool evolved0;
        private bool evolved1;
        private bool evolved2;
        private bool evolved3;
        private bool evolved4;
        private bool evolved5;

        public TrapEditor()
        {
            InitializeComponent();
            evolved0 = false;
            evolved1 = false;
            evolved2 = false;
            evolved3 = false;
            evolved4 = false;
            evolved5 = false;
            Loaded += (s, e) => PrepareCheckBoxes();
        }

        private void PrepareCheckBoxes()
        {
            bool[] checkBoxes;
            int[] villainIDs;
            int[] villainHatIDs;
            int[] villainTrinketIDs;
            String[] villainNicknames;
            HatId0.ItemsSource = SkylandersDatabase.GetAllHats();
            HatId1.ItemsSource = SkylandersDatabase.GetAllHats();
            HatId2.ItemsSource = SkylandersDatabase.GetAllHats();
            HatId3.ItemsSource = SkylandersDatabase.GetAllHats();
            HatId4.ItemsSource = SkylandersDatabase.GetAllHats();
            HatId5.ItemsSource = SkylandersDatabase.GetAllHats();
            TrinketID0.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            TrinketID1.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            TrinketID2.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            TrinketID3.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            TrinketID4.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            TrinketID5.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            VillainID0.ItemsSource = SkylandersDatabase.GetAllVillains();
            VillainID1.ItemsSource = SkylandersDatabase.GetAllVillains();
            VillainID2.ItemsSource = SkylandersDatabase.GetAllVillains();
            VillainID3.ItemsSource = SkylandersDatabase.GetAllVillains();
            VillainID4.ItemsSource = SkylandersDatabase.GetAllVillains();
            VillainID5.ItemsSource = SkylandersDatabase.GetAllVillains();
            villainVariantID.ItemsSource = SkylandersDatabase.GetAllVillains();
            if (DataContext is Editor parent)
            {
                checkBoxes = parent.GetIsTrueTrap();
                IsEvolved0.IsChecked = checkBoxes[0];
                IsEvolved1.IsChecked = checkBoxes[1];
                IsEvolved2.IsChecked = checkBoxes[2];
                IsEvolved3.IsChecked = checkBoxes[3];
                IsEvolved4.IsChecked = checkBoxes[4];
                IsEvolved5.IsChecked = checkBoxes[5];
                ContainsVillain.IsChecked = checkBoxes[6];
                villainIDs = parent.GetVillainIDs();
                VillainID0.SelectedValue = villainIDs[0];
                VillainID1.SelectedValue = villainIDs[1];
                VillainID2.SelectedValue = villainIDs[2];
                VillainID3.SelectedValue = villainIDs[3];
                VillainID4.SelectedValue = villainIDs[4];
                VillainID5.SelectedValue = villainIDs[5];
                villainHatIDs = parent.GetVillainHatIDs();
                HatId0.SelectedValue = villainHatIDs[0];
                HatId1.SelectedValue = villainHatIDs[1];
                HatId2.SelectedValue = villainHatIDs[2];
                HatId3.SelectedValue = villainHatIDs[3];
                HatId4.SelectedValue = villainHatIDs[4];
                HatId5.SelectedValue = villainHatIDs[5];
                villainTrinketIDs = parent.GetVillainTrinketIDs();
                TrinketID0.SelectedValue = villainTrinketIDs[0];
                TrinketID1.SelectedValue = villainTrinketIDs[1];
                TrinketID2.SelectedValue = villainTrinketIDs[2];
                TrinketID3.SelectedValue = villainTrinketIDs[3];
                TrinketID4.SelectedValue = villainTrinketIDs[4];
                TrinketID5.SelectedValue = villainTrinketIDs[5];
                villainNicknames = parent.GetVillainNicknames();
                Nickname0.Text = villainNicknames[0];
                Nickname1.Text = villainNicknames[1];
                Nickname2.Text = villainNicknames[2];
                Nickname3.Text = villainNicknames[3];
                Nickname4.Text = villainNicknames[4];
                Nickname5.Text = villainNicknames[5];
                numberOFTrappedVillains.Text = parent.GetNumberCaptured().ToString();
                villainVariantID.SelectedValue = parent.GetVillainVariantID();
            }
        }

        private void Evolved0(object sender, RoutedEventArgs e)
        {
            evolved0 = true;
        }

        private void Evolved1(object sender, RoutedEventArgs e)
        {
            evolved1 = true;
        }
        private void Evolved2(object sender, RoutedEventArgs e)
        {
            evolved2 = true;
        }
        private void Evolved3(object sender, RoutedEventArgs e)
        {
            evolved3 = true;
        }
        private void Evolved4(object sender, RoutedEventArgs e)
        {
            evolved4 = true;
        }
        private void Evolved5(object sender, RoutedEventArgs e)
        {
            evolved5 = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Editor parent)
            {
                parent.SaveTrapEdits((int)VillainID0.SelectedValue, (int)HatId0.SelectedValue, (int)TrinketID0.SelectedValue, Nickname0.Text, IsEvolved0.IsChecked ?? false,
                                    (int)VillainID1.SelectedValue, (int)HatId1.SelectedValue, (int)TrinketID1.SelectedValue, Nickname1.Text, IsEvolved1.IsChecked ?? false,
                                    (int)VillainID2.SelectedValue, (int)HatId2.SelectedValue, (int)TrinketID2.SelectedValue, Nickname2.Text, IsEvolved2.IsChecked ?? false,
                                    (int)VillainID3.SelectedValue, (int)HatId3.SelectedValue, (int)TrinketID3.SelectedValue, Nickname3.Text, IsEvolved3.IsChecked ?? false,
                                    (int)VillainID4.SelectedValue, (int)HatId4.SelectedValue, (int)TrinketID4.SelectedValue, Nickname4.Text, IsEvolved4.IsChecked ?? false,
                                    (int)VillainID5.SelectedValue, (int)HatId5.SelectedValue, (int)TrinketID5.SelectedValue, Nickname5.Text, IsEvolved5.IsChecked ?? false,
                                    numberOFTrappedVillains.Text, (int)villainVariantID.SelectedValue);
            }
        }
    }
}
