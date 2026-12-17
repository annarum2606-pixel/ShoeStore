using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using ShoeStoreLibrary;
using ShoeStoreLibrary.Data;

namespace ShoeStoreApp
{
    public partial class MainWindow : Window
    {
        private List<ProductCard> _allCards = new List<ProductCard>();

        public MainWindow()
        {
            InitializeComponent();
            
            UserFullNameText.Text = CurrentSession.FullName;

            if (!CurrentSession.IsAuthorized)
                FilterPanel.Visibility = Visibility.Collapsed;

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = new ShoeStoreDbContext())
                {
                    DateTime prevMonth = DateTime.Now.AddMonths(-1);
                    DateOnly startDate = new DateOnly(prevMonth.Year, prevMonth.Month, 1);
                    DateOnly endDate = startDate.AddMonths(1).AddDays(-1);

                    var orderedProductIds = db.OrderedItems
                        .Where(oi => oi.Order.Date >= startDate && oi.Order.Date <= endDate)
                        .Select(oi => oi.StockItem.ProductId)
                        .Distinct()
                        .ToList();

                    var products = db.Products.Include(p => p.StockItems).ToList();

                    _allCards.Clear();
                    foreach (var product in products)
                    {
                        bool hasOrders = orderedProductIds.Contains(product.Id);
                        _allCards.Add(new ProductCard(product, hasOrders));
                    }

                    var categories = new List<string> { "Все категории" };
                    categories.AddRange(_allCards.Select(c => c.RawCategory).Distinct());
                    CategoryComboBox.ItemsSource = categories;
                    CategoryComboBox.SelectedIndex = 0;

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить каталог: " + ex.Message,
                                "Ошибка подключения к БД",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            if (_allCards == null || ProductsList == null) return;

            IEnumerable<ProductCard> filtered = _allCards;

            string search = SearchTextBox?.Text.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(c =>
                    (c.Title is not null && c.Title.ToLower().Contains(search)) ||
                    (c.Description is not null && c.Description.ToLower().Contains(search)));


            string? selectedCategory = CategoryComboBox?.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все категории")
            {
                filtered = filtered.Where(c => c.RawCategory == selectedCategory);
            }

            if (SortComboBox?.SelectedIndex == 1)
            {
                filtered = filtered.OrderBy(c => c.FinalPriceValue);
            }
            else if (SortComboBox?.SelectedIndex == 2)
            {
                filtered = filtered.OrderByDescending(c => c.FinalPriceValue);
            }

            ProductsList.ItemsSource = filtered.ToList();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsList.SelectedItem is ProductCard selectedCard)
            {
                if (!CurrentSession.IsAuthorized)
                {
                    MessageBox.Show("Оформление заказа доступно только авторизованным пользователям.\nПожалуйста, войдите по логину.",
                                    "Доступ ограничен",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                    ProductsList.SelectedItem = null;
                    return;
                }

                ProductOrderWindow orderWindow = new ProductOrderWindow(selectedCard);
                orderWindow.Show();
                this.Close();
            }
        }

    }
}
