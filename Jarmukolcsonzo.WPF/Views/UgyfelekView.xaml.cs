using Jarmukolcsonzo.WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Jarmukolcsonzo.WPF.Views
{
    /// <summary>
    /// Interaction logic for UgyfelekView.xaml
    /// </summary>
    public partial class UgyfelekView : UserControl
    {
        public UgyfelekView()
        {
            InitializeComponent();
        }

		private void DataGrid_Sorting(object sender, DataGridSortingEventArgs e)
		{
			UgyfelekViewModel? vm = DataContext as UgyfelekViewModel;
			if (vm is not null)
			{
				vm.SortKey = e.Column.SortMemberPath;
				e.Column.SortDirection = vm.Ascending ?
					ListSortDirection.Ascending :
					ListSortDirection.Descending;

			}
		}
	}
}
