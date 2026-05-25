using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.NetCore.Cati.Framework.Services
{
    public interface ICompanyNameProvider
    {
        string Get(int companyId);
    }

    public class CompanyNameProvider : ICompanyNameProvider
    {
        private readonly IMemoryCache _cache;
        private readonly CompanyRepository _companyRepository;

        public CompanyNameProvider(IMemoryCache cache, CompanyRepository companyRepository)
        {
            _cache = cache;
            _companyRepository = companyRepository;
        }

        public string Get(int companyId)
        {
            return _cache.GetOrCreate($"GetCompanyName.{companyId}", entry =>
            {
                try
                {
                    var name = _companyRepository.GetCompanyName(companyId);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);
                    return name;
                }
                catch
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60);
                    return "Unknown";
                }
            });
        }
    }
}