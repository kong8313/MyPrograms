using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Xunit;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Controllers
{
    public class ManualTransferTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public ManualTransferTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task GetExternalTransferTargets_NotInInterviewingState_BadRequest()
        {
            var context = new TestData()

            {
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", Assigns = "P1", Interviews = new [] { new Interview() { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P1");
            await console.LoginAsync().WaitSelectingSurveyAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P1");

            var response = (await transferController.GetExternalTransferTargets()).Result as ObjectResult;
            Assert.Equal((int)HttpStatusCode.BadRequest, response?.StatusCode);
        }

        [Fact]
        public async Task GetExternalTransferTargets_NoTargetsProvided()
        {
            var context = new TestData()
            {
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", Assigns = "P1", Interviews = new [] { new Interview() { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P1");
            await console.LoginAsync().WaitInterviewAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P1");

            var response = (await transferController.GetExternalTransferTargets()).Result as ObjectResult;
            var externalTargets = (response.Value as IEnumerable<ExternalTransferTarget>).ToList();
            Assert.Empty(externalTargets);
        }

        [Fact]
        public async Task GetExternalTransferTargets_AssignedTarget_Correct()
        {
            var context = new TestData()
            {
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", Assigns = "P1", Interviews = new [] { new Interview() { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
                ExternalNumbers = new[]
                {
                    new ExternalNumber() { Tag = "EN1", Phone = "111111", Description = "Desc for 111111", Assigns = "S1" },
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P1");
            await console.LoginAsync().WaitInterviewAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P1");

            var response = (await transferController.GetExternalTransferTargets()).Result as ObjectResult;
            var externalTargets = (response.Value as IEnumerable<ExternalTransferTarget>).ToList();
            Assert.Single(externalTargets);
            Assert.Equal(context.ExternalNumbers["EN1"].Data.Phone, externalTargets[0].TelephoneNumber);
            Assert.Equal(context.ExternalNumbers["EN1"].Data.Description, externalTargets[0].Description);
        }

        [Fact]
        public async Task GetExternalTransferTargets_TwoOfThreeNumbersAssignedToSurvey_ResultIsCorrect()
        {
            var context = new TestData()
            {
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", Assigns = "P1", Interviews = new [] { new Interview() { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic } },
                ExternalNumbers = new[]
                {
                    new ExternalNumber(){ Tag = "EN1", Phone="111111", Description = "Desc for 111111", Hidden = true, Assigns =  "S1" },
                    new ExternalNumber(){ Tag = "EN2", Phone="222222", Description = "Desc for 222222", Assigns =  "S1" },
                    new ExternalNumber(){ Tag = "EN3", Phone="333333", Description = "Desc for 333333" }
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P1");
            await console.LoginAsync().WaitInterviewAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P1");

            var response = (await transferController.GetExternalTransferTargets()).Result as ObjectResult;
            var externalTargets = (response.Value as IEnumerable<ExternalTransferTarget>).ToList();
            Assert.Equal(2, externalTargets.Count);
            var firstNumber = externalTargets.FirstOrDefault(x => x.TelephoneNumber == context.ExternalNumbers["EN1"].Data.Phone);
            Assert.NotNull(firstNumber);
            Assert.Equal(context.ExternalNumbers["EN1"].Data.Hidden, firstNumber.Hidden);
            var secondNumber = externalTargets.FirstOrDefault(x => x.TelephoneNumber == context.ExternalNumbers["EN2"].Data.Phone);
            Assert.NotNull(secondNumber);
            Assert.Equal(context.ExternalNumbers["EN2"].Data.Hidden, secondNumber.Hidden);
        }

        [Fact]
        public async Task GetInternalTargets_NotInInterviewingState_BadRequest()
        {
            var context = new TestData()

            {
                Surveys = new[] {
                    new Survey { Tag = "S1", Assigns = "P.Initiator,PG.None,PG.Same,PG.Cross",
                        Interviews = new [] { new Interview() { Tag = "S1.I1" }}},
                },
                Persons = new[]
                {
                    new Person() { Tag = "P.Initiator", TaskChoice = TaskChoiceMode.SurveyAssignment },
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P.Initiator");
            await console.LoginAsync().WaitSelectingSurveyAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P.Initiator");

            var response = (await transferController.GetInternalTransferTargets()).Result as ObjectResult;
            Assert.Equal((int)HttpStatusCode.BadRequest, response?.StatusCode);
        }

        [Fact]
        public async Task GetInternalTransferTargets_DialerNotConfigured_BadRequest()
        {
            var context = new TestData()

            {
                Surveys = new[] {
                    new Survey { Tag = "S1", Assigns = "P.Initiator,PG.None,PG.Same,PG.Cross",
                        Interviews = new [] { new Interview() { Tag = "S1.I1" }}},
                },
                Persons = new[]
                {
                    new Person() { Tag = "P.Initiator", TaskChoice = TaskChoiceMode.Automatic },
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);

            var console = serviceProvider.GetConsole("P.Initiator");
            await console.LoginAsync().WaitInterviewAsync();
            var transferController = serviceProvider.GetAuthorizedService<TransferController>(personTag: "P.Initiator");

            var response = (await transferController.GetInternalTransferTargets()).Result as ObjectResult;
            Assert.Equal((int)HttpStatusCode.BadRequest, response?.StatusCode);
        }
    }
}
