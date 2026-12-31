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
        public VehicleEditor()
        {
            InitializeComponent();
        }

        private void ForwardVehicleWrite(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is Editor parent)
            {
                parent.SaveVehicleEdits(gearbitsValue.Text, neonValue.Text, decorationValue.Text, topperValue.Text, shoutValue.Text);
            }
        }
    }
}
