using System;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryMultimodeServiceFactory : IMultimodeServiceFactory
    {
        public MemorySupervisorService MemorySupervisorService { get; set; }
        private readonly ITelephonyManagementService _telephonyManagementService;
        
        public MemoryMultimodeServiceFactory(ITelephonyManagementService telephonyManagementService,
            MemoryMultimodeManagementService memoryMultimodeManagementService)
        {
            _telephonyManagementService = telephonyManagementService;

            MultimodeManagementInstance = memoryMultimodeManagementService;
        }

        public ISupervisorService CreateSupervisorService(int companyId)
        {
            return MemorySupervisorService ??= new MemorySupervisorService();
        }

        public MemoryMultimodeManagementService MultimodeManagementInstance { get; }

        public IMultimodeManagementService CreateManagementService(int companyId)
        {
            return MultimodeManagementInstance;
        }

        public ITelephonyManagementService CreateTelephonyManagementService(int companyId)
        {
            return _telephonyManagementService;
        }
    }
}
