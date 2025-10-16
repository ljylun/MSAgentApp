using Microsoft.Agents.AI;
using OpenAI;
using System.ClientModel;

var apiKeyString = Environment.GetEnvironmentVariable("OPENAPI_KEY");
if (string.IsNullOrWhiteSpace(apiKeyString))
{
    throw new InvalidOperationException("OPENAPI_KEY 环境变量未设置或为空。请设置有效的 API Key");
}
var apiKeyCredential = new ApiKeyCredential(apiKeyString);
var clientOption = new OpenAIClientOptions();
clientOption.Endpoint = new Uri("https://api.siliconflow.cn/v1");
//https://learn.microsoft.com/en-us/agent-framework/user-guide/agents/agent-types/openai-chat-completion-agent?pivots=programming-language-csharp
OpenAIClient client = new OpenAIClient(apiKeyCredential, clientOption);
var chatCompletionClient = client.GetChatClient("deepseek-ai/DeepSeek-V3");
AIAgent agent = chatCompletionClient.CreateAIAgent(
    instructions: "You are good at software development.",
    name: "Mac");

Console.WriteLine(await agent.RunAsync("请告诉我什么编程语言开发的程序最高效?"));