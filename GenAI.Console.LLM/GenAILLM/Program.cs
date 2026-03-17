using System.Text;
using System.Text.Json;

string calculatorPath = Path.Combine("..", "..", "..", "Calculator.cs");
if (!File.Exists(calculatorPath))
{
    Console.WriteLine("Calculator.cs not found.");
    return;
}

string methodCode = await File.ReadAllTextAsync(calculatorPath);
Console.WriteLine("Loaded Calculator.cs");

var prompt = $"Write a real xUnit test for the following C# method: {methodCode}. Do not use Moq or mocking. Just create a real test that calls the method and asserts the result.";

var client = new HttpClient();

var requestBody = new
{
    model = "phogpt-4b-chat",
    messages = new[]
    {
        new { role = "user", content = prompt }
    }
};

var json = JsonSerializer.Serialize(requestBody);
var content = new StringContent(json, Encoding.UTF8, "application/json");

try
{
    var response = await client.PostAsync("http://127.0.0.1:1234/v1/chat/completions", content);
    var responseText = await response.Content.ReadAsStringAsync();

    using var doc = JsonDocument.Parse(responseText);
    var unitTestCode = doc.RootElement
        .GetProperty("choices")[0]
        .GetProperty("message")
        .GetProperty("content")
        .GetString();

    Console.WriteLine("\nGenerated Unit Test:\n");
    Console.WriteLine(unitTestCode);

    string solutionRoot = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..");
    string testProjectPath = Path.GetFullPath(Path.Combine(solutionRoot, "..", "GenAILLMTests", "GeneratedTests.cs"));

    Directory.CreateDirectory(Path.GetDirectoryName(testProjectPath)!);
    await File.WriteAllTextAsync(testProjectPath, unitTestCode!);
    Console.WriteLine("\nĐã lưu vào GeneratedTests.cs");
}
catch (Exception ex)
{
    Console.WriteLine("Error calling LLM: " + ex.Message);
}