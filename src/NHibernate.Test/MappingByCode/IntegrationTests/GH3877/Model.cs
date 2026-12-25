using System;
using System.Collections;
using System.Collections.Generic;

namespace NHibernate.Test.MappingByCode.IntegrationTests.GH3877
{
	public class BaseKey
	{
		public virtual string CodeA { get; set; }
		public virtual string CodeB { get; set; }
	}

	public class OwnerKey : BaseKey, IEquatable<OwnerKey>
	{
		public virtual int CategoryId { get; set; }

		public virtual bool Equals(OwnerKey other)
		{
			return other != null && CodeA == other.CodeA && CodeB == other.CodeB && CategoryId == other.CategoryId;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as OwnerKey);
		}

		public override int GetHashCode()
		{
			return (CodeA, CodeB, CategoryId).GetHashCode();
		}
	}

	public class Owner
	{
		public virtual OwnerKey Id { get; set; }
		public virtual IList<Child> Children { get; set; } = new List<Child>();
	}

	public class Child
	{
		public virtual int Id { get; set; }
		public virtual string CodeA { get; set; }
		public virtual string CodeB { get; set; }
		public virtual int CategoryId { get; set; }
	}

	public class Wrapper
	{
		public virtual OwnerKey Nested { get; set; }
	}

	public interface IFirstCode
	{
		string CodeA { get; set; }
	}

	public interface ISecondCode
	{
		string CodeB { get; set; }
	}

	public interface ICompositeCode : ISecondCode, IFirstCode
	{
		int CategoryId { get; set; }
	}

	public class ComponentsOwner
	{
		public virtual int Id { get; set; }
		public virtual OwnerKey Component { get; set; }
		public virtual Wrapper Wrapper { get; set; }
		public virtual ICompositeCode InterfaceComponent { get; set; }
		public virtual IDictionary DynamicComponent { get; set; }
		public virtual IList<OwnerKey> Elements { get; set; }
		public virtual IList<Wrapper> WrapperElements { get; set; }
		public virtual IDictionary<OwnerKey, string> Map { get; set; }
	}
}
