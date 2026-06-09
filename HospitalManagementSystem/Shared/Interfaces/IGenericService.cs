namespace HospitalManagementSystem.Shared.Interfaces;
public interface IGenericService<T>
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
}
