namespace CompanyWorkerApi.Platform.Messaging;

public record EntityMutationMessage(
    EntityMutationEntityType EntityType,
    EntityMutationKind Mutation,
    string EntityKey,
    DateTime OccurredAtUtc);
