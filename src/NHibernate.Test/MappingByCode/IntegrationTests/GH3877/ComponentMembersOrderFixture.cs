using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Mapping.ByCode;
using NUnit.Framework;

namespace NHibernate.Test.MappingByCode.IntegrationTests.GH3877
{
	/// <summary>
	/// The members of a component must be mapped from the base type to the most derived one, then in their
	/// declaration order, whatever the kind of component mapping.
	/// </summary>
	[TestFixture]
	public class ComponentMembersOrderFixture
	{
		private static readonly string[] ExpectedOrder =
		{
			nameof(OwnerKey.CodeA), nameof(OwnerKey.CodeB), nameof(OwnerKey.CategoryId)
		};

		// Dedicated types, for having no other test causing reflection calls on them.
		private class ReflectedBaseKey
		{
			public string CodeA { get; set; }
			public string CodeB { get; set; }
		}

		private class ReflectedKey : ReflectedBaseKey
		{
			public int CategoryId { get; set; }
		}

		private class ReflectedOwner
		{
			public ReflectedKey Id { get; set; }
		}

		[Test]
		public void ComponentAsId()
		{
			AssertComponentAsIdOrder(new ModelMapper());
		}

		[Test]
		public void ComponentAsIdWithConventionModelMapper()
		{
			AssertComponentAsIdOrder(new ConventionModelMapper());
		}

		[Test]
		public void ComponentAsIdAfterPreliminaryReflectionCall()
		{
			Assert.That(typeof(ReflectedKey).GetProperties(), Has.Length.EqualTo(3));

			var mapper = new ModelMapper();
			mapper.Class<ReflectedOwner>(rc => rc.ComponentAsId(
				x => x.Id,
				id =>
				{
					id.Property(x => x.CodeA);
					id.Property(x => x.CodeB);
					id.Property(x => x.CategoryId);
				}));

			Assert.That(GetCompositeIdNames(mapper), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void Component()
		{
			var mapping = Compile(rc => rc.Component(x => x.Component, MapKey));

			Assert.That(GetNames(GetProperty<HbmComponent>(mapping)), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void NestedComponent()
		{
			var mapping = Compile(rc => rc.Component(x => x.Wrapper, w => w.Component(x => x.Nested, MapKey)));

			var nested = GetProperty<HbmComponent>(mapping).Properties.OfType<HbmComponent>().Single();
			Assert.That(GetNames(nested), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void InterfaceComponent()
		{
			var mapping = Compile(rc => rc.Component(
				x => x.InterfaceComponent,
				c =>
				{
					c.Property(x => x.CodeA);
					c.Property(x => x.CodeB);
					c.Property(x => x.CategoryId);
				}));

			Assert.That(GetNames(GetProperty<HbmComponent>(mapping)), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void DynamicComponent()
		{
			var mapping = Compile(rc => rc.Component(
				x => x.DynamicComponent,
				new OwnerKey(),
				c =>
				{
					c.Property(x => x.CodeA);
					c.Property(x => x.CodeB);
					c.Property(x => x.CategoryId);
				}));

			Assert.That(GetNames(GetProperty<HbmDynamicComponent>(mapping)), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void CollectionElement()
		{
			var mapping = Compile(rc => rc.Bag(x => x.Elements, m => { }, r => r.Component(MapKeyElement)));

			var element = (HbmCompositeElement) GetProperty<HbmBag>(mapping).ElementRelationship;
			Assert.That(GetNames(element), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void NestedComponentOfCollectionElement()
		{
			var mapping = Compile(rc => rc.Bag(
				x => x.WrapperElements,
				m => { },
				r => r.Component(w => w.Component(x => x.Nested, MapKeyElement))));

			var element = (HbmCompositeElement) GetProperty<HbmBag>(mapping).ElementRelationship;
			var nested = element.Properties.OfType<HbmNestedCompositeElement>().Single();
			Assert.That(GetNames(nested), Is.EqualTo(ExpectedOrder));
		}

		[Test]
		public void DictionaryKey()
		{
			var mapping = Compile(rc =>
			{
				// The map key mapping does not declare by itself its type as being a component.
				rc.Component(x => x.Component, MapKey);
				rc.Map(
					x => x.Map,
					m => { },
					k => k.Component(c =>
					{
						c.Property(x => x.CodeA);
						c.Property(x => x.CodeB);
						c.Property(x => x.CategoryId);
					}),
					r => r.Element());
			});

			var key = (HbmCompositeMapKey) GetProperty<HbmMap>(mapping).Item;
			Assert.That(GetNames(key), Is.EqualTo(ExpectedOrder));
		}

		private static void AssertComponentAsIdOrder(ModelMapper mapper)
		{
			mapper.Class<Owner>(rc => rc.ComponentAsId(
				x => x.Id,
				id =>
				{
					id.Property(x => x.CodeA);
					id.Property(x => x.CodeB);
					id.Property(x => x.CategoryId);
				}));

			Assert.That(GetCompositeIdNames(mapper), Is.EqualTo(ExpectedOrder));
		}

		private static void MapKey(IComponentMapper<OwnerKey> component)
		{
			component.Property(x => x.CodeA);
			component.Property(x => x.CodeB);
			component.Property(x => x.CategoryId);
		}

		private static void MapKeyElement(IComponentElementMapper<OwnerKey> component)
		{
			component.Property(x => x.CodeA);
			component.Property(x => x.CodeB);
			component.Property(x => x.CategoryId);
		}

		private static HbmClass Compile(Action<IClassMapper<ComponentsOwner>> customize)
		{
			var mapper = new ModelMapper();
			mapper.Class<ComponentsOwner>(rc =>
			{
				rc.Id(x => x.Id);
				customize(rc);
			});
			return mapper.CompileMappingForAllExplicitlyAddedEntities().RootClasses.Single();
		}

		private static T GetProperty<T>(HbmClass mapping)
		{
			return mapping.Properties.OfType<T>().Single();
		}

		private static IEnumerable<string> GetCompositeIdNames(ModelMapper mapper)
		{
			return mapper.CompileMappingForAllExplicitlyAddedEntities()
				.RootClasses.Single()
				.CompositeId.Items.Cast<HbmKeyProperty>().Select(x => x.Name);
		}

		private static IEnumerable<string> GetNames(IPropertiesContainerMapping container)
		{
			return container.Properties.Select(x => x.Name);
		}
	}
}
