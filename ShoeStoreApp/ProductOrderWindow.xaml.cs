using Microsoft.EntityFrameworkCore;
using ShoeStoreLibrary;
using ShoeStoreLibrary.Data;
using ShoeStoreLibrary.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ShoeStoreApp
{
    public class SizeOption
    {
        public int StockItemId { get; set; }
        public decimal SizeValue { get; set; }
        public int AvailableAmount { get; set; }
        public string DisplayText => $"Размер {SizeValue} (в наличии: {AvailableAmount} шт.)";
    }

    public partial class ProductOrderWindow : Window
    {
        private readonly ProductCard _selectedCard;

        public ProductOrderWindow(ProductCard card)
        {
            InitializeComponent();
            _selectedCard = card;
            LoadProductDetails();
            RefreshCartUI();
        }

        private void LoadProductDetails()
        {
            TitleText.Text = _selectedCard.Title;
            CategoryText.Text = _selectedCard.Category;
            PriceText.Text = "Цена со скидкой: " + _selectedCard.PriceText;
            CompositionText.Text = _selectedCard.Composition;
            DescriptionText.Text = "Описание: " + _selectedCard.Description;

            ProductImage.Source = new BitmapImage(new Uri(_selectedCard.ImagePath, UriKind.RelativeOrAbsolute));

            try
            {
                var db = new ShoeStoreDbContext();
                var stockItems = db.StockItems
                    .Include(s => s.Size)
                    .Where(s => s.ProductId == _selectedCard.Id)
                    .OrderBy(s => s.Size.Size1)
                    .ToList();

                var allSizes = stockItems.Select(s => s.Size.Size1.ToString()).ToList();
                AllSizesText.Text = "Размерный ряд: " + (allSizes.Any() ? string.Join(", ", allSizes) : "нет данных");

                var available = stockItems
                    .Where(s => s.Amount > 0)
                    .Select(s => new SizeOption
                    {
                        StockItemId = s.Id,
                        SizeValue = s.Size.Size1,
                        AvailableAmount = s.Amount
                    })
                    .ToList();

                AvailableSizesComboBox.ItemsSource = available;
                if (available.Count != 0)
                    AvailableSizesComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки размеров: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddToOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableSizesComboBox.SelectedItem is not SizeOption selectedSize)
            {
                MessageBox.Show("Нет доступных размеров для заказа этой модели.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(AmountTextBox.Text.Trim(), out int amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное количество пар (целое число больше 0).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = CurrentSession.CurrentOrderItems.FirstOrDefault(i => i.StockItemId == selectedSize.StockItemId);
            int alreadyInCart = existing?.Amount ?? 0;

            if (amount + alreadyInCart > selectedSize.AvailableAmount)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно всего: {selectedSize.AvailableAmount} шт.", "Ошибка количества", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (existing is not null)
                existing.Amount += amount;
            else
                CurrentSession.CurrentOrderItems.Add(new CartItem
                {
                    StockItemId = selectedSize.StockItemId,
                    ProductName = _selectedCard.Title,
                    SizeValue = selectedSize.SizeValue,
                    Amount = amount,
                    UnitPrice = _selectedCard.FinalPriceValue
                });

            RefreshCartUI();
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is CartItem item)
            {
                CurrentSession.CurrentOrderItems.Remove(item);
                RefreshCartUI();
            }
        }

        private void RefreshCartUI()
        {
            CartListView.ItemsSource = null;
            CartListView.ItemsSource = CurrentSession.CurrentOrderItems;

            decimal total = CurrentSession.CurrentOrderItems.Sum(i => i.TotalPrice);
            OrderTotalText.Text = $"Итого по заказу: {total:0.00} руб.";
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentSession.CurrentOrderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну пару в заказ.", "Пустой заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var db = new ShoeStoreDbContext();
                var newOrder = new Order
                {
                    UserId = CurrentSession.CurrentUser!.Id,
                    Date = DateOnly.FromDateTime(DateTime.Now)
                };
                db.Orders.Add(newOrder);
                db.SaveChanges();

                foreach (var item in CurrentSession.CurrentOrderItems)
                {
                    var orderedItem = new OrderedItem
                    {
                        OrderId = newOrder.Id,
                        StockItemId = item.StockItemId,
                        Amount = item.Amount,
                        Price = item.UnitPrice
                    };
                    db.OrderedItems.Add(orderedItem);

                    var stock = db.StockItems.FirstOrDefault(s => s.Id == item.StockItemId);
                    if (stock is not null)
                        stock.Amount -= item.Amount;

                    db.SaveChanges();
                }

                CurrentSession.CurrentOrderItems.Clear();
                MessageBox.Show("Заказ успешно оформлен! Количество доступных товаров обновлено.", "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
                BackButton_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentSession.CurrentOrderItems.Count != 0)
            {
                var result = MessageBox.Show("Вы уверены, что хотите очистить весь формируемый заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    CurrentSession.CurrentOrderItems.Clear();
                    RefreshCartUI();
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
