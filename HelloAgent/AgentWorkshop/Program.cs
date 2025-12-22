// Program.cs — "Hello, AI Agents!"
// A straightforward introduction to the Microsoft Agent Framework in .NET 8.

using System;
using System.Threading.Tasks;
using OpenAI; // Official OpenAI SDK used by the agent extensions

internal class Program
{
    private static async Task Main(string[] args)
    {
        // 1. Add your API key.
        // For local experiments, hardcoding is fine.
         const string apiKey = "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";

        if (apiKey.Contains("YOUR_API_KEY_HERE"))
        {
            Console.WriteLine("Please insert your API key before running the application.");
            return;
        }

        // 2. Create an OpenAI client.
        // This client communicates with the model.
        var client = new OpenAIClient(apiKey);

        // 3. Wrap the model as an AI agent.
        // "gpt-4o-mini" is a compact, fast model suitable for simple tasks.
#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
        var agent = client
            .GetOpenAIResponseClient("gpt-4o-mini")
            .CreateAIAgent(
                name: "HelloAgent",
                instructions:
                    "You are a clear, friendly assistant who explains AI agents " +
                    "to developers without assuming prior AI knowledge."
            );
#pragma warning restore OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

        Console.WriteLine("Ask your AI agent a question (or press Enter for a default prompt):");
        Console.Write("> ");
        var question = Console.ReadLine();

        // Provide a fallback question for convenience.
        if (string.IsNullOrWhiteSpace(question))
        {
            question = "Give me a simple explanation of what an AI agent is.";
        }

        Console.WriteLine("\nProcessing your request...\n");

        // 4. Execute the agent request.
        var response = await agent.RunAsync(question);

        // 5. Display the result.
        Console.WriteLine("=== Agent Response ===");
        Console.WriteLine(response);

        Console.WriteLine("\nComplete. You've just created your first AI agent in C#.");
    }
}
