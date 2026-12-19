using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace material_project.models
{
    /// <summary>
    /// Класс Product
    /// </summary>
    public class Product
    {
        // Автосвойства
        public int Id { get; private set; }
        public string Article {  get; private set; }
        public string Name { get; private set; }
        public int CategoryId { get; private set; }
        public int SupplierId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }
        public string CategoryName { get; private set; }
        public string SupplierName { get; private set; }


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

        // Метод присвоения артикула
        public bool SetArticle(string newArticle)
        {
            try
            {
                Article = newArticle;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении артикула");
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
                MessageBox.Show("Ошибка при сохранении названия товара");
                return false;
            }
        }

        // Метод присвоения id новой категории
        public bool SetCategoryId(int newCategoryId)
        {
            try
            {
                CategoryId = newCategoryId;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении id категории");
                return false;
            }
        }

        // Метод присвоения id поставщика
        public bool SetSupplierId(int newSupplierId)
        {
            try
            {
                SupplierId = newSupplierId;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении id категории");
                return false;
            }
        }

        // Метод присвоения названия категории
        public bool SetCategoryName(string newCategoryName)
        {
            try
            {
                CategoryName = newCategoryName;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении названия категории");
                return false;
            }
        }

        // Метод присвоения названия поставщика
        public bool SetSupplierName(string newSupplierName)
        {
            try
            {
                SupplierName = newSupplierName;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении названия поставщика");
                return false;
            }
        }

        // Метод присвоения нового кол-ва товара
        public bool SetQuantity(int newQuantity)
        {
            try
            {
                Quantity = newQuantity;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении кол-ва товара");
                return false;
            }
        }

        // Метод присвоения цены
        public bool SetPrice(decimal newPrice)
        {
            try
            {
                Price = newPrice;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении цены");
                return false;
            }
        }
    }
}
