using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class CreateEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IDepartmentService DepartmentService { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        public Employee Employee { get; set; } = new Employee
        {
            DateOfBrith = DateTime.Today,
            PhotoPath = "photo1.png"
        };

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

        protected async Task CreateEmployee()
        {
            ErrorMessage = null;
            IsSaving = true;

            try
            {
                await EmployeeService.AddEmployee(Employee);
                NavigationManager.NavigateTo(
                    $"/EmployeeList?message={Uri.EscapeDataString("Employé créé")}");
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
