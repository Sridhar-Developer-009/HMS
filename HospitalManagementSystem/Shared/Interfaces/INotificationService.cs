using HospitalManagementSystem.NotificationManagement.Models;
namespace HospitalManagementSystem.Shared.Interfaces;
public interface INotificationService
{
    Task<bool> SendSystemNotificationAsync(NotificationLog log);
}
