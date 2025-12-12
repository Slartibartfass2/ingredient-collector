using System.Text.Json;

namespace IngredientCollectorBackend.Tests;

public static class TestHelper {
    public static readonly JsonSerializerOptions SerializerOptions = new() {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}
