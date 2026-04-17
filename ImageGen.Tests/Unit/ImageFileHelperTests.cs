using ImageGen.Infrastructure.Common;

namespace ImageGen.Tests.Unit;

public sealed class ImageFileHelperTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    [Fact]
    public async Task Creates_output_directory_if_it_does_not_exist()
    {
        var subDir = Path.Combine(_tempDir, "new-sub-folder");
        Directory.Exists(subDir).Should().BeFalse();

        await ImageFileHelper.SaveAsync(
            [1, 2, 3], subDir, "stability", seed: null, "png");

        Directory.Exists(subDir).Should().BeTrue();
    }

    [Fact]
    public async Task Returns_absolute_path_to_saved_file()
    {
        var path = await ImageFileHelper.SaveAsync(
            [0xFF, 0xD8], _tempDir, "gemini", seed: 42, "jpeg");

        Path.IsPathRooted(path).Should().BeTrue();
        File.Exists(path).Should().BeTrue();
    }

    [Fact]
    public async Task File_contains_exactly_the_bytes_provided()
    {
        byte[] expected = [10, 20, 30, 40];
        var path = await ImageFileHelper.SaveAsync(expected, _tempDir, "stability", null, "png");

        var actual = await File.ReadAllBytesAsync(path);
        actual.Should().Equal(expected);
    }

    [Fact]
    public async Task Filename_contains_provider_id()
    {
        var path = await ImageFileHelper.SaveAsync([1], _tempDir, "stability", null, "png");
        Path.GetFileName(path).Should().StartWith("stability_");
    }

    [Fact]
    public async Task Filename_contains_seed_when_provided()
    {
        var path = await ImageFileHelper.SaveAsync([1], _tempDir, "gemini", seed: 99, "png");
        Path.GetFileName(path).Should().Contain("_s99");
    }

    [Fact]
    public async Task Filename_does_not_contain_seed_marker_when_seed_is_null()
    {
        var path = await ImageFileHelper.SaveAsync([1], _tempDir, "stability", seed: null, "png");
        Path.GetFileName(path).Should().NotContain("_s");
    }

    [Fact]
    public async Task Filename_uses_requested_format_as_extension()
    {
        var path = await ImageFileHelper.SaveAsync([1], _tempDir, "gemini", null, "jpeg");
        Path.GetExtension(path).Should().Be(".jpeg");
    }

    [Fact]
    public async Task Two_consecutive_saves_produce_distinct_filenames()
    {
        var p1 = await ImageFileHelper.SaveAsync([1], _tempDir, "stability", null, "png");
        await Task.Delay(5); // ensure timestamp differs
        var p2 = await ImageFileHelper.SaveAsync([2], _tempDir, "stability", null, "png");
        p1.Should().NotBe(p2);
    }
}
