namespace WebApplication1.Interfaces
{
    public interface IServiceFactory
    {
        IStudentService CreateStudentService(string implementationType);
        IRoomService CreateRoomService(string implementationType);
        IApplicationService CreateApplicationService(string implementationType);
        IAllocationService CreateAllocationService(string implementationType);
        IPaymentService CreatePaymentService(string implementationType);
        IComplaintService CreateComplaintService(string implementationType);
    }
    
    public enum ImplementationType
    {
        LINQ,
        StoredProcedure
    }
}