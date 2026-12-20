using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RequestAccountingSystem.Core;
using RequestAccountingSystem.Search;

namespace RequestAccountingSystem.Tests
{
    [TestClass]
    public class DebugTests
    {
        private List<Request> rows;
        private SearchService service;
        [TestInitialize]
        public void SetUp()
        {
            rows = new List<Request> {
                new Request { Id=1, Title="Alpha", Description="desk", Status=RequestStatus.New },
                new Request { Id=2, Title="Beta", Description="network", Status=RequestStatus.Completed },
                new Request { Id=3, Title="Omega", Description="desk", Status=RequestStatus.New }
            };
            service = new SearchService(rows);
        }

        [TestMethod] public void D01_TitleOnly() { Assert.AreEqual(1, service.SearchRequests("Alpha").Count); }
        [TestMethod] public void D02_Last() {
            rows[2].Description = "Omega";
            Assert.AreEqual(1, service.SearchRequests("Omega").Count);
        }
        [TestMethod] public void D03_Blank() { Assert.AreEqual(3, service.SearchRequests("   ").Count); }
        [TestMethod] public void D04_NullDescription() {
            rows[0].Description = null;
            Assert.AreEqual(1, service.SearchRequests("Alpha").Count);
        }
        [TestMethod] public void D05_Status() { Assert.AreEqual(2, service.FilterByStatus(RequestStatus.New).Count); }
        [TestMethod] public void NoRows() { rows.Clear(); Assert.AreEqual(0, service.SearchRequests("x").Count); }
        [TestMethod] public void NoMatch() { Assert.AreEqual(0, service.SearchRequests("missing").Count); }
        [TestMethod] public void NullQuery() { Assert.AreEqual(3, service.SearchRequests(null).Count); }
        [TestMethod] public void InvalidStatus() { Assert.ThrowsException<ArgumentOutOfRangeException>(() => service.FilterByStatus((RequestStatus)99)); }
        [TestMethod] public void NullSource() { Assert.ThrowsException<ArgumentNullException>(() => new SearchService(null)); }
        [TestMethod] public void NullLogger() { Assert.ThrowsException<ArgumentNullException>(() => new SearchService(rows,null)); }
        [TestMethod] public void CopyIsIndependent() { service.SearchRequests("").Clear(); Assert.AreEqual(3,rows.Count); }
        [TestMethod] public void TrimAndCase() { Assert.AreEqual(1, service.SearchRequests("  bEtA ").Count); }
        [TestMethod] public void DescriptionOnly() { Assert.AreEqual(2, service.SearchRequests("desk").Count); }
        [TestMethod] public void NullTitle() { rows[1].Title=null; Assert.AreEqual(1, service.SearchRequests("network").Count); }
    }
}
