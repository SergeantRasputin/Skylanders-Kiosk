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
    public partial class ChallengeMenu : UserControl
    {
        internal static ChallengeMenu FindHost(DependencyObject child)
        {
            while (child != null && child is not ChallengeMenu)
                child = VisualTreeHelper.GetParent(child);
            return child as ChallengeMenu;
        }

        public SkylanderPortal myPortal { get; private set; }
        public ChallengeMenu(SkylanderPortal mySkylanderPortal)
        {
            InitializeComponent();
            myPortal = mySkylanderPortal;
            MainContentArea.Content = new ChallengeMainMenu(); 
        }

        
    }
}
