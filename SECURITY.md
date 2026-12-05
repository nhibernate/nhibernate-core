# Security Policy

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 5.7.x   | :white_check_mark: |
| 5.6.x   | :white_check_mark: |
| < 5.6   | :x:                |

## Reporting a Vulnerability

**Please do NOT report security vulnerabilities through public GitHub issues.**

Instead, please submit vulnerabilities using this [form](https://github.com/nhibernate/nhibernate-core/security/advisories/new).
If the issue is confirmed, we will try to release a patch version as soon as possible depending on complexity.

## Note on binary serialization

NHibernate `SerializableType` depends on binary serialization, and NHibernate provides a binary `SerializationHelper`,
which can be used by some second level cache implementations. Since NHibernate 5.7.0 when targeting .NET 10, the binary
serialization has been switched out by default for a throwing implementation, for security reasons. See #3745.

For earlier versions of either NHibernate or .NET, these features are not actively disabled by NHibernate (but may be
disabled by the target framework). The application developer should ensure to not use them on untrusted input. To
ensure the application is not using them at all:
- Check that no mapped entity uses the `SerializableType` or maps non simple types defaulting to `SerializableType`.
  In doubt, check their data representation in the database.
- If using the second level cache, check the implementation of the used second level cache provider. Among providers
  maintained at [NHibernate-Caches](https://github.com/nhibernate/NHibernate-Caches),
  `NHibernate.Caches.CoreDistributedCache` and `NHibernate.Caches.StackExchangeRedis` use it by default, but they can
  be configured to use another serializer. Other providers there do not use it.
