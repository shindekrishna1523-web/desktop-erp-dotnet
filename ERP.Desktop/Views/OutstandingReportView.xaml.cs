using ERP.Desktop.Data;
using ERP.Desktop.ViewModels;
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

namespace ERP.Desktop.Views
{
    /// <summary>
    /// Interaction logic for OutstandingReportView.xaml
    /// </summary>
    public partial class OutstandingReportView : UserControl
    {
        public OutstandingReportView()
        {
            InitializeComponent();
            DataContext = new OutstandingReportViewModel(new ERPDbContext());

        }
    }
}
