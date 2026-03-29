using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace TestConsole1.Models;

public record Weight(decimal Value) 
{
    public decimal Value { get; init; } = Value;

    public static implicit operator Weight(decimal value)
        => new(value);

    public static implicit operator decimal(Weight weight)
        => weight.Value;
}
