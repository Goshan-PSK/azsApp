using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Azs.Shared;
using Azs.Server.Data;

namespace Azs.Tests
{
    [TestClass]
    public class BusinessLogicTests
    {
        // Тест 1: Проверяем правильность инициализации и хранения полей в сущности Sale
        [TestMethod]
        public void TestSaleEntity_ShouldStoreFieldsCorrectly()
        {
            var sale = new Sale
            {
                PumpId = 1,
                ShiftId = 1,
                CardId = 23,
                LitersSold = 15.50m,
                TotalAmount = 852.50m
            };

            Assert.AreEqual(1, sale.PumpId);
            Assert.AreEqual(1, sale.ShiftId);
            Assert.AreEqual(23, sale.CardId);
            Assert.AreEqual(15.50m, sale.LitersSold);
            Assert.AreEqual(852.50m, sale.TotalAmount);
            Assert.IsNotNull(sale.SaleDate);
        }

        // Тест 2: Проверяем контейнер сетевого обмена (Паттерн сетевого пакета)
        [TestMethod]
        public void TestNetworkPacket_ShouldHoldCommandAndPayload()
        {
            var packet = new NetworkPacket
            {
                Command = "ADD_SALE",
                Payload = "{\"Id\":1,\"LitersSold\":20.00}"
            };

            Assert.AreEqual("ADD_SALE", packet.Command);
            Assert.AreEqual("{\"Id\":1,\"LitersSold\":20.00}", packet.Payload);
        }

        // Тест 3: Проверка паттерна проектирования "Стратегия"
        // Проверяем, что разные стратегии репозитория реализуют один и тот же интерфейс
        [TestMethod]
        public void TestRepositoryStrategy_ShouldImplementSameInterface()
        {
            IAzsRepository efStrategy = new EfRepository();
            IAzsRepository sqlStrategy = new SqlRepository();

            Assert.IsInstanceOfType(efStrategy, typeof(IAzsRepository));
            Assert.IsInstanceOfType(sqlStrategy, typeof(IAzsRepository));
        }
    }
}
