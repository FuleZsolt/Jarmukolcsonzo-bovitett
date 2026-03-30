using ApiClient.Repositories;
using CommunityToolkit.Mvvm.DependencyInjection;
using Jarmukolcsonzo.Shared.Models;
using Jarmukolcsonzo.Shared.Repositories;
using Jarmukolcsonzo.WPF.Repositories;
using Jarmukolcsonzo.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Jarmukolcsonzo.WPF
{
	public partial class App : Application
	{
		public App()
		{
			Ioc.Default.ConfigureServices(new ServiceCollection()

				// =========================
				// VIEWMODEL-ek
				// =========================
				.AddTransient<JarmuvekViewModel>()
				.AddTransient<UgyfelekViewModel>() // 👈 EZ HIÁNYZOTT

				// =========================
				// REPOSITORY-k
				// =========================

				// Járművek (DataTable API)
				.AddTransient<IDataTableRepository<Jarmu>, DataTableApiRepository<Jarmu>>(x =>
				{
					return new DataTableApiRepository<Jarmu>(
						"http://localhost:5182",
						"api/Jarmuvek");
				})

				// Jármű típusok
				.AddTransient<IGenericRepository<JarmuTipus>, GenericApiRepository<JarmuTipus>>(x =>
				{
					return new GenericApiRepository<JarmuTipus>(
						"http://localhost:5182",
						"api/JarmuTipusok");
				})

				// =========================
				// 👉 UGYFELEK REPOSITORY
				// =========================
				.AddTransient<IDataTableRepository<Ugyfel>, DataTableApiRepository<Ugyfel>>(x =>
				{
					return new DataTableApiRepository<Ugyfel>(
						"http://localhost:5182",
						"api/Ugyfelek");
				})

				.BuildServiceProvider());
		}
	}
}