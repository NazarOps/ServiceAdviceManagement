namespace ServiceAdviceManagement.Application.DTOs;

public sealed record EngineDto(Guid Id, string SerialNumber, string Model, int OperationalHours,
    Guid DealershipId, string DealershipName);
