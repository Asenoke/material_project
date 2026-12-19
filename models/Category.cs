using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace material_project.models
{
    /// <summary>
    /// Класс категории товара
    /// </summary>
    public class Category
    {
        // Автосвойства
        public int Id { get; private set; }
        public string Name { get; private set; }

        // Метод присвоения id
        public bool SetId(int newId)
        {
            try
            {
                Id = newId;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении id");
                return false;
            }
        }

        // Метод присвоения имени
        public bool SetName(string newName)
        {
            try
            {
                Name = newName;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении названия категории");
                return false;
            }
        }
    }
}
