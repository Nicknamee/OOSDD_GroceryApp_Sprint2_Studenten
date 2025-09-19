using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.App.Views;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    [QueryProperty(nameof(GroceryList), nameof(GroceryList))]
    public partial class GroceryListItemsViewModel : BaseViewModel
    {
        private readonly IGroceryListItemsService _groceryListItemsService;
        private readonly IProductService _productService;
        public ObservableCollection<GroceryListItem> MyGroceryListItems { get; set; } = [];
        public ObservableCollection<Product> AvailableProducts { get; set; } = [];

        [ObservableProperty]
        GroceryList groceryList = new(0, "None", DateOnly.MinValue, "", 0);

        public GroceryListItemsViewModel(IGroceryListItemsService groceryListItemsService, IProductService productService)
        {
            _groceryListItemsService = groceryListItemsService;
            _productService = productService;
            Load(groceryList.Id);
        }

        private void Load(int id)
        {
            MyGroceryListItems.Clear();
            foreach (var item in _groceryListItemsService.GetAllOnGroceryListId(id)) MyGroceryListItems.Add(item);
            GetAvailableProducts();
        }

		private void GetAvailableProducts()
		{
			// Maak de lijst AvailableProducts leeg
			AvailableProducts.Clear();

			// Haal de lijst met producten op
			var allProducts = _productService.GetAll();

			// Controleer of het product al op de boodschappenlijst staat
			foreach (var product in allProducts)
			{
				bool alreadyInList = MyGroceryListItems.Any(item => item.ProductId == product.Id);

				// Alleen toevoegen als het product nog niet in de lijst staat en voorraad > 0
				if (!alreadyInList && product.Stock > 0)
				{
					AvailableProducts.Add(product);
				}
			}
		}


		partial void OnGroceryListChanged(GroceryList value)
        {
            Load(value.Id);
        }

        [RelayCommand]
        public async Task ChangeColor()
        {
            Dictionary<string, object> paramater = new() { { nameof(GroceryList), GroceryList } };
            await Shell.Current.GoToAsync($"{nameof(ChangeColorView)}?Name={GroceryList.Name}", true, paramater);
        }
		[RelayCommand]
		public void AddProduct(Product product)
		{
			if (product == null || product.Id <= 0) return;

			// Maak GroceryListItem via de constructor
			var newItem = new GroceryListItem(
				0,                  // Id
				GroceryList.Id,     // GroceryListId
				product.Id,         // ProductId
				1                   // aantal (pas aan naar jouw model)
			);

			_groceryListItemsService.Add(newItem);

			// Voorraad bijwerken
			product.Stock -= 1;
			_productService.Update(product);

			// Beschikbare producten verversen
			GetAvailableProducts();

			// Lijst opnieuw laden
			OnGroceryListChanged(GroceryList);
		}


	}
}
