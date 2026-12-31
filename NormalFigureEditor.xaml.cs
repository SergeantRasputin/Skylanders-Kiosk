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
        public NormalFigureEditor()
        {
            InitializeComponent();
        }

        private void ForwardEdits(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is Editor parent)
            {
                parent.SaveEdits(goldValue.Text, experienceValue.Text, cumulativeTimeValue.Text, hatValue.Text, nicknameValue.Text, lastUsedValue.Text, heroPointsValue.Text, timesOwnerChangedValue.Text, lastResetValue.Text, trinketValue.Text);
            }
        }
    }
}
