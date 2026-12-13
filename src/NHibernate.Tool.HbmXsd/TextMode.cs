namespace NHibernate.Tool.HbmXsd;

public enum XmlTextNodeMode
{
	/// <summary>The <c>Text</c> field as an <c>[XmlAnyElement] [XmlText(typeof(string))] object[]</c>, which XmlSerializer does not split.</summary>
	Default,

	/// <summary>An <c>[XmlText] string[] Text</c> field. From .NET 11, XmlSerializer splits its text at each whitespace.</summary>
	Legacy,

	/// <summary>The <c>string[] Text</c> field, which XmlSerializer ignores, and an <c>[XmlAnyElement] [XmlText(typeof(string))] object[]</c> property named <c>TextCompat</c>, which stores its value in <c>Text</c>.</summary>
	LegacyCompat,
}
