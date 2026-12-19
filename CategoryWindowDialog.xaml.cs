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
    /// Interaction logic for CategoryWindowDialog.xaml
    /// </summary>
    public partial class CategoryWindowDialog : Window
    {
        // Автосвойства
        public Category CreatedCategory { get; private set; }
        public bool IsSaved { get; private set; }

        // Конструктор
        public CategoryWindowDialog()
        {
            InitializeComponent();
            CreatedCategory = null;
            IsSaved = false;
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
                    MessageBox.Show("Введите наименование категории");
                    return;
                }

                string categoryName = NameBox.Text.Trim();

                // Проверка на дублирование
                (List<Category> existingCategories, string checkError) = await App.GlobalApiClient.GetCategoriesAsync();
                if (checkError == null && existingCategories != null)
                {
                    if (existingCategories.Any(c => c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show("Категория с таким именем уже существует");
                        return;
                    }
                }

                try
                {
                    Category newCategory = new Category();
                    newCategory.SetName(categoryName);

                    (bool success, string error) = await App.GlobalApiClient.CreateCategoryAsync(newCategory);

                    if (!success)
                    {
                        MessageBox.Show(error);
                        return;
                    }

                    CreatedCategory = newCategory;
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
