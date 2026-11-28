using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public string Id { get; set; } = string.Empty;

        public Employee Employee { get; set; } = new Employee();

        public List<Department> Departments { get; set; } = new List<Department>();

        public int DepartmentId
        {
            get => Employee.DepartmentId;
            set => Employee.DepartmentId = value;
        }

        public bool IsLoading { get; set; } = true;

        public bool IsSaving { get; set; }

        public string? ErrorMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                if (!int.TryParse(Id, out var employeeId))
                {
                    ErrorMessage = "Identifiant d'employé invalide.";
                    return;
                }

                Employee = await EmployeeService.GetEmployee(employeeId);
                Departments = (await DepartmentService.GetDepartments()).ToList();
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task UpdateEmployee()
        {
            ErrorMessage = null;
            IsSaving = true;

            try
            {
                await EmployeeService.UpdateEmployee(Employee);
                NavigationManager.NavigateTo(
                    $"/EmployeeList?message={Uri.EscapeDataString("Employé mis à jour")}");
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
            finally
            {
                IsSaving = false;
            }
        }
    }
}
