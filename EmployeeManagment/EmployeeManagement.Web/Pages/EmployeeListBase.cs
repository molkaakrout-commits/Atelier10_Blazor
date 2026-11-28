using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeListBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService { get; set; } = default!;

        [Inject]
        public IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        public IEnumerable<Employee>? Employees { get; set; }

        public List<Department> Departments { get; set; } = new List<Department>();

        public string? ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }

        public bool IsDeleting { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ReadStatusFromQuery();
            await LoadEmployeesAsync();
        }

        public async Task LoadEmployeesAsync()
        {
            ErrorMessage = null;

            try
            {
                var employeesTask = EmployeeService.GetEmployees();
                var departmentsTask = DepartmentService.GetDepartments();

                await Task.WhenAll(employeesTask, departmentsTask);

                Employees = (await employeesTask).ToList();
                Departments = (await departmentsTask).ToList();
            }
            catch (Exception exception)
            {
                Employees = Enumerable.Empty<Employee>();
                ErrorMessage = exception.Message;
            }
        }

        public string GetDepartmentName(Employee employee)
        {
            return Departments.FirstOrDefault(department => department.DepartmentId == employee.DepartmentId)
                ?.DepartmentName ?? "-";
        }

        public async Task DeleteEmployeeAsync(Employee employee)
        {
            ErrorMessage = null;
            SuccessMessage = null;

            var confirmed = await JSRuntime.InvokeAsync<bool>("confirm",
                $"Supprimer {employee.FirstName} {employee.LastName} ?");

            if (!confirmed)
            {
                return;
            }

            IsDeleting = true;

            try
            {
                await EmployeeService.DeleteEmployee(employee.EmployeeId);
                await LoadEmployeesAsync();

                if (string.IsNullOrWhiteSpace(ErrorMessage))
                {
                    SuccessMessage = "Employé supprimé.";
                }
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
            finally
            {
                IsDeleting = false;
            }
        }

        private void ReadStatusFromQuery()
        {
            var uri = NavigationManager.Uri;
            var queryIndex = uri.IndexOf('?');

            if (queryIndex < 0)
            {
                return;
            }

            foreach (var part in uri.Substring(queryIndex + 1)
                         .Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var pair = part.Split('=', 2);

                if (pair.Length == 2 && pair[0] == "message")
                {
                    SuccessMessage = Uri.UnescapeDataString(pair[1]).Replace('+', ' ');
                }
            }
        }
    }
}
