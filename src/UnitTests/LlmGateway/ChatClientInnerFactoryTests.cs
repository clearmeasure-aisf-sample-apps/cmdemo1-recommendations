using ClearMeasure.Bootcamp.LlmGateway;
using Microsoft.Extensions.AI;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.LlmGateway;

[TestFixture]
public class ChatClientInnerFactoryTests
{
    [Test]
    public void Create_WhenConfigurationMissing_ThrowsInvalidOperationException()
    {
        var config = new ChatClientConfig
        {
            AiOpenAiApiKey = "",
            AiOpenAiUrl = "",
            AiOpenAiModel = ""
        };

        var ex = Should.Throw<InvalidOperationException>(() => ChatClientInnerFactory.Create(config));

        ex.Message.ShouldContain("AI_OpenAI_ApiKey");
    }

    [Test]
    public void Create_WhenStubEnabled_ReturnsStubChatClient()
    {
        var config = new ChatClientConfig
        {
            AiOpenAiApiKey = "",
            AiOpenAiUrl = "",
            AiOpenAiModel = "",
            UseStubChatClient = true
        };

        var client = ChatClientInnerFactory.Create(config);

        client.ShouldNotBeNull();
    }

    [Test]
    public void Create_WhenAzureConfigured_ReturnsChatClient()
    {
        var config = new ChatClientConfig
        {
            AiOpenAiApiKey = "test-key",
            AiOpenAiUrl = "https://test.openai.azure.com",
            AiOpenAiModel = "gpt-4"
        };

        var client = ChatClientInnerFactory.Create(config);

        client.ShouldNotBeNull();
    }
}
