using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Xml.Linq;

namespace material_project.models
{
    /// <summary>
    /// Класс User
    /// </summary>
    public class User
    {
        // Автосвойства
        public int Id { get; private set; }
        public string Login { get; private set; }
        public string Password { get; private set; }
        public int Role {  get; private set; }
       
        // Метод присвоения id
        public bool SetId(int newId)
        {
            try
            {
                Id = newId;
                return true;
            }
            catch(Exception error)
            {
                MessageBox.Show("Ошибка при сохранении id");
                return false;
            }
            

        }

        // Метод присвоения логина
        public bool SetLogin(string newLogin)
        {
            try
            {
                Login = newLogin;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Ошибка при сохранении логина");
                return false;
            }
        }

        // Метод присвоения пароля
        public bool SetPassword(string newPassword)
        {
            try
            {
                Password = newPassword;
                return true;
            }
            catch(Exception error)
            {
                MessageBox.Show("Ошибка при сохранении пароля");
                return false;
            }
        }

        // Метод присвоения роли
        public bool SetRole(int newRole)
        { 
            try
            {
                Role = newRole;
                return true;
            }
            catch(Exception error)
            {
                MessageBox.Show("Ошибка при сохранении роли");
                return false;
            }
            
        }
    }
}
