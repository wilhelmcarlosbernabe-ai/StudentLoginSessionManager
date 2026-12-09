
using System.Windows;

namespace STUDENTLOGINSESSIONMNGR
{
    public partial class SessionWindow : Window
    {
        public SessionWindow(string studentName)
        {
            InitializeComponent();

            WelcomeText.Text = "Welcome, " + studentName + "!";
        }
    }
}
