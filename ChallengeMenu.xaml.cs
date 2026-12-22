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
using System.Windows.Shapes;

namespace Com.Skylanders.Kiosk
{
    /// <summary>
    /// Interaction logic for ChallengeMenu.xaml
    /// </summary>
    public partial class ChallengeMenu : Window
    {
        public SkylanderPortal myPortal { get; private set; }
        public ChallengeMenu(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            myPortal = mySkylanderPortal;
            MainContentArea.Content = new ChallengeMainMenu(); 
        }

        
    }
}
