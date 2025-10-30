namespace EmployeeTracker.Service
{
    public interface IEmployeeUpdateService
    {
        Task<bool> UpdateFromLinkedInAsync(int employeeId, CancellationToken ct = default);
    }
}
