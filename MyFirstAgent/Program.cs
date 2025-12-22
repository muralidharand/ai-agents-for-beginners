using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

// 1. Create the OpenAI ChatClient from the official OpenAI SDK
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY environment variable is not set.");
ChatClient chatClient = new OpenAIClient(apiKey).GetChatClient("gpt-4o-mini");

// 2. Wrap the ChatClient with the Microsoft.Extensions.AI adapter
IChatClient openAiClient = chatClient.AsIChatClient();

// 3. Wrap the client into a simple Agent
AIAgent helloWorldAgent = new ChatClientAgent(
    chatClient: openAiClient,
    instructions: "You are a helpful assistant that says hello.",
    name: "HelloAgent"
);

// 4. Run the agent with a simple prompt
Console.WriteLine("Asking the agent to say hello...");
var response = await helloWorldAgent.RunAsync("Say 'Hello World' in a creative way.");
Console.WriteLine($"Agent says: {response}");
