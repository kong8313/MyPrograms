using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Controllers
{

    public class ConsoleControllerTests
    {
        public ConsoleControllerTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task Auth_CorrectPassword_Ok()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            })).Result as ObjectResult;

            Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(result.Value);
        }

        [Fact]
        public async Task Auth_IncorrectPassword_Unauthorized()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd" } }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "InCorrectPwd"
            })).Result;

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Auth_NonExistentUser_Unauthorized()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd" } }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User2",
                Password = "Pwd"
            })).Result;

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Auth_NonExistentCompany_Unauthorized()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd" } }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "NonExistentCompanyAlias",
                Login = "User1",
                Password = "CorrectPwd"
            })).Result;

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task Auth_ExpiredPassword_BadRequestWithMessage()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd", PwdSetDate = DateTime.MinValue } },
                SystemSettings = new Dictionary<string, object>()
                {
                    {"InterviewerPassword.IsExpirationEnabled", true }
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd"
            })).Result as ObjectResult;

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(MessageCode.PasswordExpired, (result.Value as MessageData)?.Message);
        }

        [Fact]
        public async Task Auth_ExceededMaxConcurrentInterviewers_BadRequestWithMessage()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias", MaxConcurrentInterviewers = 1 },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd1"},
                    new Person {Tag = "P2", Name = "User2", Password = "CorrectPwd2"}
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd1"
            })).Result as ObjectResult;

            Assert.IsType<OkObjectResult>(result);

            var result2 = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User2",
                Password = "CorrectPwd2"
            })).Result as ObjectResult;

            Assert.IsType<BadRequestObjectResult>(result2);
            Assert.Equal(MessageCode.ExceededMaximumCatiInterviewersCount, (result2.Value as MessageData)?.Message);
        }

        [Fact]
        public async Task Auth_PersonLocked_Unauthorized()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd1", Locked = true}
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd1"
            })).Result;

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task ChangePassword_NewPasswordIsTooShort_BadRequestWithMessage()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd"}
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "InterviewerPassword.IsMinimumPasswordLengthEnforced", true },
                    { "InterviewerPassword.MinimumPasswordLength", 10 }
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.ChangePasswordAsync(new ChangePasswordData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd",
                NewPassword = "Shortpwd"
            })).Result as ObjectResult;

            Assert.IsType<BadRequestObjectResult>(result);
            var badRequestObject = (MessageData)result.Value;
            Assert.Equal(MessageCode.TooShortPassword, badRequestObject.Message);
        }

        [Fact]
        public async Task ChangePassword_NewPasswordIsNonCompliant_BadRequestWithMessage()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd"}
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "InterviewerPassword.IsComplexPasswordEnforced", true }
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.ChangePasswordAsync(new ChangePasswordData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd",
                NewPassword = "NewPwd"
            })).Result as ObjectResult;

            Assert.IsType<BadRequestObjectResult>(result);
            var badRequestObject = (MessageData)result.Value;
            Assert.Equal(MessageCode.NonCompliantPassword, badRequestObject.Message);
        }

        [Fact]
        public async Task ChangePassword_NewPasswordTheSame_BadRequestWithMessage()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd"}
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "InterviewerPassword.IsResetToSamePasswordEnabled", false }
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.ChangePasswordAsync(new ChangePasswordData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd",
                NewPassword = "CorrectPwd"
            })).Result as ObjectResult;

            Assert.IsType<BadRequestObjectResult>(result);
            var badRequestObject = (MessageData)result.Value;
            Assert.Equal(MessageCode.TheSamePassword, badRequestObject.Message);
        }

        [Fact]
        public async Task ChangePassword_PasswordCompliesAllRules_Ok()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd"}
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "InterviewerPassword.IsComplexPasswordEnforced", true },
                    { "InterviewerPassword.IsMinimumPasswordLengthEnforced", true },
                    { "InterviewerPassword.MinimumPasswordLength", 10 },
                    { "InterviewerPassword.IsResetToSamePasswordEnabled", false }
                }
            }.Create();

            var controller = context.InitializeServices(_outputHelper).GetService<ConsolesController>();

            var result = (await controller.ChangePasswordAsync(new ChangePasswordData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "CorrectPwd",
                NewPassword = "NewCorrectPassword!"
            })).Result;

            Assert.IsType<NoContentResult>(result);

            var result2 = (await controller.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "NewCorrectPassword!"
            })).Result as ObjectResult;

            Assert.IsType<OkObjectResult>(result2);
            Assert.NotNull(result2.Value);

        }

        [Fact]
        public async Task GetCompanyLogoUrl_UrlIsCorrect()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var consolesController = serviceProvider.GetAuthorizedService<ConsolesController>(personTag: "P1");

            await consolesController.LoginAsync(new AuthData()
            {
                CompanyAlias = "CompanyAlias",
                Login = "User1",
                Password = "Pwd"
            });

            var result = (await consolesController.GetCompanyLogoUrl()).Result as ObjectResult;
            Assert.IsType<OkObjectResult>(result);

            Assert.Equal("ConfirmitCompanyLogoUrl", (string)result.Value);
        }
    }
}
