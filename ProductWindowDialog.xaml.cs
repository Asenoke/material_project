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
    /// Interaction logic for ProductWindowDialog.xaml
    /// </summary>
    public partial class ProductWindowDialog : Window
    {
        // Автосвойства
        public Product CreatedProduct { get; private set; }
        public bool IsSaved { get; private set; }

        // Конструктор
        public ProductWindowDialog()
        {
            InitializeComponent();
            CreatedProduct = null;
            IsSaved = false;
        }

        // Обработка загрузки окна
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadComboBoxes();
        }

        // Метод загрузки данных (категорий и поставщиков в ComboBox)
        private async Task LoadComboBoxes()
        {
            (List<Category> categories, string catError) = await App.GlobalApiClient.GetCategoriesAsync();
            if (catError == null && categories != null && categories.Count > 0)
            {
                CategoryBox.ItemsSource = categories;
                CategoryBox.DisplayMemberPath = "Name";
                CategoryBox.SelectedValuePath = "Id";
            }
            else if (catError != null)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {catError}");
            }

            (List<Supplier> suppliers, string supError) = await App.GlobalApiClient.GetSuppliersAsync();
            if (supError == null && suppliers != null && suppliers.Count > 0)
            {
                SupplierBox.ItemsSource = suppliers;
                SupplierBox.DisplayMemberPath = "Name";
                SupplierBox.SelectedValuePath = "Id";
            }
            else if (supError != null)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {supError}");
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
                    Product newProduct = new Product();
                    newProduct.SetName(NameBox.Text.Trim());
                    newProduct.SetQuantity(quantity);
                    newProduct.SetPrice(price);

                    Category selectedCategory = (Category)CategoryBox.SelectedItem;
                    newProduct.SetCategoryId(selectedCategory.Id);

                    Supplier selectedSupplier = (Supplier)SupplierBox.SelectedItem;
                    newProduct.SetSupplierId(selectedSupplier.Id);

                    (bool success, string error) = await App.GlobalApiClient.CreateProductAsync(newProduct);

                    if (!success)
                    {
                        MessageBox.Show(error);
                        return;
                    }

                    CreatedProduct = newProduct;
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
