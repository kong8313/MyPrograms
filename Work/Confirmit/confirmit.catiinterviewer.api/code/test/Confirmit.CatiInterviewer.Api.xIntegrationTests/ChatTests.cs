using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using xRetry;
using Xunit;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class ChatTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public ChatTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task OneWay_GetMessages_MarkAsSeen_Correct()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
                Messages = new[] { new Message() { Tag = "M1", Assigns = "P1" } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableMessageFormToolbarButton", true },
                    { "Console.EnableTwoWayMessaging", true },
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitNoCallsStateAsync();
                Assert.Equal(1, state.UnreadMessageCount);

                var messages = (await api.GetOneWayMessagesAsync()).Content.ToList();
                Assert.Single(messages);

                var expectedMessage = context.Messages["M1"].Data;
                var actualMessage = messages[0];

                Assert.Equal(expectedMessage.Body, actualMessage.Body);
                Assert.Equal(expectedMessage.SupervisorName, actualMessage.Source);
                Assert.False(expectedMessage.IsSeen);

                var unseenMessageCount = (await api.MarkOneWayMessagesAsSeenAsync()).Content;
                Assert.Equal(1, unseenMessageCount);

                state = await ConsolesExtensions.WaitAsync(api, x => x?.UnreadMessageCount == 0, "Wait for message count to update").GetParsedStateAsync<NoCallsOperationData>();
                Assert.Equal(0, state.UnreadMessageCount);

                unseenMessageCount = (await api.MarkOneWayMessagesAsSeenAsync()).Content;
                Assert.Equal(0, unseenMessageCount);
            }
        }

        [Fact]
        public async Task TwoWay_CreateChat_SendMessage_GetMessages_Correct()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableMessageFormToolbarButton", true },
                    { "Console.EnableTwoWayMessaging", true },
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();
                var databaseQuery = scope.GetService<DataBaseQueries>();

                var state = await api.WaitNoCallsStateAsync();
                Assert.Equal(0, state.UnreadMessageCount);

                var chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Empty(chats);

                var chatFirstMessage = "First message";
                var chatSecondMessage = "Second message";

                var chatId = (await api.CreateChatWithSupervisorsAsync(new ChatMessageData()
                {
                    Message = chatFirstMessage
                })).Content;

                chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Single(chats);
                Assert.Equal(chatFirstMessage, chats[0].Body);
                Assert.True(chats[0].IsSeen);
                Assert.True(chats[0].CreateTime - DateTime.Now < TimeSpan.FromSeconds(10));
                Assert.Equal(chats[0].CreateTime, chats[0].ChatCreationDate);
                Assert.False(chats[0].IsOneWay);
                Assert.Equal(Common.Enums.ChatCreatorType.CreatedByInterviewer, chats[0].CreatorType);

                // Resolve chat to test unresolve functionality
                await databaseQuery.ResolveChatAsync(context.Company.Id, chatId);
                var chatResolveStatus = await databaseQuery.GetChatResolveStatusAsync(context.Company.Id, chatId);
                Assert.True(chatResolveStatus);

                await api.AddMessageAsync(chatId, new MessageData() { Message = chatSecondMessage });

                chatResolveStatus = await databaseQuery.GetChatResolveStatusAsync(context.Company.Id, chatId);
                Assert.False(chatResolveStatus);

                var messages = (await api.GetChatMessagesAsync(chatId, null)).Content.ToList();

                Assert.Equal(2, messages.Count);
                Assert.Equal(chatFirstMessage, messages[0].Body);
                Assert.True(messages[0].IsSenderSelf);
                Assert.True(messages[0].IsSeen);
                Assert.Equal(chatSecondMessage, messages[1].Body);
                Assert.True(messages[1].IsSenderSelf);
                Assert.True(messages[1].IsSeen);
            }
        }

        [Fact]
        public async Task ChatsForTwoInterviewers_CantGetDataFromChatNotSubscribedTo()
        {
            var context = await new TestData()
            {
                Persons = new[] {
                    new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Manual },
                    new Person() { Tag = "P2", TaskChoice = TaskChoiceMode.Manual }
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableMessageFormToolbarButton", true },
                    { "Console.EnableTwoWayMessaging", true },
                }
            }.CreateAsync(Fixture);

            var firstPersonChatId = 0;
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitSelectingInterviewStateAsync();
                Assert.Equal(0, state.UnreadMessageCount);

                var chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Empty(chats);

                var chatFirstMessage = "First message of first person";

                firstPersonChatId = (await api.CreateChatWithSupervisorsAsync(new ChatMessageData()
                {
                    Message = chatFirstMessage
                })).Content;

                chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Single(chats);
                Assert.Equal(chatFirstMessage, chats[0].Body);
            }

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitSelectingInterviewStateAsync();
                Assert.Equal(0, state.UnreadMessageCount);

                var chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Empty(chats);

                var chatFirstMessage = "First message of second person";

                var secondPersonChatId = (await api.CreateChatWithSupervisorsAsync(new ChatMessageData()
                {
                    Message = chatFirstMessage
                })).Content;

                var messages = (await api.GetChatMessagesAsync(secondPersonChatId, null)).Content.ToList();

                Assert.Single(messages);

                chats = (await api.GetChatsAsync()).Content.ToList();
                Assert.Single(chats);
                Assert.Equal(chatFirstMessage, chats[0].Body);

                var validationException = await api.AddMessageAsync(firstPersonChatId, new MessageData() { Message = "message" });
                messages = (await api.GetChatMessagesAsync(firstPersonChatId, null)).Content.ToList();
                Assert.Empty(messages);
                Assert.Equal(HttpStatusCode.BadRequest, validationException.StatusCode);
            }
        }
    }
}
