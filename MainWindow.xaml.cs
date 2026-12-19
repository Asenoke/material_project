using material_project.models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace material_project
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Конструктор
        public MainWindow()
        {
            InitializeComponent();

            // Подписываемся на событие истечения токена
            App.GlobalApiClient.TokenExpired += OnTokenExpired;
        }

        // Обработка истечения токена
        private void OnTokenExpired(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show("Сессия истекла. Требуется повторная авторизация.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);

                AuthWindow authWindow = new AuthWindow();
                authWindow.Show();
                this.Close();
            });
        }

        // Обработка ошибок (автоматически исчезнет через 3с)
        private void ShowMessage(string message, bool isError = true)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = isError
                ? (System.Windows.Media.Brush)FindResource("DangerColor")
                : (System.Windows.Media.Brush)FindResource("SuccessColor");
            StatusTextBlock.Visibility = Visibility.Visible;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, e) =>
            {
                StatusTextBlock.Visibility = Visibility.Collapsed;
                timer.Stop();
            };
            timer.Start();
        }

        // обработка загрузки окна
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!App.GlobalApiClient.IsAuthenticated)
            {
                MessageBox.Show("Требуется авторизация", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }
            await LoadAllData();
        }

        // Метод загрузки всех данных
        private async Task LoadAllData()
        {
            await LoadProducts();
            await LoadSuppliers();
            await LoadCategories();
        }

        // Обработка загрузки товаров
        private async Task LoadProducts()
        {
            (List<Product> products, string error) = await App.GlobalApiClient.GetProductsAsync();
            if (error != null)
            {
                ShowMessage(error);
            }
            else
            {
                ProductsGrid.ItemsSource = products;
            }
        }

        // Обработка загрузки поставщиков
        private async Task LoadSuppliers()
        {
            (List<Supplier> suppliers, string error) = await App.GlobalApiClient.GetSuppliersAsync();
            if (error != null)
            {
                ShowMessage(error);
            }
            else
            {
                SuppliersGrid.ItemsSource = suppliers;
            }
        }

        // Обработка загрузки категорий
        private async Task LoadCategories()
        {
            (List<Category> categories, string error) = await App.GlobalApiClient.GetCategoriesAsync();
            if (error != null)
            {
                ShowMessage(error);
            }
            else
            {
                CategoriesGrid.ItemsSource = categories;
            }
        }

        // Обработка обновления товаров
        private async void RefreshProductButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadProducts();
        }

        // Обработка добавления товара
        private async void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductWindowDialog dialog = new ProductWindowDialog();
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {
                await LoadProducts();
                ShowMessage("Товар добавлен", false);
            }
        }

        // Обработка редактирования товара
        private async void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            Product selected = (Product)ProductsGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите товар");
                return;
            }

            ProductUpdateWindowDialog dialog = new ProductUpdateWindowDialog(selected.Id);
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {
                (bool success, string error) = await App.GlobalApiClient.UpdateProductAsync(dialog.Product);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadProducts();
                    ShowMessage("Товар обновлён", false);
                }
            }
        }

        // Обработка удаления товара
        private async void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            Product selected = (Product)ProductsGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите товар");
                return;
            }

            if (MessageBox.Show($"Удалить товар '{selected.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                (bool success, string error) = await App.GlobalApiClient.DeleteProductAsync(selected.Id);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadProducts();
                    ShowMessage("Товар удалён", false);
                }
            }
        }

        // Обработка двойного клика по товару
        private async void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Product selected = (Product)ProductsGrid.SelectedItem;
            if (selected != null)
            {
                ProductUpdateWindowDialog dialog = new ProductUpdateWindowDialog(selected.Id);
                if (dialog.ShowDialog() == true && dialog.IsSaved)
                {
                    (bool success, string error) = await App.GlobalApiClient.UpdateProductAsync(dialog.Product);
                    if (success)
                    {
                        await LoadProducts();
                    }
                    else
                    {
                        ShowMessage(error);
                    }
                }
            }
        }

        // Обработка обновления поставщиков
        private async void RefreshSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadSuppliers();
        }

        // Обработка добавления поставщика
        private async void AddSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            SupplierWindowDialog dialog = new SupplierWindowDialog();
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {
                await LoadSuppliers();
                ShowMessage("Поставщик добавлен", false);
            }
        }

        // Обработка редактирования поставщика
        private async void EditSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            Supplier selected = (Supplier)SuppliersGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите поставщика");
                return;
            }

            SupplierUpdateWindowDialog dialog = new SupplierUpdateWindowDialog(selected.Id);
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {
                (bool success, string error) = await App.GlobalApiClient.UpdateSupplierAsync(dialog.Supplier);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadSuppliers();
                    ShowMessage("Поставщик обновлён", false);
                }
            }
        }

        // Обработка удаления поставщика
        private async void DeleteSupplierButton_Click(object sender, RoutedEventArgs e)
        {
            Supplier selected = (Supplier)SuppliersGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите поставщика");
                return;
            }

            if (MessageBox.Show($"Удалить поставщика '{selected.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                (bool success, string error) = await App.GlobalApiClient.DeleteSupplierAsync(selected.Id);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadSuppliers();
                    ShowMessage("Поставщик удалён", false);
                }
            }
        }

        // Обработка двойного клика по поставщику
        private async void SuppliersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Supplier selected = (Supplier)SuppliersGrid.SelectedItem;
            if (selected != null)
            {
                SupplierUpdateWindowDialog dialog = new SupplierUpdateWindowDialog(selected.Id);
                if (dialog.ShowDialog() == true && dialog.IsSaved)
                {
                    (bool success, string error) = await App.GlobalApiClient.UpdateSupplierAsync(dialog.Supplier);
                    if (success)
                    {
                        await LoadSuppliers();
                    }
                    else
                    {
                        ShowMessage(error);
                    }
                }
            }
        }

        // Обработка обновления категорий
        private async void RefreshCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadCategories();
        }

        // Обработка добавления категории
        private async void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            CategoryWindowDialog dialog = new CategoryWindowDialog();
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {

                await LoadCategories();
                ShowMessage("Категория добавлена", false);

            }
        }

        // Обработка редактирования категории
        private async void EditCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Category selected = (Category)CategoriesGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите категорию");
                return;
            }

            CategoryUpdateWindowDialog dialog = new CategoryUpdateWindowDialog(selected.Id);
            if (dialog.ShowDialog() == true && dialog.IsSaved)
            {
                (bool success, string error) = await App.GlobalApiClient.UpdateCategoryAsync(dialog.Category);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadCategories();
                    ShowMessage("Категория обновлена", false);
                }
            }
        }

        // Обработка удаления категории
        private async void DeleteCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Category selected = (Category)CategoriesGrid.SelectedItem;
            if (selected == null)
            {
                ShowMessage("Выберите категорию");
                return;
            }

            if (MessageBox.Show($"Удалить категорию '{selected.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                (bool success, string error) = await App.GlobalApiClient.DeleteCategoryAsync(selected.Id);
                if (!success)
                {
                    ShowMessage(error);
                }
                else
                {
                    await LoadCategories();
                    ShowMessage("Категория удалена", false);
                }
            }
        }

        // Обработка двойного клика по категории
        private async void CategoriesGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Category selected = (Category)CategoriesGrid.SelectedItem;
            if (selected != null)
            {
                CategoryUpdateWindowDialog dialog = new CategoryUpdateWindowDialog(selected.Id);
                if (dialog.ShowDialog() == true && dialog.IsSaved)
                {
                    (bool success, string error) = await App.GlobalApiClient.UpdateCategoryAsync(dialog.Category);
                    if (success)
                    {
                        await LoadCategories();
                    }
                    else
                    {
                        ShowMessage(error);
                    }
                }
            }
        }

        // Обработка закрытия окна
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Отписываемся от события
            App.GlobalApiClient.TokenExpired -= OnTokenExpired;

            if (MessageBox.Show("Вы уверены?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}