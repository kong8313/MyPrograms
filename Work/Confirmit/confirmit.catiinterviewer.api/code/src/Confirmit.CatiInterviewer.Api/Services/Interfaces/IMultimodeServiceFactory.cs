namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IMultimodeServiceFactory
    {
        ISupervisorService CreateSupervisorService(int companyId);
        IMultimodeManagementService CreateManagementService(int companyId);
        ITelephonyManagementService CreateTelephonyManagementService(int companyId);
    }
}
