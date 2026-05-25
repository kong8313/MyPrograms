using System;
using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xUnitTests
{
    public class ProductivityReportTemplateServiceTests
    {

        private static readonly List<ProductivityReportTemplateColumn> testColumnsList =
            new List<ProductivityReportTemplateColumn>()
            {
                new ProductivityReportTemplateColumn
                {
                    DisplayName = "User ID",
                    StandardColumnName = "PersonId"
                },
                new ProductivityReportTemplateColumnWithStatuses()
                {
                    DisplayName = "User name",
                    StandardColumnName = "PersonName",
                    ExtendedStatuses = new List<int>() {1, 2, 3},
                    IsIncludeStatuses = true,
                    Visible = true
                }

            };

        private static readonly string testColumnData =
            "<?xml version=\"1.0\" encoding=\"utf-16\"?>" +
            "<Columns xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">" +
            "  <ProductivityReportTemplateColumn>" +
            "    <DisplayName>User ID</DisplayName>" +
            "    <StandardColumnName>PersonId</StandardColumnName>" +
            "  </ProductivityReportTemplateColumn>" +
            "  <ProductivityReportTemplateColumn xsi:type=\"ProductivityReportTemplateColumnWithStatuses\">" +
            "    <DisplayName>User name</DisplayName>" +
            "    <StandardColumnName>PersonName</StandardColumnName>" +
            "    <Visible>true</Visible>" +
            "    <IsIncludeStatuses>true</IsIncludeStatuses>" +
            "    <ExtendedStatuses>" +
            "      <int>1</int>" +
            "      <int>2</int>" +
            "      <int>3</int>" +
            "    </ExtendedStatuses>" +
            "  </ProductivityReportTemplateColumn>" +
            "</Columns>";

        private static BvInterviewerProductivityReportTemplate testBvTemplate = new BvInterviewerProductivityReportTemplate()
        {
            Id = 1,
            Name = "Test bvTemplate",
            DateCreated = new DateTime(2019, 1, 1),
            CreatorName = "System",
            CreatorLogin = "system",
            AccessType = 0,
            LastModified = new DateTime(2019, 1, 1),
            IsPortrait = false,
            IsDefault = true,
            IncludeZeroValues = false,
            ShowDialerAttempts = false,
            IncludeBreakTimeInCalculations = false,
            ColumnData = testColumnData
        };

        private static InterviewerProductivityReportTemplate testTemplate = new InterviewerProductivityReportTemplate()
        {
            Id = 2,
            Name = "Test template",
            DateCreated = new DateTime(2019, 1, 1),
            CreatorName = "Administrator",
            CreatorLogin = "administrator",
            LastModified = new DateTime(2019, 1, 1),
            IsPortrait = false,
            IsDefault = true,
            IncludeZeroValues = false,
            AccessType = 1,
            ShowDialerAttempts = false,
            IncludeBreakTimeInCalculations = false,
            Columns = testColumnsList
        };

        [Fact]
        public void ConvertToProductivityReportTemplate()
        {
            var template = ProductivityReportTemplateService.ConvertToProductivityReportTemplate(testBvTemplate);
            AssertProductivityReportTemplate(template);
        }

        [Fact]
        public void ConvertToBvProductivityReportTemplate()
        {
            var bvTemplate = ProductivityReportTemplateService.ConvertToBvInterviewerProductivityReportTemplate(testTemplate);
            AssertBvInterviewerProductivityReportTemplate(bvTemplate);
        }

        private void AssertProductivityReportTemplate(InterviewerProductivityReportTemplate template)
        {
            Assert.Equal(testBvTemplate.Id, template.Id);
            Assert.Equal(testBvTemplate.Name, template.Name);
            Assert.Equal(testBvTemplate.DateCreated, template.DateCreated);
            Assert.Equal(testBvTemplate.CreatorName, template.CreatorName);
            Assert.Equal(testBvTemplate.CreatorLogin, template.CreatorLogin);
            Assert.Equal(testBvTemplate.AccessType, template.AccessType);
            Assert.Equal(testBvTemplate.LastModified, template.LastModified);
            Assert.Equal(testBvTemplate.IsPortrait, template.IsPortrait);
            Assert.Equal(testBvTemplate.IsDefault, template.IsDefault);
            Assert.Equal(testBvTemplate.IncludeZeroValues, template.IncludeZeroValues);
            Assert.Equal(testBvTemplate.ShowDialerAttempts, template.ShowDialerAttempts);
            Assert.Equal(testBvTemplate.IncludeBreakTimeInCalculations, template.IncludeBreakTimeInCalculations);

            Assert.Equal(testColumnsList[0].DisplayName, template.Columns[0].DisplayName);
            Assert.Equal(testColumnsList[0].StandardColumnName, template.Columns[0].StandardColumnName);

            var receivedColumnWithStatuses = (ProductivityReportTemplateColumnWithStatuses)template.Columns[1];
            var availableColumnWithStatuses = (ProductivityReportTemplateColumnWithStatuses)testColumnsList[1];

            Assert.Equal(availableColumnWithStatuses.DisplayName, receivedColumnWithStatuses.DisplayName);
            Assert.Equal(availableColumnWithStatuses.StandardColumnName, receivedColumnWithStatuses.StandardColumnName);
            Assert.Equal(availableColumnWithStatuses.IsIncludeStatuses, receivedColumnWithStatuses.IsIncludeStatuses);
            Assert.Equal(availableColumnWithStatuses.Visible, receivedColumnWithStatuses.Visible);

            Assert.Equal(availableColumnWithStatuses.ExtendedStatuses[0], receivedColumnWithStatuses.ExtendedStatuses[0]);
            Assert.Equal(availableColumnWithStatuses.ExtendedStatuses[1], receivedColumnWithStatuses.ExtendedStatuses[1]);
            Assert.Equal(availableColumnWithStatuses.ExtendedStatuses[2], receivedColumnWithStatuses.ExtendedStatuses[2]);
        }

        private void AssertBvInterviewerProductivityReportTemplate(BvInterviewerProductivityReportTemplate bvTemplate)
        {
            Assert.Equal(testTemplate.Id, bvTemplate.Id);
            Assert.Equal(testTemplate.Name, bvTemplate.Name);
            Assert.Equal(testTemplate.DateCreated, bvTemplate.DateCreated);
            Assert.Equal(testTemplate.CreatorName, bvTemplate.CreatorName);
            Assert.Equal(testTemplate.CreatorLogin, bvTemplate.CreatorLogin);
            Assert.Equal(testTemplate.LastModified, bvTemplate.LastModified);
            Assert.Equal(testTemplate.AccessType, bvTemplate.AccessType);
            Assert.Equal(testTemplate.IsPortrait, bvTemplate.IsPortrait);
            Assert.Equal(testTemplate.IsDefault, bvTemplate.IsDefault);
            Assert.Equal(testTemplate.IncludeZeroValues, bvTemplate.IncludeZeroValues);
            Assert.Equal(testTemplate.ShowDialerAttempts, bvTemplate.ShowDialerAttempts);
            Assert.Equal(testTemplate.IncludeBreakTimeInCalculations, bvTemplate.IncludeBreakTimeInCalculations);

            Assert.Equal(ConvertToOneLine(testColumnData), ConvertToOneLine(bvTemplate.ColumnData));
        }

        private string ConvertToOneLine(string columnData)
        {
            var res = columnData.Replace("\r", "").Replace("\n", "");

            while (res.Contains(" <"))
            {
                res = res.Replace(" <", "<");
            }

            return res;
        }
    }
}