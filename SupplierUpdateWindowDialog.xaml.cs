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
    /// Interaction logic for SupplierUpdateWindowDialog.xaml
    /// </summary>
    public partial class SupplierUpdateWindowDialog : Window
    {
        // Поля
        public Supplier Supplier { get; private set; }
        public bool IsSaved { get; private set; }
        private int _supplierId;

        // Конструктор
        public SupplierUpdateWindowDialog(int supplierId)
        {
            InitializeComponent();
            Supplier = null;
            IsSaved = false;
            _supplierId = supplierId;
        }

        // Обработка загрузки окна
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData();
        }


        // Метод загрузки данных
        private async Task LoadData()
        {
            (List<Supplier> suppliers, string error) = await App.GlobalApiClient.GetSuppliersAsync();

            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            // поиск поставщика с нужным id (LINQ выражение)
            Supplier = suppliers?.FirstOrDefault(s => s.Id == _supplierId);

            if (Supplier == null)
            {
                MessageBox.Show("Поставщик не найден");
                return;
            }

            NameBox.Text = Supplier.Name;
            InnBox.Text = Supplier.Inn;
            ContactPersonBox.Text = Supplier.ContactPerson;
            ContactPhoneBox.Text = Supplier.ContactPhone;
        }

        // Обработка кнопки Сохранить
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveButton.IsEnabled = false;
            SaveButton.Content = "Сохранение...";

            try
            {
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите наименование поставщика");
                    return;
                }

                if (string.IsNullOrWhiteSpace(InnBox.Text))
                {
                    MessageBox.Show("Введите ИНН");
                    return;
                }

                Supplier.SetName(NameBox.Text?.Trim());
                Supplier.SetInn(InnBox.Text?.Trim());
                Supplier.SetContactPerson(ContactPersonBox.Text?.Trim());
                Supplier.SetContactPhone(ContactPhoneBox.Text?.Trim());

                (bool success, string error) = await App.GlobalApiClient.UpdateSupplierAsync(Supplier);

                if (!success)
                {
                    MessageBox.Show(error ?? "Ошибка обновления поставщика");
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
