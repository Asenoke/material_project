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
    /// Interaction logic for CategoryUpdateWindowDialog.xaml
    /// </summary>
    public partial class CategoryUpdateWindowDialog : Window
    {
        // Автосвйоства (поля)
        public Category Category { get; private set; }
        public bool IsSaved { get; private set; }
        private int _categoryId;

        // Конструктор
        public CategoryUpdateWindowDialog(int categoryId)
        {
            InitializeComponent();
            Category = null;
            IsSaved = false;
            _categoryId = categoryId;
        }

        // Обработка загрузки окна
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData();
        }

        // Метод загрузки данных
        private async Task LoadData()
        {
            (List<Category> categories, string error) = await App.GlobalApiClient.GetCategoriesAsync();

            if (error != null)
            {
                MessageBox.Show(error);
                return;
            }

            // Ищем категорию с нужным id (LINQ выражение) 
            Category = categories?.FirstOrDefault(c => c.Id == _categoryId);

            if (Category == null)
            {
                MessageBox.Show("Категория не найдена");
                return;
            }

            NameBox.Text = Category.Name;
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

                string newName = NameBox.Text.Trim();

                // Проверка на дублирование (исключая текущую категорию)
                (List<Category> existingCategories, string checkError) = await App.GlobalApiClient.GetCategoriesAsync();
                if (checkError == null && existingCategories != null)
                {
                    if (existingCategories.Any(c => c.Id != _categoryId && c.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show("Категория с таким именем уже существует");
                        return;
                    }
                }

                try
                {
                    Category.SetName(newName);

                    (bool success, string error) = await App.GlobalApiClient.UpdateCategoryAsync(Category);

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
