using Educbank.School.MongoDB;
using Educbank.School.Samples;
using Xunit;

namespace Educbank.School.MongoDb.Applications;

[Collection(SchoolTestConsts.CollectionDefinitionName)]
public class MongoDBSampleAppServiceTests : SampleAppServiceTests<SchoolMongoDbTestModule>
{

}
