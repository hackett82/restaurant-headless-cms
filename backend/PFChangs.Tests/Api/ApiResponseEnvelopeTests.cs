using System.Text.Json;
using Xunit;
using FluentAssertions;
using PFChangs.Core.Common;

namespace PFChangs.Tests.Api;

public class ApiResponseEnvelopeTests
{
    [Fact]
    public void ApiResponse_SerializesToCamelCase()
    {
        var response = ApiResponse<string>.Ok("test-data");
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var json = JsonSerializer.Serialize(response, options);
        var doc = JsonDocument.Parse(json);

        doc.RootElement.TryGetProperty("success", out _).Should().BeTrue(
            because: "ApiResponse must serialise 'Success' as 'success' (camelCase)");
        doc.RootElement.TryGetProperty("data", out _).Should().BeTrue(
            because: "ApiResponse must serialise 'Data' as 'data' (camelCase)");
    }

    [Fact]
    public void ApiResponse_Ok_HasSuccessTrue()
    {
        var response = ApiResponse<string>.Ok("value");
        response.Success.Should().BeTrue();
        response.Data.Should().Be("value");
        response.Errors.Should().BeNull();
    }

    [Fact]
    public void ApiResponse_Fail_HasSuccessFalse()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["field"] = ["Field is required."]
        };
        var response = ApiResponse<string>.Fail(errors);
        response.Success.Should().BeFalse();
        response.Data.Should().BeNull();
        response.Errors.Should().ContainKey("field");
    }

    [Fact]
    public void ApiResponse_Fail_ErrorsKeyedByFieldName()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["heroHeadline"] = ["Hero headline is required."],
            ["heroCTAPrimaryUrl"] = ["CTA URL must be a valid path."]
        };
        var response = ApiResponse<string>.Fail(errors);
        response.Errors.Should().ContainKeys("heroHeadline", "heroCTAPrimaryUrl");
    }
}
