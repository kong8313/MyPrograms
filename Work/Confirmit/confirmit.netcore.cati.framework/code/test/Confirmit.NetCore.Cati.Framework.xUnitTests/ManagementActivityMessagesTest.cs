using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Xunit;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests
{
    public class ManagementActivityMessagesTest
    {
       
        private class TestEvent : BaseManagementActivityEvent<NoManagementParameters>
        {
            public TestEvent() : base(ManagementEventCategory.System)
            {
            }
        }
        
        [Fact]
        public void SurveyEventWithProjectId_CorrectMessage()
        {
            var evt = new TestEvent {ProjectId = "p123456789", SurveySid = 123456};
            Assert.Equal("Management activity: TestEvent ProjectId=p123456789", evt.ToString());
        }
        
        [Fact]
        public void SurveyEventWithoutProjectId_CorrectMessage()
        {
            var evt = new TestEvent();
            Assert.Equal("Management activity: TestEvent", evt.ToString());
        }
        
        [Fact]
        public void EventWithIdAndName_CorrectMessage()
        {
            var evt = new TestEvent {ObjectName = "name1", ObjectId = 1};
            Assert.Equal("Management activity: TestEvent ID=1 Name=name1", evt.ToString());
        }
        
        [Fact]
        public void EventWithId_CorrectMessage()
        {
            var evt = new TestEvent {ObjectId = 1};
            Assert.Equal("Management activity: TestEvent ID=1", evt.ToString());
        }
        
        [Fact]
        public void EventWithName_CorrectMessage()
        {
            var evt = new TestEvent {ObjectName = "name1"};
            Assert.Equal("Management activity: TestEvent Name=name1", evt.ToString());
        }
       
    }
}