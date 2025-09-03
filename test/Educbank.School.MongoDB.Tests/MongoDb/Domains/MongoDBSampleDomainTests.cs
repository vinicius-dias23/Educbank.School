using Educbank.School.Samples;
using Xunit;

namespace Educbank.School.MongoDB.Domains;

[Collection(SchoolTestConsts.CollectionDefinitionName)]
public class MongoDBSampleDomainTests : SampleDomainTests<SchoolMongoDbTestModule>
{

}
