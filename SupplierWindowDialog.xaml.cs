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
    /// Interaction logic for SupplierWindowDialog.xaml
    /// </summary>
    public partial class SupplierWindowDialog : Window
    {
        // Автосвойства
        public Supplier CreatedSupplier { get; private set; }
        public bool IsSaved { get; private set; }

        // Конструктор
        public SupplierWindowDialog()
        {
            InitializeComponent();
            CreatedSupplier = null;
            IsSaved = false;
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

                Supplier newSupplier = new Supplier();
                newSupplier.SetName(NameBox.Text.Trim());
                newSupplier.SetInn(InnBox.Text.Trim());
                newSupplier.SetContactPerson(ContactPersonBox.Text?.Trim());
                newSupplier.SetContactPhone(ContactPhoneBox.Text?.Trim());

                (bool success, string error) = await App.GlobalApiClient.CreateSupplierAsync(newSupplier);

                if (!success)
                {
                    MessageBox.Show(error);
                    return;
                }

                CreatedSupplier = newSupplier;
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
