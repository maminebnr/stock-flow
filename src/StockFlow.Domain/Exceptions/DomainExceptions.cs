namespace StockFlow.Domain.Exceptions;

// Classe mère : attraper « toute erreur métier » en un seul cas
public abstract class DomainExceptions(string message) : Exception(message);

public sealed class NotFoundException(string entity, object key)
    : DomainExceptions($"{entity} {key} introuvable");                // 404

public sealed class ConflictException(string message)
    : DomainExceptions(message);                                      // 409

public sealed class BusinessRuleException(string message)
    : DomainExceptions(message);                                      // 422

public sealed class UnauthorizedException(string message)
    : DomainExceptions(message);                                      // 401 (jour 6)