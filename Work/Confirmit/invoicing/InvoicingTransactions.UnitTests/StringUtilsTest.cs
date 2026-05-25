using Microsoft.VisualStudio.TestTools.UnitTesting;
using InvoicingTransactions.Code;

namespace InvoicingTransactions.UnitTests
{
    [TestClass]
    public class StringUtilsTest
    {
        [TestMethod]
        public void RemoveExtraSymbolsBeforeMonth_ReturnCorrectMonths()
        {
            string monthWithOtherSymbols = "01_January";
            string resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("January", resultMonth);

            monthWithOtherSymbols = "02-February";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("February", resultMonth);

            monthWithOtherSymbols = "3 March";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("March", resultMonth);

            monthWithOtherSymbols = "04 April ";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("April", resultMonth);

            monthWithOtherSymbols = "May";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("May", resultMonth);

            monthWithOtherSymbols = "05_June";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("June", resultMonth);

            monthWithOtherSymbols = "06_July";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("July", resultMonth);

            monthWithOtherSymbols = " August ";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("August", resultMonth);

            monthWithOtherSymbols = "09  September.";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("September", resultMonth);

            monthWithOtherSymbols = "10_October";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("October", resultMonth);

            monthWithOtherSymbols = "11-November";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("November", resultMonth);

            monthWithOtherSymbols = "December";
            resultMonth = myStringUtils.RemoveExtraSymbolsFromMonth(monthWithOtherSymbols);
            Assert.AreEqual("December", resultMonth);
        }
    }
}
