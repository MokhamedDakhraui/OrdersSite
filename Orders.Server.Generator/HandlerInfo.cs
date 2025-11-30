using Microsoft.CodeAnalysis;

namespace Orders.Server.Generator;

public class HandlerInfo(INamedTypeSymbol implementationSymbol, ITypeSymbol querySymbol, ITypeSymbol resultSymbol, string InterfaceName)
{
    public INamedTypeSymbol ImplementationSymbol { get; } = implementationSymbol;

    public ITypeSymbol QuerySymbol { get; } = querySymbol;

    public ITypeSymbol ResultSymbol { get; } = resultSymbol;

    public string InterfaceName { get; } = InterfaceName;
}
