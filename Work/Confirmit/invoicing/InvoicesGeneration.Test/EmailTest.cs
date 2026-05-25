using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using InvoicesGeneration.Test.Tools;
using InvoicingTransactions;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InvoicesGeneration.Test
{
    [TestClass]
    public class EmailTest
    {
        private static TestContext _testContext;

        [ClassInitialize]
        public static void SetupTests(TestContext testContext)
        {
            _testContext = testContext;

            Settings.Default.CompaniesFilePath = Path.Combine(_testContext.DeploymentDirectory, "Companies.xls");
            Settings.Default.TransactionsFileName = "Transactions.xlsx";
        }

        [TestInitialize]
        public void Initialize()
        {
            CloseRunningExcelProcesses();
        }

        [TestMethod]
        [DeploymentItem("Companies.xls")]
        public void GetCompaniesFromExcel2003File_ResultOk()
        {
            var provider = new CompaniesProviderFromExcelWithEmails();
            var companies = provider.GetCompanies();

            Assert.AreEqual(7, companies.Count);
            Assert.AreEqual("AAA", companies[0].ConfirmitName);
            Assert.AreEqual("123456@firm.no", companies[0].Emails);
            Assert.AreEqual("AUS", companies[1].Site, "AUS");
        }

        [TestMethod]
        [DeploymentItem("Transactions.xlsx", "GetCompaniesToSendInvoicesTo_ResultOk")]
        public void GetCompaniesToSendInvoicesTo_ResultOk()
        {
            Settings.Default.PivotTablesFolder = Path.Combine(_testContext.DeploymentDirectory, "GetCompaniesToSendInvoicesTo_ResultOk");

            var provider = new CompaniesToSendInvoicesToProvider();
            var companies = provider.GetCompanies();

            Assert.AreEqual(6, companies.Count);
            Assert.AreEqual(companies[0].ConfirmitName, "AAA");
            Assert.AreEqual(companies[1].ConfirmitName, "AAA1");
            Assert.AreEqual(companies[2].ConfirmitName, "BBB");
            Assert.AreEqual(companies[3].ConfirmitName, "BBB1");
            Assert.AreEqual(companies[4].ConfirmitName, "CCC");
            Assert.AreEqual(companies[5].ConfirmitName, "CCC1");

        }

        [TestMethod]
        [DeploymentItem("Transactions.xlsx", "SendEmailsToCompanies_EmailsSentCorrectly")]
        [DeploymentItem("Companies.xls")]
        [DeploymentItem("Transactions_AAA_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\AAA")]
        [DeploymentItem("Transactions_AAA1_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\AAA1")]
        [DeploymentItem("Transactions_BBB_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\BBB")]
        [DeploymentItem("Transactions_BBB1_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\BBB1")]
        [DeploymentItem("Transactions_CCC_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\CCC")]
        [DeploymentItem("Transactions_CCC1_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectly\\2017\\CCC1")]
        public async Task SendEmailsToCompanies_EmailsSentCorrectly()
        {
            const string from = "leonids@confirmit.com";
            Settings.Default.PivotTablesFolder = Path.Combine(_testContext.DeploymentDirectory, "SendEmailsToCompanies_EmailsSentCorrectly");
            Settings.Default.InvoicesFolder = Path.Combine(_testContext.DeploymentDirectory, "SendEmailsToCompanies_EmailsSentCorrectly");

            var rtb = new RichTextBox();
            Logger.Initialize(rtb);
            
            var testEmailLogProvider = new TestEmailLogProvider();
            var testEmailClient = new TestEmailClient(testEmailLogProvider);
            var processor = new EmailProcessor(
                new CompaniesProviderFromExcelWithEmails(),
                new CompaniesToSendInvoicesToProvider(),
               testEmailClient,
                "March",
               "2017",
               new EmailStatusUpdater(testEmailLogProvider));

            //from : use name plus @confirmit.com, to - get from settings
            var result = await processor.ProcessEmails(from, new ProgressBar());
            
            Assert.IsTrue(result);
            Assert.AreEqual(6, testEmailClient.MessagesToSend.Count, "Number of sent messages is incorrect");
            Assert.AreEqual("Forsta Plus SaaS Usage Report for AAA", testEmailClient.MessagesToSend[0].Subject, "Subject is wrong");
            Assert.AreEqual(@"
Dear All,

Please find attached your usage report for March.

Best Regards
Forsta Technical Support
Forsta | Voice of the Customer, Employee Engagement, and Market Research
", testEmailClient.MessagesToSend[0].Body, "Body is wrong");

            Assert.IsTrue(testEmailClient.MessagesToSend[0].AttachCount == 1);
            Assert.AreEqual("Transactions_AAA_2017.xls", testEmailClient.MessagesToSend[0].AttachName);

            Assert.AreEqual(from, testEmailClient.MessagesToSend[0].From);
            Assert.AreEqual("123456@firm.no", testEmailClient.MessagesToSend[0].To);
        }

        [TestMethod]
        public void EmailValidation_Test()
        {
            Assert.IsTrue(EmailValidator.ValidateEmails("grigoryk@forsta.com, kong8313@mail.ru;grigory.konovalov@forsta.com", out var wrongEmail));
            Assert.AreEqual(string.Empty, wrongEmail);
            
            Assert.IsTrue(EmailValidator.ValidateEmails("email1@qwer.ru\r\nemail2@qwer.ru,;\n\nemail3@qwer.ru", out wrongEmail));
            Assert.AreEqual(string.Empty, wrongEmail);

            Assert.IsTrue(EmailValidator.ValidateEmails("normal@qwer.ru email@qwer.ru", out wrongEmail));
            Assert.AreEqual(string.Empty, wrongEmail);

            Assert.IsFalse(EmailValidator.ValidateEmails("wrong @mail.ru", out wrongEmail));
            Assert.AreEqual("wrong", wrongEmail);

            Assert.IsFalse(EmailValidator.ValidateEmails("wrongEmail.ru", out wrongEmail));
            Assert.AreEqual("wrongEmail.ru", wrongEmail);

            var correctEmails = EmailValidator.ConvertToCorrectEmailsString("e1@q.ru\r\ne2@q.ru\ne3@q.ru;e4@q.ru e5@q.ru\n\n   ;;,, e6@q.ru");
            Assert.AreEqual("e1@q.ru,e2@q.ru,e3@q.ru,e4@q.ru,e5@q.ru,e6@q.ru", correctEmails);
        }

        [TestMethod]
        [DeploymentItem("Transactions.xlsx", "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly")]
        [DeploymentItem("Companies.xls")]
        [DeploymentItem("Transactions_AAA_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly\\2017\\AAA")]
        [DeploymentItem("Transactions_AAA1_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly\\2017\\AAA1")]
        [DeploymentItem("Transactions_BBB_2017.xls", "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly\\2017\\BBB")]
        public async Task SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly()
        {
            const string from = "leonids@confirmit.com";

            Settings.Default.PivotTablesFolder = Path.Combine(_testContext.DeploymentDirectory, "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly");
            Settings.Default.InvoicesFolder = Path.Combine(_testContext.DeploymentDirectory, "SendEmailsToCompanies_EmailsSentCorrectlyAndStatusUpdatedCorrectly");

            var rtb = new RichTextBox();
            Logger.Initialize(rtb);
            
            var testEmailLogProvider = new TestEmailLogProvider();
            var testEmailClient = new TestEmailClient(testEmailLogProvider);
            var statusUpdater = new EmailStatusUpdater(new TestEmailLogProvider());
            var processor = new EmailProcessor(
                new CompaniesProviderFromExcelWithEmails(),
                new CompaniesToSendInvoicesToProvider(),
                testEmailClient,
                "March",
                "2017",
                new EmailStatusUpdater(testEmailLogProvider));

            //from : use name plus @confirmit.com, to - get from settings
            var result =await  processor.ProcessEmails(from, new ProgressBar());

            Assert.IsFalse(result);
            statusUpdater.Close();

            CloseRunningExcelProcesses();

            Assert.AreEqual(3, testEmailClient.MessagesToSend.Count, "Number of sent messages is incorrect");
            new TestHelper().CheckUpdatesInExcelFile();
        }

        private void CloseRunningExcelProcesses()
        {
            var excelProcesses = Process.GetProcessesByName("excel");

            if (excelProcesses.Any())
            {
                foreach (var excelProcess in excelProcesses)
                {
                    try
                    {
                        excelProcess.Kill();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.ToString());
                    }
                }
            }
        }

        [TestMethod]
        [DeploymentItem("Companies.xls", "")]
        [DeploymentItem("Transactions_AAA_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\AAA")]
        [DeploymentItem("Transactions_AAA1_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\AAA1")]
        [DeploymentItem("Transactions_BBB_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\BBB")]
        [DeploymentItem("Transactions_BBB1_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\BBB1")]
        [DeploymentItem("Transactions_CCC_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\CCC")]
        [DeploymentItem("Transactions_CCC1_2017.xls", "NoTransactionFiles_NoEmailsSent\\2017\\CCC1")]
        public async Task NoTransactionFiles_NoEmailsSent()
        {
            const string from = "leonids@confirmit.com";

            Settings.Default.PivotTablesFolder = Path.Combine(_testContext.DeploymentDirectory, "NoTransactionFiles_NoEmailsSent");
            Settings.Default.InvoicesFolder = Path.Combine(_testContext.DeploymentDirectory, "NoTransactionFiles_NoEmailsSent");

            var rtb = new RichTextBox();
            Logger.Initialize(rtb);

            var transactionPath = Path.Combine(_testContext.DeploymentDirectory, Settings.Default.TransactionsFileName);
            if (File.Exists(transactionPath))
            {
                File.Delete(transactionPath);
            }
            
            var testEmailLogProvider = new TestEmailLogProvider();
            var testEmailClient = new TestEmailClient(testEmailLogProvider);
            var processor = new EmailProcessor(
                new CompaniesProviderFromExcelWithEmails(),
                new CompaniesToSendInvoicesToProvider(),
               testEmailClient,
               "March",
               "2017",
               new EmailStatusUpdater(testEmailLogProvider));

            //from : use name plus @confirmit.com, to - get from settings
            try
            {
                await processor.ProcessEmails(from, new ProgressBar());
            }
            catch (Exception ex)
            {
                Assert.AreEqual(0, testEmailClient.MessagesToSend.Count, "No emails should be sent");
                Assert.IsTrue(rtb.Text.Contains("Opening companies file..."));
                Assert.IsTrue(rtb.Text.Contains("Validating companies file..."));
                Assert.IsFalse(ex.Message.Contains("Please check structure and data of the file"));
                return;
            }

            Assert.Fail("No InvoicingAppException was sent from ProcessEmails method");
        }

        [TestMethod]
        [DeploymentItem("Transactions.xlsx", "NoInvoicesFiles_NoEmailsSent")]
        [DeploymentItem("Companies.xls")]
        public async Task NoInvoicesFiles_NoEmailsSent()
        {
            const string from = "leonids@confirmit.com";

            Settings.Default.PivotTablesFolder = Path.Combine(_testContext.DeploymentDirectory, "NoInvoicesFiles_NoEmailsSent");
            Settings.Default.InvoicesFolder = @"c:\WrongFolder123\";

            var rtb = new RichTextBox();
            Logger.Initialize(rtb);

            var testEmailLogProvider = new TestEmailLogProvider();
            var testEmailClient = new TestEmailClient(testEmailLogProvider);
            var processor = new EmailProcessor(
                new CompaniesProviderFromExcelWithEmails(),
                new CompaniesToSendInvoicesToProvider(),
                testEmailClient,
                "",
                "2017",
                new EmailStatusUpdater(testEmailLogProvider));

            //from : use name plus @confirmit.com, to - get from settings
            var result = await processor.ProcessEmails(from, new ProgressBar());

            Assert.IsFalse(result);
            Assert.AreEqual(0, testEmailClient.MessagesToSend.Count, "No emails should be sent");

            Assert.IsTrue(rtb.Text.Contains("Can't send mail to AAA\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Can't send mail to AAA1\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Can't send mail to BBB\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Can't send mail to BBB1\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Can't send mail to CCC\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Can't send mail to CCC1\n"), rtb.Text);
            Assert.IsTrue(rtb.Text.Contains("Errors count: 6"), rtb.Text);
        }
    }
}
