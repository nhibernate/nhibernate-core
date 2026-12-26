using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using NHibernate.DomainModel.Northwind.Entities;
using NHibernate.Linq;
using NUnit.Framework;

namespace NHibernate.Test.Linq
{
    [TestFixture]
    public class OperatorTests : LinqTestCase
    {
        [Test]
        public void Mod()
        {
            Assert.AreEqual(2, session.Query<TimesheetEntry>().Where(a => a.NumberOfHours % 7 == 0).Count());
        }

		[Test]
		public void UnaryMinus()
		{
			Assert.AreEqual(1, session.Query<TimesheetEntry>().Count(a => -a.NumberOfHours == -7));
		}

		[Test]
		public void DecimalAdd()
		{
			decimal offset = 5.5m;
			decimal test = 10248 + offset;
			var result = session.Query<Order>().Where(e => offset + e.OrderId == test).ToList();
			Assert.That(result, Has.Count.EqualTo(1));

			offset = 5.5m;
			test = 32.38m + offset;
			result = session.Query<Order>().Where(e => offset + e.Freight == test).ToList();
			Assert.That(result, Has.Count.EqualTo(1));
		}

		[Test]
		public void UnaryPlus()
		{
			// Ensure expression tree contains UnaryPlus
			var param = Expression.Parameter(typeof(TimesheetEntry), "e");
			var expr = Expression.Equal(Expression.UnaryPlus(Expression.PropertyOrField(param, "NumberOfHours")), Expression.Constant(7));
			var predicate = Expression.Lambda<Func<TimesheetEntry, bool>>(expr, param);
			Assert.AreEqual(1, session.Query<TimesheetEntry>().Count(predicate));
		}

		[Test]
		public void ConcatStringAndNumber()
		{
			var number = 1;

			AssertFindsChai(p => p.Name + p.ProductId == "Chai1");
			AssertFindsChai(p => p.ProductId + p.Name == "1Chai");
			AssertFindsChai(p => p.Name + " (" + p.ProductId + ")" == "Chai (1)");
			AssertFindsChai(p => (p.Name + p.ProductId).EndsWith("ai1"));
			AssertFindsChai(p => p.Name + number == "Chai1");
			AssertFindsChai(p => p.Name + (p.ProductId + 1) == "Chai2");
			AssertFindsChai(p => p.Name + p.Category.CategoryId + p.ProductId == "Chai11");
		}

		[Test]
		public void ConcatStringAndNumberInSelectors()
		{
			var expected = db.Products.OrderBy(p => p.ProductId).ToList().Select(p => p.Name + p.ProductId).ToList();

			Assert.That(
				db.Products.OrderBy(p => p.ProductId).Select(p => p.Name + p.ProductId).ToList(),
				Is.EqualTo(expected));
			Assert.That(
				db.Products.GroupBy(p => p.Name + p.ProductId).Select(g => g.Key).ToList(),
				Is.EquivalentTo(expected));
			Assert.That(
				db.Products.OrderBy(p => p.Category.Name + p.ProductId).First().Category.Name,
				Is.EqualTo("Beverages"));
		}

		[Test]
		public void ConcatStringAndGuid()
		{
			var shipper = db.Shippers.OrderBy(s => s.ShipperId).First();
			var text = shipper.CompanyName + shipper.Reference;

			// Some databases yield the uniqueidentifier in upper case
			Assert.That(
				db.Shippers.Where(s => (s.CompanyName + s.Reference).ToUpper() == text.ToUpper()).Select(s => s.ShipperId).ToList(),
				Is.EqualTo(new[] { shipper.ShipperId }));
		}

		private void AssertFindsChai(Expression<Func<Product, bool>> predicate)
		{
			Assert.That(
				db.Products.Where(predicate).Select(p => p.ProductId).ToList(),
				Is.EqualTo(new[] { 1 }),
				predicate.ToString());
		}
	}
}
