using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Unit_test1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            int x = 0;
            int y = 0;
        }

        [Test]
        public void Test1()
        {
            Assert.IsNull(0);
        }
    }
}