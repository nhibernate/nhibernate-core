using System.Xml.Serialization;

namespace NHibernate.Cfg.MappingSchema;

/// <summary>Shared serializers for <see cref="HbmMapping" />.</summary>
internal static class HbmMappingSerializer
{
	internal static readonly XmlSerializer Writer = new XmlSerializer(typeof(HbmMapping));

	// From .NET 11, XmlSerializer splits [XmlText] string[] at whitespace, unless the member also has an [XmlElement].
	// Use for reading only: with these overrides, XmlSerializer writes the text as elements.
	// Store in a static field because .NET does not cache an XmlSerializer with overrides and 
	// each new instance generates a new assembly.
	internal static readonly XmlSerializer Reader = System.Environment.Version.Major >= 11
		? new XmlSerializer(typeof(HbmMapping), CreateTextOverrides())
		: Writer;

	private static XmlAttributeOverrides CreateTextOverrides()
	{
		var attributes = new XmlAttributes
		{
			XmlText = new XmlTextAttribute(),
			// The element required to stop the text split.
			// Named to make sure it is not conflicting with actual elements.
			XmlElements = { new XmlElementAttribute("_", typeof(string)) },
		};

		var overrides = new XmlAttributeOverrides();
		overrides.Add(typeof(HbmComment), nameof(HbmComment.Text), attributes);
		overrides.Add(typeof(HbmCreate), nameof(HbmCreate.Text), attributes);
		overrides.Add(typeof(HbmCustomSQL), nameof(HbmCustomSQL.Text), attributes);
		overrides.Add(typeof(HbmDialectScope), nameof(HbmDialectScope.Text), attributes);
		overrides.Add(typeof(HbmDrop), nameof(HbmDrop.Text), attributes);
		overrides.Add(typeof(HbmFilter), nameof(HbmFilter.Text), attributes);
		overrides.Add(typeof(HbmFilterDef), nameof(HbmFilterDef.Text), attributes);
		overrides.Add(typeof(HbmFormula), nameof(HbmFormula.Text), attributes);
		overrides.Add(typeof(HbmMeta), nameof(HbmMeta.Text), attributes);
		overrides.Add(typeof(HbmParam), nameof(HbmParam.Text), attributes);
		overrides.Add(typeof(HbmQuery), nameof(HbmQuery.Text), attributes);
		overrides.Add(typeof(HbmSqlQuery), nameof(HbmSqlQuery.Text), attributes);
		overrides.Add(typeof(HbmSubselect), nameof(HbmSubselect.Text), attributes);
		return overrides;
	}
}
