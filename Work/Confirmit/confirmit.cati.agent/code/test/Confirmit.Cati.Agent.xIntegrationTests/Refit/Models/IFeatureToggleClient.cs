using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.SurveyDesign.Common;
using Refit;

namespace Confirmit.Cati.Agent.xIntegrationTests.Refit.Models
{
    [Headers("Accept: application/json")]
    public interface IFeatureToggleClient
    {
        [Get("/featuretoggles/{toggle}")]
        Task<FeatureToggleAccessResult> FeatureToggleAccess(string toggle);

        [Post("/featuretoggles/system/features")]
        Task<FeatureToggleAccessResult> AddSystemFeatures([Body] IEnumerable<Feature> features);
    }

    public class FeatureToggleAccessResult
    {
        public bool HasAccess { get; set; }
    }

    public class Feature : IMetadataAware
    {
        public string FeatureName { get; set; }
        public string ModuleName { get; set; }
        public IModelObjectMetadata GetMetadata()
        {
            return new ModelObjectMetadata<Feature>();
        }
    }
}