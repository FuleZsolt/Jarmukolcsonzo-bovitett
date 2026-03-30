using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;

namespace Jarmukolcsonzo.WPF.ViewModels
{
	internal partial class MainViewModel : ObservableObject
	{
		public MainViewModel()
		{
			ChangeContent("Jarmuvek");
		}

		[ObservableProperty]
		private ObservableObject? selectedViewModel;

		[RelayCommand]
		private void ChangeContent(string menuName)
		{
			switch (menuName)
			{
				case "Jarmuvek":
					SelectedViewModel = Ioc.Default.GetRequiredService<JarmuvekViewModel>();
					break;

				case "Ugyfelek":
					SelectedViewModel = Ioc.Default.GetRequiredService<UgyfelekViewModel>(); // ✅ FIX
					break;

				default:
					break;
			}
		}
	}
}