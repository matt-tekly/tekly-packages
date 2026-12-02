using System.Text;
using NUnit.Framework;
using UnityEngine;

namespace Tekly.Logging.Tests
{
    public class TkLogMessageTests
    {
        private const string USER_FIELD = "g_user";

        [TearDown]
        public void TearDown()
        {
            // Only undo the common field this test sets. A HardReset here would leave every logger created
            // afterwards with null settings until the next domain reload.
            TkLogger.ClearCommonField(USER_FIELD);
        }

        [Test]
        public void TestPrint()
        {
            TkLogger.SetCommonField(USER_FIELD, "Mr User");
            var logParams = TkLogParam.Create(("a", 1), ("b", 2), ("c", "3"));
            var logMessage = new TkLogMessage(TkLogLevel.Info, "Test", "Test", "Test {a} {b} {c} {g_user}", StackTraceUtility.ExtractStackTrace(), logParams);

            var sb = new StringBuilder();
            logMessage.Print(sb);
            Assert.That(sb.ToString(), Is.EqualTo("Test 1 2 3 Mr User"));
        }
    }
}

