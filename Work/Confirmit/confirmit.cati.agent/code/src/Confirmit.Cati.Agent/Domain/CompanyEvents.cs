using System;

namespace Confirmit.Cati.Agent.Domain;

public class CompanyEvents
{
    public event Action<int> CompanyAdded;
    public event Action<int> CompanyRemoved;

    public void OnCompanyAdded(int companyId)
    {
        CompanyAdded?.Invoke(companyId);
    }

    public void OnCompanyRemoved(int companyId)
    {
        CompanyRemoved?.Invoke(companyId);
    }
}