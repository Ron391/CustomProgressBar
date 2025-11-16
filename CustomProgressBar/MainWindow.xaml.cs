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

namespace CustomProgressBar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChangeProgress_Click(object sender, RoutedEventArgs e)
        {
            int currentAssigned = MyProgressCard.AssignedControls;
            int total = MyProgressCard.TotalControls;

            if (currentAssigned < total)
            {
                // Increment the assigned count
                MyProgressCard.AssignedControls = currentAssigned + 1;
            }
            else
            {
                // Reset the progress back to 0
                MyProgressCard.AssignedControls = 0;
            }
        }
    }
}
