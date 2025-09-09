using SharpSevenZip.Exceptions;
using NUnit.Framework;

namespace SharpSevenZip.Tests;

public class LibraryManagerTests : TestBase
{
    [Test]
    public void SetNonExistant7zDllLocationTest()
    {
        Assert.Throws<SharpSevenZipLibraryException>(() => SharpSevenZipBase.SetLibraryPath("null"));
    }

    [Test]
    public void CurrentLibraryFeaturesTest()
    {
        var features = SharpSevenZipBase.CurrentLibraryFeatures;

        // Exercising more code paths...
        features = SharpSevenZipBase.CurrentLibraryFeatures;

        Assert.Multiple(() =>
        {
            Assert.That(features.HasFlag(LibraryFeature.ExtractAll), Is.True);
            Assert.That(features.HasFlag(LibraryFeature.CompressAll), Is.True);
            Assert.That(features.HasFlag(LibraryFeature.Modify), Is.True);
        });
    }
}
