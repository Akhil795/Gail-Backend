namespace GailAMS.Application.DTOs.Location;

// ── Store ─────────────────────────────────────────────────────────────────────
public class CreateStoreRequest
{
    public string State { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Remarks { get; set; }
}
public class UpdateStoreRequest : CreateStoreRequest { }

public class StoreDto
{
    public int Id { get; set; }
    public string State { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Location ──────────────────────────────────────────────────────────────────
public class CreateLocationRequest
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int? StoreId { get; set; }
    public string? GstNo { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string? GlCode { get; set; }
    public string? ContactPerson { get; set; }
    public string? Remarks { get; set; }
}
public class UpdateLocationRequest : CreateLocationRequest { }

public class LocationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int? StoreId { get; set; }
    public string? StoreName { get; set; }
    public string? GstNo { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string? GlCode { get; set; }
    public string? ContactPerson { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── SubLocation ───────────────────────────────────────────────────────────────
public class CreateSubLocationRequest
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Remarks { get; set; }
}
public class UpdateSubLocationRequest : CreateSubLocationRequest { }

public class SubLocationDto
{
    public int Id { get; set; }
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}
