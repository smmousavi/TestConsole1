using System;
using System.Collections.Generic;
using System.Text;

namespace TestConsole1.Shared;

public class Entity(int id) : IEquatable<Entity>
{
    public int Id { get; init; } = id;

    public bool Equals(Entity? other)
    {
        if (other is null)
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Entity);
    }

    public static bool operator ==(Entity p1, Entity p2)
        => p1.Equals(p2);

    public static bool operator !=(Entity p1, Entity p2)
        => !p1.Equals(p2);

}
