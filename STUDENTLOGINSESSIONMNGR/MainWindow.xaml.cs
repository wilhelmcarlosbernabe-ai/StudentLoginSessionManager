
using System.Windows;
using System.Windows.Controls;

namespace STUDENTLOGINSESSIONMNGR
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // STUDENT LOGIN
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string studentName = StudentNameTextBox.Text.Trim();
            string studentID = StudentIDTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentName) ||
                string.IsNullOrWhiteSpace(studentID))
            {
                MessageBox.Show(
                    "Please enter your Student Name and Student ID.",
                    "Missing Information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (studentName == "John Doe" && studentID == "12345")
            {
                SessionWindow session = new SessionWindow(studentName);
                session.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Invalid demo account. Please try again.",
                    "Login Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // OPEN LIBRARIAN DASHBOARD
        private void OpenDashboard_Click(object sender, RoutedEventArgs e)
        {
            LibrarianDashboard dashboard = new LibrarianDashboard();
            dashboard.Show();
        }
    }
}
