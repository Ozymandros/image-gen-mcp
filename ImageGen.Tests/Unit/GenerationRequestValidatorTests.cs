namespace ImageGen.Tests.Unit;

public sealed class GenerationRequestValidatorTests
{
    private readonly GenerationRequestValidator _sut = new();

    [Fact]
    public async Task Valid_request_passes_validation()
    {
        var request = new GenerationRequest("A cat on a sofa", "16:9", Steps: 30);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Empty_prompt_fails_validation(string prompt)
    {
        var request = new GenerationRequest(prompt);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Prompt");
    }

    [Fact]
    public async Task Prompt_over_2000_chars_fails_validation()
    {
        var request = new GenerationRequest(new string('x', 2001));
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("1:1")]
    [InlineData("16:9")]
    [InlineData("9:16")]
    [InlineData("4:3")]
    [InlineData("3:4")]
    public async Task Supported_aspect_ratios_pass(string ratio)
    {
        var request = new GenerationRequest("test", ratio);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("7:3")]
    [InlineData("banana")]
    [InlineData("")]
    public async Task Unsupported_aspect_ratios_fail(string ratio)
    {
        var request = new GenerationRequest("test", ratio);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "AspectRatio");
    }

    [Theory]
    [InlineData(1)]   // minimum valid
    [InlineData(150)] // maximum valid
    public async Task Boundary_steps_pass(int steps)
    {
        var request = new GenerationRequest("test", Steps: steps);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(151)]
    public async Task Out_of_range_steps_fail(int steps)
    {
        var request = new GenerationRequest("test", Steps: steps);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Steps");
    }

    [Fact]
    public async Task Negative_seed_fails_validation()
    {
        var request = new GenerationRequest("test", Seed: -1);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Null_seed_passes_validation()
    {
        var request = new GenerationRequest("test", Seed: null);
        var result  = await _sut.ValidateAsync(request);
        result.IsValid.Should().BeTrue();
    }
}
