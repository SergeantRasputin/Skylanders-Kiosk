using System;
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
    /// Interaction logic for VehicleEditor.xaml
    /// </summary>
    public partial class VehicleEditor : UserControl
    {
        private bool[] upgradesToBeWritten;
        public VehicleEditor()
        {
            InitializeComponent();
            Loaded += (s, e) => PrepareValues();
        }

        private void ForwardVehicleWrite(object sender, RoutedEventArgs e)
        {
            if (DataContext is Editor parent)
            {
                upgradesToBeWritten = [shieldUpgrade0.IsChecked ?? false, shieldUpgrade1.IsChecked ?? false, shieldUpgrade2.IsChecked ?? false, shieldUpgrade3.IsChecked ?? false, shieldUpgrade4.IsChecked ?? false,
                                       weaponupgrade0.IsChecked ?? false, weaponupgrade1.IsChecked ?? false, weaponupgrade2.IsChecked ?? false, weaponupgrade3.IsChecked ?? false, weaponupgrade4.IsChecked ?? false];
                parent.SaveVehicleEdits(gearbitsValue.Text, (int)neonValue.SelectedValue, (int)decorationValue.SelectedValue, (int)topperValue.SelectedValue, (int)shoutValue.SelectedValue, upgradesToBeWritten);
            }
        }

        private void PrepareValues()
        {
            neonValue.ItemsSource = SkylandersDatabase.GetAllNeons();
            decorationValue.ItemsSource = SkylandersDatabase.GetAllDecorations();
            topperValue.ItemsSource = SkylandersDatabase.GetAllHats();
            shoutValue.ItemsSource = SkylandersDatabase.GetAllShouts();
            bool[] upgrades = new bool[10];
            if (DataContext is Editor parent)
            {
                SSCRXP.Text = parent.GetVehicleData()[0].ToString();
                gearbitsValue.Text = parent.GetVehicleData()[5].ToString();
                neonValue.SelectedValue = (int)parent.GetVehicleData()[3];
                decorationValue.SelectedValue = (int)parent.GetVehicleData()[1];
                topperValue.SelectedValue = (int)parent.GetVehicleData()[2];
                shoutValue.SelectedValue = (int)parent.GetVehicleData()[4];
                upgrades = parent.GetVehicleFlags();
                shieldUpgrade0.IsChecked = upgrades[0];
                shieldUpgrade1.IsChecked = upgrades[1];
                shieldUpgrade2.IsChecked = upgrades[2];
                shieldUpgrade3.IsChecked = upgrades[3];
                shieldUpgrade4.IsChecked = upgrades[4];
                weaponupgrade0.IsChecked = upgrades[5];
                weaponupgrade1.IsChecked = upgrades[6];
                weaponupgrade2.IsChecked = upgrades[7];
                weaponupgrade3.IsChecked = upgrades[8];
                weaponupgrade4.IsChecked = upgrades[9];
            }   
        }
    }
}
