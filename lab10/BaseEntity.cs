using System;

namespace lab10;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public virtual string GetInfo() => $"Id: {Id}, создан: {CreatedAt:dd.MM.yyyy HH:mm}";
    public virtual bool IsValid() => Id != Guid.Empty;
    public string GetSummary() => $"[{GetType().Name}] {GetInfo()}";
}