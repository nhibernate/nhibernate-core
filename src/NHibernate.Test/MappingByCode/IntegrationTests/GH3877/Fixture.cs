using System.Linq;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Mapping.ByCode;
using NUnit.Framework;

namespace NHibernate.Test.MappingByCode.IntegrationTests.GH3877
{
	[TestFixture]
	public class Fixture : TestCaseMappingByCode
	{
		protected override HbmMapping GetMappings()
		{
			var mapper = new ModelMapper();
			mapper.Class<Owner>(rc =>
			{
				rc.Table("GH3877Owner");
				rc.ComponentAsId(
					x => x.Id,
					id =>
					{
						id.Property(x => x.CodeA, p => { p.Column("code_a"); p.Length(20); });
						id.Property(x => x.CodeB, p => { p.Column("code_b"); p.Length(20); });
						id.Property(x => x.CategoryId, p => p.Column("category_id"));
					});
				rc.Bag(
					x => x.Children,
					m =>
					{
						m.Inverse(true);
						m.Key(k =>
						{
							k.Columns(c => c.Name("code_a"), c => c.Name("code_b"), c => c.Name("category_id"));
							// Without it, a wrong order could be rejected by the database before reaching the tested behavior.
							k.ForeignKey("none");
						});
					},
					r => r.OneToMany());
			});
			// The foreign key columns are written through properties, independently of the collection key.
			mapper.Class<Child>(rc =>
			{
				rc.Table("GH3877Child");
				rc.Id(x => x.Id, m => m.Generator(Generators.Assigned));
				rc.Property(x => x.CodeA, p => { p.Column("code_a"); p.Length(20); });
				rc.Property(x => x.CodeB, p => { p.Column("code_b"); p.Length(20); });
				rc.Property(x => x.CategoryId, p => p.Column("category_id"));
			});

			return mapper.CompileMappingForAllExplicitlyAddedEntities();
		}

		protected override void OnSetUp()
		{
			using var session = OpenSession();
			using var transaction = session.BeginTransaction();

			session.Save(new Owner { Id = CreateKey() });
			session.Save(new Child { Id = 101, CodeA = "A", CodeB = "B", CategoryId = 7 });
			session.Save(new Child { Id = 102, CodeA = "B", CodeB = "A", CategoryId = 7 });

			transaction.Commit();
		}

		protected override void OnTearDown()
		{
			using var session = OpenSession();
			using var transaction = session.BeginTransaction();

			session.CreateQuery("delete from System.Object").ExecuteUpdate();

			transaction.Commit();
		}

		[Test]
		public void CollectionWithExplicitKeyColumnsIsLoadedForInheritedComponentAsId()
		{
			using var session = OpenSession();
			using var transaction = session.BeginTransaction();

			var owner = session.Get<Owner>(CreateKey());

			Assert.That(owner, Is.Not.Null);
			Assert.That(owner.Children.Select(c => c.Id), Is.EqualTo(new[] { 101 }));

			transaction.Commit();
		}

		private static OwnerKey CreateKey()
		{
			return new OwnerKey { CodeA = "A", CodeB = "B", CategoryId = 7 };
		}
	}
}
