using System.Runtime.Serialization;

namespace ApolloInterop.Classes.Core
{
    [DataContract]
    public sealed class InjectionTechniqueCandidate
    {
        [DataMember(Name = "name")]
        public string Name { get; set; } = string.Empty;

        [DataMember(Name = "existing_count")]
        public int ExistingCount { get; set; }

        [DataMember(Name = "package_checksum")]
        public string PackageChecksum { get; set; } = string.Empty;

        [DataMember(Name = "is_loaded")]
        public bool IsLoaded { get; set; }

        [DataMember(Name = "loaded_id")]
        public string LoadedId { get; set; } = string.Empty;

        [DataMember(Name = "loaded_domain_id")]
        public string LoadedDomainId { get; set; } = string.Empty;

        [DataMember(Name = "loaded_domain_name")]
        public string LoadedDomainName { get; set; } = string.Empty;
    }
}
