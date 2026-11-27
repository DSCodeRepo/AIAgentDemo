// See https://aka.ms/new-console-template for more information
using Microsoft.SemanticKernel;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel.Connectors.OpenAI;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string apiKey = configuration["OpenAI:ApiKey"]!;
string model = configuration["OpenAI:Model"]!;

var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    modelId: model,
    apiKey: apiKey);

builder.Plugins.AddFromType<WeatherPlugin>();

var kernel = builder.Build();

var agent = new ProjectManagerAgent(kernel);

var answer =
    await agent.AskAsync(
        "How to manage scope creep?");

Console.WriteLine(answer);

//Enable Automatic Function Calling
var settings = new OpenAIPromptExecutionSettings
{
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};

var response = await kernel.InvokePromptAsync(
    "What's the status of Project Alpha?",
    new(settings));

Console.WriteLine(response);

//Add Memory
var memory = new Dictionary<string,string>();

memory["project"] =
    "Project Alpha deadline is 15 Dec";

var context =
    memory["project"];

var result =
await kernel.InvokePromptAsync(
$"""
Project Context:
{context}

User Question:
When is delivery due?
""");

Console.WriteLine(result);

//Build Chat Agent
while(true)
{
    Console.Write("You: ");

    var chatmessage =
        Console.ReadLine();

    if(chatmessage == "exit")
        break;

    var chatresult =
        await agent.AskAsync(chatmessage ?? "");

    Console.WriteLine(chatresult);
}