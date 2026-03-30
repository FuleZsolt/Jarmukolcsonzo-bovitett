using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Jarmukolcsonzo.Shared.DTOs;
using Jarmukolcsonzo.Shared.Models;
using Jarmukolcsonzo.Shared.Repositories;
using System.Collections.ObjectModel;

namespace Jarmukolcsonzo.WPF.ViewModels
{
	public partial class UgyfelekViewModel : DataTableViewModel
	{
		private readonly IDataTableRepository<Ugyfel> _repo;

		public UgyfelekViewModel(IDataTableRepository<Ugyfel> repo)
		{
			_repo = repo;
			New();
			_ = LoadDataAsync();
		}

		[ObservableProperty]
		private ObservableCollection<Ugyfel>? ugyfelek;

		[ObservableProperty]
		private Ugyfel? selectedItem;

		protected override async Task LoadDataAsync()
		{
			// ObservableCollection-nek a konstruktora tud listát fogadni, de nem egyenlő vele
			// Jarmuvek = new ObservableCollection<Jarmu>(await _jarmuRepo.GetAllAsync() ?? []);
			TableDto<Ugyfel> result = await _repo.GetAllAsync(Page, ItemsPerPage, SearchKey, SortKey, Ascending);
			Ugyfelek = new ObservableCollection<Ugyfel>(result.Data);
			TotalItems = result.TotalItems;
			
		}

		// Új ügyfél
		[RelayCommand]
		private void New()
		{
			SelectedItem = new Ugyfel();
		}

		// Mentés
		[RelayCommand]
		private async Task SaveAsync()
		{
			if (SelectedItem == null) return;

			if (SelectedItem.id == 0)
				await _repo.InsertAsync(SelectedItem);
			else
				await _repo.UpdateAsync(SelectedItem.id, SelectedItem);

			await LoadDataAsync();
		}

		// Törlés
		[RelayCommand]
		private async Task DeleteAsync()
		{
			if (SelectedItem == null) return;

			await _repo.DeleteAsync(SelectedItem.id);
			await LoadDataAsync();
		}

		
	}
}