using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RequestAccountingSystem.Search;

namespace RequestAccountingSystem.Tests
{
    [TestClass]
    public class ExceptionTests
    {
        private static RequestFile Reader(string text)
        {
            return new RequestFile(p => new StringReader(text), n => Assert.Fail());
        }
        [TestMethod] public void EmptyInput() {
            var e=Assert.ThrowsException<InputError>(() => Reader("").Find("x"," "));
            Assert.AreEqual("Проверьте введённое значение.",e.Message);
        }
        [TestMethod] public void NullPath() { Assert.ThrowsException<InputError>(() => Reader("").Load(null)); }
        [TestMethod] public void MissingFile() {
            var cause=new FileNotFoundException();
            var f=new RequestFile(p => {throw cause;}, n => Assert.Fail());
            var e=Assert.ThrowsException<FileError>(() => f.Load("x"));
            Assert.AreSame(cause,e.InnerException);
            Assert.AreEqual("Файл не найден.",e.Message);
        }
        [TestMethod] public void AccessDenied() {
            var f=new RequestFile(p => {throw new UnauthorizedAccessException();}, n => Assert.Fail());
            Assert.AreEqual("access",Assert.ThrowsException<FileError>(() => f.Load("x")).Context);
        }
        [TestMethod] public void ReleasesOnError() {
            var reader=new StringReader("bad");
            Assert.ThrowsException<DataError>(() => new RequestFile(p => reader,n => Assert.Fail()).Load("x"));
            Assert.ThrowsException<ObjectDisposedException>(() => reader.ReadLine());
        }
        [TestMethod] public void RetryWorks() {
            int calls=0, delay=0;
            var f=new RequestFile(p => { if (++calls < 3) throw new IOException("lock",32); return new StringReader("1;ABC;test"); }, n => delay+=n);
            Assert.AreEqual(1,f.Find("x","abc").Count);
            Assert.AreEqual(3,calls); Assert.AreEqual(450,delay);
        }
        [TestMethod] public void RetryLimit() {
            int calls=0, waits=0;
            var f=new RequestFile(p => {calls++;throw new IOException("lock",33);},n => waits++);
            Assert.ThrowsException<FileError>(() => f.Load("x"));
            Assert.AreEqual(3,calls); Assert.AreEqual(2,waits);
        }
        [TestMethod] public void InvalidTotal() { Assert.ThrowsException<DataError>(() => Reader("").Percent(0,0)); }
        [TestMethod] public void ValidPercent() { Assert.AreEqual(25m,Reader("").Percent(1,4)); }
        [TestMethod] public void NoReader() { Assert.ThrowsException<DataError>(() => new RequestFile(p => null,n => Assert.Fail()).Load("x")); }
        [TestMethod] public void DuplicateId() { Assert.ThrowsException<DataError>(() => Reader("1;x;y\n1;z;q").Load("x")); }
        [TestMethod] public void InvalidRow() { Assert.AreEqual("line 1",Assert.ThrowsException<DataError>(() => Reader("0;x;y").Load("x")).Context); }
    }
}
