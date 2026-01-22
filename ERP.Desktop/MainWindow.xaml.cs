using ERP.Desktop.Views;
using System.Windows;

namespace ERP.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PartyMaster_Click(object sender, RoutedEventArgs e)
        {
            new PartyWindow().Show();
        }

        private void ItemMaster_Click(object sender, RoutedEventArgs e)
        {
            new ItemWindow().Show();

        }

        private void SalesInvoice_Click(object sender, RoutedEventArgs e)
        {
            new SalesWindow().Show();
        }

        private void Payment_Click(object sender, RoutedEventArgs e)
        {
            new PaymentWindow().Show();
        }

        private void Reports_Click(object sender, RoutedEventArgs e)
        {
            new ReportsWindow().Show();
        }
    }
}
