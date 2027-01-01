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

namespace Com.Skylanders.Kiosk
{
    /// <summary>
    /// Interaction logic for NormalFigureEditor.xaml
    /// </summary>
    public partial class NormalFigureEditor : UserControl
    {
        private byte[][] region1;
        private byte[][] region2;
        private bool[] upgradesToBeWritten;
        public NormalFigureEditor()
        {
            InitializeComponent();
            Loaded += (s, e) => PrepareValues();
        }

        private void ForwardEdits(object sender, RoutedEventArgs e)
        {
            if (DataContext is Editor parent)
            {
                upgradesToBeWritten = [Upgrade0.IsChecked ?? false, Upgrade1.IsChecked ?? false, Upgrade2.IsChecked ?? false, Upgrade3.IsChecked ?? false, Upgrade4.IsChecked ?? false, Upgrade5.IsChecked ?? false, Upgrade6.IsChecked ?? false,
                                       Upgrade7.IsChecked ?? false, Upgrade8.IsChecked ?? false, Upgrade9.IsChecked ?? false, Upgrade10.IsChecked ?? false, Upgrade11.IsChecked ?? false, Upgrade12.IsChecked ?? false, Upgrade13.IsChecked ?? false];
                parent.SaveEdits(goldValue.Text, experienceValue.Text, cumulativeTimeValue.Text, hatValue.Text, nicknameValue.Text, lastUsedValue.Text, heroPointsValue.Text, timesOwnerChangedValue.Text, lastResetValue.Text, trinketValue.Text, upgradesToBeWritten);
            }
        }

        public void PrepareValues()
        {
            bool[] upgrades;
            hatValue.ItemsSource = SkylandersDatabase.GetAllHats();
            trinketValue.ItemsSource = SkylandersDatabase.GetAllTrinkets();
            String[] figure;
            if (DataContext is Editor parent)
            {
                upgrades = parent.GetAllUpgrades();
                Upgrade0.IsChecked = upgrades[0];
                Upgrade1.IsChecked = upgrades[1];
                Upgrade2.IsChecked = upgrades[2];
                Upgrade3.IsChecked = upgrades[3];
                Upgrade4.IsChecked = upgrades[4];
                Upgrade5.IsChecked = upgrades[5];
                Upgrade6.IsChecked = upgrades[6];
                Upgrade7.IsChecked = upgrades[7];
                Upgrade8.IsChecked = upgrades[8];
                Upgrade9.IsChecked = upgrades[9];
                Upgrade10.IsChecked = upgrades[10];
                Upgrade11.IsChecked = upgrades[11];
                Upgrade12.IsChecked = upgrades[12];
                Upgrade13.IsChecked = upgrades[13];
                figure = parent.GetNormalFigureData();
                goldValue.Text = figure[0];
                experienceValue.Text = figure[1];
                cumulativeTimeValue.Text = figure[2];
                if (int.TryParse(figure[3], out int hat))
                    hatValue.SelectedValue = hat;
                if (int.TryParse(figure[9], out int trinket))
                    trinketValue.SelectedValue = trinket;
                nicknameValue.Text = figure[4];
                lastUsedValue.Text = figure[5];
                heroPointsValue.Text = figure[6];
                timesOwnerChangedValue.Text = figure[7];
                lastResetValue.Text = figure[8];
            }
        }
    }
}
