using material_project.models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;

namespace material_project.network
{
    /// <summary>
    /// Класс APiClient (взаимодейтсвие с API)
    /// </summary>
    public class ApiClient
    {
        // Поля
        private readonly HttpClient httpClient;
        private string accessToken;
        private const string BaseUrl = "http://localhost:8000/api";

        // Свойство
        public bool IsAuthenticated
        {
            get { return !string.IsNullOrEmpty(accessToken); }
        }

        // Событие истечения токена
        public event EventHandler TokenExpired;

        // Конструктор
        public ApiClient()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(BaseUrl);
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );
        }

   
        /// Унифицированный метод извлечения сообщения об ошибке из ответа сервера
        private string ExtractErrorMessage(string responseText, string defaultMessage)
        {
            try
            {
                JsonDocument errorJson = JsonDocument.Parse(responseText);
                if (errorJson.RootElement.TryGetProperty("detail", out JsonElement detailElement))
                {
                    return detailElement.GetString();
                }
                if (errorJson.RootElement.TryGetProperty("message", out JsonElement messageElement))
                {
                    return messageElement.GetString();
                }
            }
            catch (JsonException)
            {
                return $"{defaultMessage}: Некорректный ответ сервера";
            }
            catch (Exception ex)
            {
                return $"{defaultMessage}: {ex.Message}";
            }

            return $"{defaultMessage}: {responseText}";
        }


        // Обработка 401 Unauthorized
        private void HandleUnauthorized(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                accessToken = null;
                httpClient.DefaultRequestHeaders.Authorization = null;
                TokenExpired?.Invoke(this, EventArgs.Empty);
            }
        }

        // Метод авторизации пользователя
        public async Task<(bool Success, string Error)> LoginAsync(string username, string password)
        {
            try
            {
                Dictionary<string, string> formData = new Dictionary<string, string>
                {
                    { "grant_type", "password" },
                    { "username", username },
                    { "password", password },
                    { "scope", "" },
                    { "client_id", "string" },
                    { "client_secret", "string" }
                };

                FormUrlEncodedContent content = new FormUrlEncodedContent(formData);
                HttpResponseMessage response = await httpClient.PostAsync("auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    JsonDocument json = JsonDocument.Parse(result);
                    accessToken = json.RootElement.GetProperty("access_token").GetString();
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    return (true, null);
                }
                else
                {
                    string errorText = await response.Content.ReadAsStringAsync();
                    string errorMessage = ExtractErrorMessage(errorText, "Ошибка авторизации");
                    return (false, errorMessage);
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод выхода из системы
        public void Logout()
        {
            accessToken = null;
            httpClient.DefaultRequestHeaders.Authorization = null;
        }


        // Метод получения списка товаров
        public async Task<(List<Product> Products, string Error)> GetProductsAsync()
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync("/product/");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (null, ExtractErrorMessage(responseText, "Ошибка загрузки товаров"));
                }

                List<Product> products = new List<Product>();
                JsonDocument doc = JsonDocument.Parse(responseText);

                foreach (JsonElement item in doc.RootElement.EnumerateArray())
                {
                    Product product = new Product();

                    if (item.TryGetProperty("id", out JsonElement idElement))
                    {
                        product.SetId(idElement.GetInt32());
                    }

                    if (item.TryGetProperty("article", out JsonElement articleElement))
                    {
                        product.SetArticle(articleElement.GetString());
                    }

                    if (item.TryGetProperty("name", out JsonElement nameElement))
                    {
                        product.SetName(nameElement.GetString());
                    }

                    if (item.TryGetProperty("quantity", out JsonElement quantityElement))
                    { 
                        product.SetQuantity(quantityElement.GetInt32()); 
                    }

                    if (item.TryGetProperty("price", out JsonElement priceElement))
                    {
                        product.SetPrice(priceElement.GetDecimal());
                    }

                    if (item.TryGetProperty("category_id", out JsonElement categoryIdElement))
                    {
                        product.SetCategoryId(categoryIdElement.GetInt32());
                    }

                    if (item.TryGetProperty("category_name", out JsonElement categoryNameElement))
                    {
                        product.SetCategoryName(categoryNameElement.GetString());
                    }

                    // API возвращает suppliers как массив, извлекаем первого поставщика
                    if (item.TryGetProperty("suppliers", out JsonElement suppliersElement) && suppliersElement.GetArrayLength() > 0)
                    {
                        JsonElement firstSupplier = suppliersElement[0];
                        if (firstSupplier.TryGetProperty("id", out JsonElement supplierIdElement))
                            product.SetSupplierId(supplierIdElement.GetInt32());
                        if (firstSupplier.TryGetProperty("name", out JsonElement supplierNameElement))
                            product.SetSupplierName(supplierNameElement.GetString());
                    }

                    products.Add(product);
                }

                return (products, null);
            }
            catch (HttpRequestException ex)
            {
                return (null, $"Ошибка соединения: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return (null, $"Ошибка обработки данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (null, $"Ошибка: {ex.Message}");
            }
        }

        // Метод создания товара (article генерируется на сервере)
        public async Task<(bool Success, string Error)> CreateProductAsync(Product product)
        {
            try
            {
                object productData = new
                {
                    name = product.Name,
                    quantity = product.Quantity,
                    price = product.Price,
                    category_id = product.CategoryId,
                    supplier_id = product.SupplierId
                };

                HttpResponseMessage response = await httpClient.PostAsJsonAsync("/product/", productData);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка создания товара"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод обновления товара
        public async Task<(bool Success, string Error)> UpdateProductAsync(Product product)
        {
            try
            {
                object productData = new
                {
                    name = product.Name,
                    quantity = product.Quantity,
                    price = product.Price,
                    category_id = product.CategoryId,
                    supplier_id = product.SupplierId
                };

                HttpResponseMessage response = await httpClient.PatchAsJsonAsync($"/product/{product.Id}", productData);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка обновления товара"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод удаления товара
        public async Task<(bool Success, string Error)> DeleteProductAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync($"/product/{id}");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка удаления товара"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }


        // Метод получения списка поставщиков
        public async Task<(List<Supplier> Suppliers, string Error)> GetSuppliersAsync()
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync("/supplier/");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (null, ExtractErrorMessage(responseText, "Ошибка загрузки поставщиков"));
                }

                List<Supplier> suppliers = new List<Supplier>();
                JsonDocument doc = JsonDocument.Parse(responseText);

                foreach (JsonElement item in doc.RootElement.EnumerateArray())
                {
                    Supplier supplier = new Supplier();

                    if (item.TryGetProperty("id", out JsonElement idElement))
                    {
                        supplier.SetId(idElement.GetInt32());
                    }

                    if (item.TryGetProperty("name", out JsonElement nameElement))
                    {
                        supplier.SetName(nameElement.GetString());
                    }

                    if (item.TryGetProperty("inn", out JsonElement innElement))
                    {
                        supplier.SetInn(innElement.GetString());
                    }

                    if (item.TryGetProperty("contact_person", out JsonElement contactPersonElement))
                    {
                        supplier.SetContactPerson(contactPersonElement.GetString());
                    }

                    if (item.TryGetProperty("contact_phone", out JsonElement contactPhoneElement))
                    {
                        supplier.SetContactPhone(contactPhoneElement.GetString());
                    }

                    suppliers.Add(supplier);
                }

                return (suppliers, null);
            }
            catch (HttpRequestException ex)
            {
                return (null, $"Ошибка соединения: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return (null, $"Ошибка обработки данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (null, $"Ошибка: {ex.Message}");
            }
        }

        // Метод создания поставщика
        public async Task<(bool Success, string Error)> CreateSupplierAsync(Supplier supplier)
        {
            try
            {
                object supplierData = new
                {
                    name = supplier.Name,
                    inn = supplier.Inn,
                    contact_person = supplier.ContactPerson,
                    contact_phone = supplier.ContactPhone
                };

                HttpResponseMessage response = await httpClient.PostAsJsonAsync("/supplier/", supplierData);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка создания поставщика"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод обновления поставщика
        public async Task<(bool Success, string Error)> UpdateSupplierAsync(Supplier supplier)
        {
            try
            {
                var supplierData = new Dictionary<string, object>
                {
                    ["name"] = supplier.Name,
                    ["inn"] = supplier.Inn,
                    ["contact_person"] = supplier.ContactPerson,
                    ["contact_phone"] = supplier.ContactPhone
                };

                // Сериализуем вручную с сохранением имён ключей
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null
                };

                string json = JsonSerializer.Serialize(supplierData, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PatchAsync($"/supplier/{supplier.Id}", content);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, $"Ошибка обновления поставщика. Ответ: {responseText}"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод удаления поставщика
        public async Task<(bool Success, string Error)> DeleteSupplierAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync($"/supplier/{id}");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка удаления поставщика"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }


        // Метод получения списка категорий
        public async Task<(List<Category> Categories, string Error)> GetCategoriesAsync()
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync("/category/");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (null, ExtractErrorMessage(responseText, "Ошибка загрузки категорий"));
                }

                List<Category> categories = new List<Category>();
                JsonDocument doc = JsonDocument.Parse(responseText);

                foreach (JsonElement item in doc.RootElement.EnumerateArray())
                {
                    Category category = new Category();

                    if (item.TryGetProperty("id", out JsonElement idElement))
                        category.SetId(idElement.GetInt32());

                    if (item.TryGetProperty("name", out JsonElement nameElement))
                        category.SetName(nameElement.GetString());

                    categories.Add(category);
                }

                return (categories, null);
            }
            catch (HttpRequestException ex)
            {
                return (null, $"Ошибка соединения: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return (null, $"Ошибка обработки данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (null, $"Ошибка: {ex.Message}");
            }
        }

        // Метод создания категории
        public async Task<(bool Success, string Error)> CreateCategoryAsync(Category category)
        {
            try
            {
                object categoryData = new { name = category.Name };
                HttpResponseMessage response = await httpClient.PostAsJsonAsync("/category/", categoryData);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка создания категории"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод обновления категории
        public async Task<(bool Success, string Error)> UpdateCategoryAsync(Category category)
        {
            try
            {
                object categoryData = new { name = category.Name };
                HttpResponseMessage response = await httpClient.PutAsJsonAsync($"/category/{category.Id}", categoryData);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка обновления категории"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }

        // Метод удаления категории
        public async Task<(bool Success, string Error)> DeleteCategoryAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync($"/category/{id}");
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    HandleUnauthorized(response);
                    return (false, ExtractErrorMessage(responseText, "Ошибка удаления категории"));
                }

                return (true, null);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Ошибка соединения: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка: {ex.Message}");
            }
        }
    }
}
