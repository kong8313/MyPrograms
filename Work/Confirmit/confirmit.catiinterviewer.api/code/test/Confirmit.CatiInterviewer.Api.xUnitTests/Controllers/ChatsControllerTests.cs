using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Controllers
{
    public class ChatsControllerTests
    {

        private readonly ITestOutputHelper _outputHelper;
        public ChatsControllerTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task PersonNotLoggedIn_Unauthorized()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var chatsController = serviceProvider.GetAuthorizedService<ChatsController>(personTag: "P1");

            var chats = await chatsController.GetChats();
            Assert.NotNull(chats);
            Assert.IsType<UnauthorizedResult>(chats.Result);

            var oneWayMessages = await chatsController.GetOneWayMessages();
            Assert.NotNull(oneWayMessages);
            Assert.IsType<UnauthorizedResult>(oneWayMessages.Result);
            Assert.Null(oneWayMessages.Value);

            var response = await chatsController.MarkOneWayMessagesAsSeen();
            Assert.NotNull(response);
            Assert.IsType<UnauthorizedResult>(response.Result);
            Assert.Equal(0, response.Value);
        }

        [Fact]
        public async Task PersonLoggedIn_NoMessages_EmptyChats()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var chatsController = serviceProvider.GetAuthorizedService<ChatsController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            var chatsResult = (await chatsController.GetChats()).Result as ObjectResult;

            Assert.NotNull(chatsResult);
            Assert.Equal(200, chatsResult.StatusCode);
            Assert.Empty(chatsResult.Value as IEnumerable<ChatPreviewData>);
        }

        [Fact]
        public async Task GetChats_OneWayMessageChat()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                Messages = new[] { new Message() { Tag = "M1", SupervisorName = "Supervisor", Body = "Message", IsSeen = false, OneWayMessage = true } }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var chatsController = serviceProvider.GetAuthorizedService<ChatsController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            var chatsResult = (await chatsController.GetChats()).Result as ObjectResult;

            Assert.NotNull(chatsResult);
            Assert.Equal(200, chatsResult.StatusCode);
            var chatPreview = (chatsResult.Value as IEnumerable<ChatPreviewData>).FirstOrDefault();
            Assert.NotNull(chatPreview);

            var expectedMessage = context.Messages["M1"].Data;
            Assert.Equal(expectedMessage.Body, chatPreview.Body);
            Assert.Equal(expectedMessage.IsSeen, chatPreview.IsSeen);
            Assert.Equal(expectedMessage.OneWayMessage, chatPreview.IsOneWay);
        }

        [Fact]
        public async Task GetAllOneWayMessages()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                Messages = new[]
                {
                    new Message() { SupervisorName = "Supervisor", Body = "Message #1", IsSeen = false, OneWayMessage = true, Tag = "M1", Id = 1 },
                    new Message() { SupervisorName = "Supervisor", Body = "Message #2", IsSeen = false, OneWayMessage = true, Tag = "M2", Id = 2 }
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");
            var chatsController = serviceProvider.GetAuthorizedService<ChatsController>(personTag: "P1");

            //login
            var loginResult = (await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.Equal(200, loginResult?.StatusCode);
            Assert.NotNull(loginResult?.Value);

            var messagesResult = (await chatsController.GetOneWayMessages()).Result as ObjectResult;

            Assert.NotNull(messagesResult);
            Assert.Equal(200, messagesResult.StatusCode);
            var messages = (messagesResult.Value as IEnumerable<ChatMessage>).ToList();
            Assert.Equal(2, messages.Count);

            var expectedMessage1 = context.Messages["M1"].Data;
            Assert.Equal(expectedMessage1.SupervisorName, messages[0].Source);
            Assert.Equal(expectedMessage1.Body, messages[0].Body);
            Assert.Equal(expectedMessage1.IsSeen, messages[0].IsSeen);

            var expectedMessage2 = context.Messages["M2"].Data;
            Assert.Equal(expectedMessage2.SupervisorName, messages[1].Source);
            Assert.Equal(expectedMessage2.Body, messages[1].Body);
            Assert.Equal(expectedMessage2.IsSeen, messages[1].IsSeen);
        }
    }
}
