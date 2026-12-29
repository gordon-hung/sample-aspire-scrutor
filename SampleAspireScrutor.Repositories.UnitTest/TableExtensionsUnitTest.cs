using SampleAspireScrutor.Repositories.Extensions;
using SampleAspireScrutor.Repositories.Models;

namespace SampleAspireScrutor.Repositories.UnitTest;

public class TableExtensionsUnitTest
{
	[Fact]
	public void GetTableName_WithTableAttribute_ReturnsAttributeName()
		=> Assert.Equal("user", typeof(User).GetTableName());

	[Fact]
	public void GetTableName_WithoutTableAttribute_ReturnsTypeName()
		=> Assert.Equal(nameof(TableExtensionsUnitTest), typeof(TableExtensionsUnitTest).GetTableName());
}
