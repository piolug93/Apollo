using System.Runtime.Serialization;

namespace ApolloInterop.Classes.Core
{
    [DataContract]
    public sealed class InjectionTechniqueInfo
    {
        [DataMember(Name = "id")]
        public string Id { get; set; } = string.Empty;

        [DataMember(Name = "name")]
        public string Name { get; set; } = string.Empty;

        [DataMember(Name = "domain_id")]
        public string DomainId { get; set; } = string.Empty;

        [DataMember(Name = "domain_name")]
        public string DomainName { get; set; } = string.Empty;

        [DataMember(Name = "package_checksum")]
        public string PackageChecksum { get; set; } = string.Empty;

        [DataMember(Name = "source")]
        public string Source { get; set; } = string.Empty;

        [DataMember(Name = "can_unload")]
        public bool CanUnload { get; set; }

        [DataMember(Name = "is_current")]
        public bool IsCurrent { get; set; }
    }
}
