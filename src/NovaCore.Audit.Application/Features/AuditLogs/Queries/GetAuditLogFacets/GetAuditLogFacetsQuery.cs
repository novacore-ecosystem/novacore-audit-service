using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogFacets;

public sealed record GetAuditLogFacetsQuery : IQuery<AuditLogFacetsDto>;
