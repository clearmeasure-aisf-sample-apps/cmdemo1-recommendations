using Microsoft.Extensions.AI;

namespace ClearMeasure.Bootcamp.LlmGateway;

/// <summary>
/// Builds the inner chat client (stub or Azure OpenAI) from resolved configuration.
/// </summary>
public static class ChatClientInnerFactory
{
    /// <summary>
    /// Returns a stub or Azure OpenAI chat client when configuration is available; otherwise throws.
    /// </summary>
    public static IChatClient Create(ChatClientConfig config)
    {
        var availability = ChatClientConfigValidator.Validate(config);
        if (!availability.IsAvailable)
        {
            throw new InvalidOperationException(availability.Message);
        }

        return config.UseStubChatClient
            ? ChatClientFactory.BuildStubChatClient()
            : ChatClientFactory.BuildAzureOpenAiChatClient(config);
    }
}
