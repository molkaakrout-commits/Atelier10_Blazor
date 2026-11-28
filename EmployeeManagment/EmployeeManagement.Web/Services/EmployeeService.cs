using System.Net.Http.Json;
using System.Text.Json;
using EmployeeManagement.Models;

namespace EmployeeManagement.Web.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient httpClient;

        public EmployeeService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return (await httpClient.GetFromJsonAsync<Employee[]>("api/employees"))!;
        }

        public async Task<Employee> GetEmployee(int id)
        {
            return (await httpClient.GetFromJsonAsync<Employee>($"api/employees/{id}"))!;
        }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            return await SendEmployeeAsync(HttpMethod.Post, "api/employees", employee,
                "Impossible de créer l'employé.");
        }

        public async Task<Employee> UpdateEmployee(Employee employee)
        {
            return await SendEmployeeAsync(HttpMethod.Put, $"api/employees/{employee.EmployeeId}", employee,
                "Impossible de mettre à jour l'employé.");
        }

        public async Task DeleteEmployee(int id)
        {
            var response = await httpClient.DeleteAsync($"api/employees/{id}");
            await EnsureSuccessAsync(response, "Impossible de supprimer l'employé.");
        }

        private async Task<Employee> SendEmployeeAsync(HttpMethod method, string requestUri,
            Employee employee, string fallbackMessage)
        {
            employee.Department = null;

            using var request = new HttpRequestMessage(method, requestUri)
            {
                Content = JsonContent.Create(employee)
            };

            var response = await httpClient.SendAsync(request);
            await EnsureSuccessAsync(response, fallbackMessage);

            return (await response.Content.ReadFromJsonAsync<Employee>())!;
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response, string fallbackMessage)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var message = await ReadErrorMessageAsync(response.Content);
            throw new HttpRequestException(string.IsNullOrWhiteSpace(message) ? fallbackMessage : message);
        }

        private static async Task<string?> ReadErrorMessageAsync(HttpContent content)
        {
            var raw = await content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            try
            {
                using var document = JsonDocument.Parse(raw);
                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                {
                    return root.GetString();
                }

                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = errors.EnumerateObject()
                        .SelectMany(property => property.Value.ValueKind == JsonValueKind.Array
                            ? property.Value.EnumerateArray().Select(item => item.GetString())
                            : Enumerable.Repeat(property.Value.GetString(), 1))
                        .Where(message => !string.IsNullOrWhiteSpace(message))
                        .ToArray();

                    if (messages.Length > 0)
                    {
                        return string.Join(" ", messages);
                    }
                }

                if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                {
                    return title.GetString();
                }

                if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                {
                    return detail.GetString();
                }
            }
            catch (JsonException)
            {
            }

            return raw.Length > 300 ? raw.Substring(0, 300) + "..." : raw;
        }
    }
}
