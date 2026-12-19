using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Xml.Linq;

namespace material_project.models
{
    /// <summary>
    /// Класс Supplier
    /// </summary>
    public class Supplier
    {
        // Автосвойства
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Inn { get; private set; }
        public string ContactPerson { get; private set; }
        public string ContactPhone { get; private set; }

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
                MessageBox.Show("Ошибка при сохранении названия");
                return false;
            }
        }

        // Метод присвоения инн
        public bool SetInn(string newInn) 
        {
            try
            {
                Inn = newInn;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении инн");
                return false;
            }
        }

        // Метод присвоения контактного лица
        public bool SetContactPerson(string newContactPerson)
        {
            try
            {
                ContactPerson = newContactPerson;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении контактного лица");
                return false;
            }
        }

        // Метод присвоения номера телефона для связи 
        public bool SetContactPhone(string newContactPhone)
        {
            try
            {
                ContactPhone = newContactPhone;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении контактого номера телефона");
                return false;
            }
        }
    }
}
