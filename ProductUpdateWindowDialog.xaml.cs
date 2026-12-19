using material_project.models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace material_project
{
    /// <summary>
    /// Interaction logic for ProductUpdateWindowDialog.xaml
    /// </summary>
    public partial class ProductUpdateWindowDialog : Window
    {
        // Автосвойства (поля)
        public Product Product { get; private set; }
        public bool IsSaved { get; private set; }

        private List<Category> _categories;
        private List<Supplier> _suppliers;
        private int _productId;

        // Конструктор
        public ProductUpdateWindowDialog(int productId)
        {
            InitializeComponent();
            Product = null;
            IsSaved = false;
            _productId = productId;
        }

        // Обработка загрузки окна
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData();
        }

        // Метод загрузки данных
        private async Task LoadData()
        {
            try
            {
                (List<Product> products, string productError) = await App.GlobalApiClient.GetProductsAsync();

                if (productError != null)
                {
                    MessageBox.Show(productError);
                    return;
                }

                Product = products?.FirstOrDefault(p => p.Id == _productId);

                if (Product == null)
                {
                    MessageBox.Show("Товар не найден");
                    return;
                }

                // Загружаем категории в ComboBox
                (List<Category> categories, string categoryError) = await App.GlobalApiClient.GetCategoriesAsync();
                if (categoryError == null && categories != null)
                {
                    _categories = categories;
                    CategoryBox.ItemsSource = _categories;
                    CategoryBox.DisplayMemberPath = "Name";
                    CategoryBox.SelectedValuePath = "Id";
                    CategoryBox.SelectedValue = Product.CategoryId;
                }
                else if (categoryError != null)
                {
                    MessageBox.Show($"Ошибка загрузки категорий: {categoryError}");
                }

                // Загружаем поставщиков в ComboBox
                (List<Supplier> suppliers, string supplierError) = await App.GlobalApiClient.GetSuppliersAsync();
                if (supplierError == null && suppliers != null)
                {
                    _suppliers = suppliers;
                    SupplierBox.ItemsSource = _suppliers;
                    SupplierBox.DisplayMemberPath = "Name";
                    SupplierBox.SelectedValuePath = "Id";
                    SupplierBox.SelectedValue = Product.SupplierId;
                }
                else if (supplierError != null)
                {
                    MessageBox.Show($"Ошибка загрузки поставщиков: {supplierError}");
                }

                NameBox.Text = Product.Name;
                QuantityBox.Text = Product.Quantity.ToString();
                PriceBox.Text = Product.Price.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // Обработка кнопки сохранить
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveButton.IsEnabled = false;
            SaveButton.Content = "Сохранение...";

            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование товара");
                    return;
                }

                if (CategoryBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию");
                    return;
                }

                if (SupplierBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите поставщика");
                    return;
                }

                if (string.IsNullOrWhiteSpace(QuantityBox.Text))
                {
                    MessageBox.Show("Введите количество");
                    return;
                }

                if (string.IsNullOrWhiteSpace(PriceBox.Text))
                {
                    MessageBox.Show("Введите цену");
                    return;
                }

                if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Количество должно быть положительным целым числом");
                    return;
                }

                if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Цена должна быть положительным числом");
                    return;
                }

                try
                {
                    Product.SetName(NameBox.Text.Trim());
                    Product.SetQuantity(quantity);
                    Product.SetPrice(price);

                    Category selectedCategory = (Category)CategoryBox.SelectedItem;
                    Product.SetCategoryId(selectedCategory.Id);

                    Supplier selectedSupplier = (Supplier)SupplierBox.SelectedItem;
                    Product.SetSupplierId(selectedSupplier.Id);

                    (bool success, string error) = await App.GlobalApiClient.UpdateProductAsync(Product);

                    if (!success)
                    {
                        MessageBox.Show(error);
                        return;
                    }

                    IsSaved = true;
                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            finally
            {
                SaveButton.IsEnabled = true;
                SaveButton.Content = "Сохранить";
            }
        }

        // Обработка кнопки отмена
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
