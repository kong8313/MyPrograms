using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class ChatsTests : IntegrationTestBase<ChatsFixture>, IClassFixture<ChatsFixture>
    {
        public ChatsTests(ChatsFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task SearchInterviewer_CreateChat_SendMessage()
        {
            var chatMessageInitial = "Initial test message";
            var chatTitle = "Superviosor's chat";
            var newMessageText = "Second test message";
            using (Fixture.CreateScope(Fixture.User))
            {
                // Generating interviewer to have a chat with
                var testInterviewer = Fixture.GenerateNewTestPerson();
                var newInterviewerId = await Fixture.CreateNewInterviewer(Fixture.InterviewersService, testInterviewer);

                var interviewersList = (await Fixture.ChatsService.GetInterviewersForNewChat(testInterviewer.CallCenterId, testInterviewer.Name)).ToList();
                Assert.Single(interviewersList);
                Assert.Equal(newInterviewerId, interviewersList[0].Id);

                var oldChatCount = (await Fixture.ChatsService.GetChats(testInterviewer.CallCenterId)).ToList().Count;

                var newChatId = await Fixture.ChatsService.CreateChatWithInterviewer(new NewChatInfo()
                {
                    InterviewerId = interviewersList[0].Id,
                    InitialMessage = chatMessageInitial,
                    TitleForSupervisor = chatTitle,
                    CallCenterId = testInterviewer.CallCenterId,
                });

                var chats = (await Fixture.ChatsService.GetChats(testInterviewer.CallCenterId)).ToList();
                var newChat = chats[0];
                Assert.NotEmpty(chats);
                Assert.Equal(oldChatCount + 1, chats.Count);
                Assert.Equal(chatMessageInitial, newChat.Body);
                Assert.Equal(newChatId, newChat.ChatId);
                Assert.Equal(true, newChat.IsSeen);
                Assert.Equal(chatTitle, newChat.Source);

                await Fixture.ChatsService.AddMessage(newChatId, new MessageInfo() { Message = newMessageText });

                var messages = (await Fixture.ChatsService.GetChatMessages(newChatId)).ToList();
                Assert.Equal(2, messages.Count);
                Assert.Equal(newMessageText, messages[1].Body);
                Assert.Equal("test test", messages[1].Source);
                Assert.Equal(true, messages[1].IsSeen);
            }
        }

        [Fact]
        public async Task CreateChat_AddMessage_GetUnreadMessage_ResolveChat_NoUnreadMessage()
        {
            var chatMessageInitial = "Initial test message";
            var chatTitle = "Superviosor's chat";
            var newMessageText = "Second test message";

            // Creating interviewer to have a chat with
            var testInterviewer = Fixture.GenerateNewTestPerson();

            int newChatId;
            using (var supervisorScope1 = Fixture.CreateScope(Fixture.User))
            {
                var chatService1 = supervisorScope1.GetService<IChats>();
                // Create interviewer
                var newInterviewerId = await Fixture.CreateNewInterviewer(Fixture.InterviewersService, testInterviewer);

                var interviewersList = (await Fixture.ChatsService.GetInterviewersForNewChat(testInterviewer.CallCenterId, testInterviewer.Name)).ToList();
                Assert.Single(interviewersList);
                Assert.Equal(newInterviewerId, interviewersList[0].Id);
                // Create chat
                var oldChatCount = (await Fixture.ChatsService.GetChats(testInterviewer.CallCenterId)).ToList().Count;
                newChatId = await chatService1.CreateChatWithInterviewer(new NewChatInfo()
                {
                    InterviewerId = interviewersList[0].Id,
                    InitialMessage = chatMessageInitial,
                    TitleForSupervisor = chatTitle,
                    CallCenterId = testInterviewer.CallCenterId,
                });

                var chats = (await chatService1.GetChats(testInterviewer.CallCenterId)).ToList();
                var newChat = chats[0];
                Assert.NotEmpty(chats);
                Assert.Equal(oldChatCount + 1, chats.Count);
                Assert.Equal(chatMessageInitial, newChat.Body);
                Assert.Equal(newChatId, newChat.ChatId);
                Assert.True(newChat.IsSeen);
                Assert.Equal(chatTitle, newChat.Source);
            }


            IUserContext context1 = await Fixture.CreateUserContextAsync();
            using (var supervisorScope2 = Fixture.CreateScope(context1))
            {
                var chatService2 = supervisorScope2.GetService<IChats>();
                // Add message to created chat
                await chatService2.AddMessage(newChatId, new MessageInfo() { Message = newMessageText });
            }

            using (var supervisorScope1 = Fixture.CreateScope(Fixture.User))
            {
                var chatService1 = supervisorScope1.GetService<IChats>();

                var chats = (await chatService1.GetChats(testInterviewer.CallCenterId)).ToList();
                var latestChat = chats[0];

                Assert.NotEmpty(chats);
                Assert.Equal(newMessageText, latestChat.Body);
                Assert.Equal(newChatId, latestChat.ChatId);
                // Check new message in chat
                Assert.False(latestChat.IsSeen);
                Assert.Equal(chatTitle, latestChat.Source);

                var unreadMessageCountOld = (await chatService1.GetUnreadMessageCount(testInterviewer.CallCenterId));
                // Check unread message count
                Assert.True(unreadMessageCountOld > 0);

                //Resolve all chats
                await chatService1.UpdateChat(new UpdateChatInfo()
                { CallCenterId = testInterviewer.CallCenterId, IsResolved = true });

                //Check resolve is successful
                var newUnreadMessageCount = (await chatService1.GetUnreadMessageCount(testInterviewer.CallCenterId));
                Assert.Equal(0, newUnreadMessageCount);

                chats = (await chatService1.GetChats(testInterviewer.CallCenterId)).ToList();
                latestChat = chats[0];

                Assert.True(latestChat.IsSeen);
            }
        }
    }
}
