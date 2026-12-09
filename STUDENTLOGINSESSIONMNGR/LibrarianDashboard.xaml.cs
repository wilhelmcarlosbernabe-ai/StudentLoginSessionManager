
using System.Windows;

namespace STUDENTLOGINSESSIONMNGR
{
    public partial class LibrarianDashboard : Window
    {
        public LibrarianDashboard()
        {
            InitializeComponent();
        }

        private void TestStatusUpdate_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Dashboard status update is working!");
        }
    }
}
