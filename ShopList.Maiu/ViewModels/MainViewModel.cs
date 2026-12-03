using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maiu.Data;
using ShopList.Maiu.Views;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System;
using System.Collections.ObjectModel;


namespace ShopList.Maui.ViewsModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;

        public MainViewModel()
        {
            //  Items = new ObservableCollection<ShopListItem>();
            // LoadData();
            LoadDataAsync();
        }

        private void LoadData()
        {
            //  Items.Add(new ShopListItem
            //  {
            //      Nombre = "Leche",
            //      Cantidad = 2,
            //      Comprado = false
            //  });

            //  Items.Add(new ShopListItem
            //  {
            // Nombre = "Pan",
            // Cantidad = 1,
            // Comprado = true
            // });

            //Items.Add(new ShopListItem
            //{
            //Nombre = "Mantequilla",
            //Cantidad = 1,
            //Comprado = false
            //});
        }

        private async Task LoadDataAsync()
        {
            var allItems = await AppSqliteDatabase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }

        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDetailPage));
        }


        [RelayCommand]
        private async Task ShowNewFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditItemPage));
        }

    }
}
