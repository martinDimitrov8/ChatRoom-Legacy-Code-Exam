using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Tests.Common;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class UnitTestsBase
    {
        protected TestDb testDb;
        protected ApplicationDbContext dbContext;

        [SetUp]
        public void SetUpBase()
        {
            this.testDb = new TestDb();
            this.dbContext = this.testDb.CreateDbContext();
        }

        [TearDown]
        public async Task TearDownBaseAsync()
        {
            if (this.dbContext != null)
            {
                await this.dbContext.DisposeAsync();
            }
        }
    }
}