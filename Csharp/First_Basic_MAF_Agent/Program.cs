using System;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;

try
{
    Environment.SetEnvironmentVariable("AZURE_OPENAI_ENDPOINT", "your foundry project end point");
    Environment.SetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME", "gpt-5-mini-1");

    var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT");
    var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME");

    Console.WriteLine($"Endpoint: {endpoint}");
    Console.WriteLine($"Deployment Name: {deploymentName}");

    AIAgent agent = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential())
        .AsAIAgent(
            model: deploymentName,
            instructions: "You are a friendly assistant. Keep your answers brief.",
            name: "HelloAgent");

    Console.WriteLine(agent.Name);
    //Console.WriteLine(await agent.RunAsync("What is the largest city in France?"));
    await foreach (var update in agent.RunStreamingAsync("Tell me a one-sentence fun fact."))
    {
        Console.Write(update);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Exception Type: {ex.GetType().FullName}");
    Console.WriteLine($"Inner Exception: {ex.InnerException?.ToString()}");
    Console.WriteLine($"Full Exception: {ex}");
}
