namespace TaskTupleToNamed;

public abstract record Expr;

public sealed record Id(string Name) : Expr;

public sealed record Num(string Text) : Expr;

public sealed record TupleLiteral(IReadOnlyList<Expr> Elements) : Expr
{
    public bool Equals(TupleLiteral? other)
    {
        return other is not null && Elements.SequenceEqual(other.Elements);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Elements);
    }
}

public sealed record NewExpr(string TypeName, IReadOnlyList<Expr> Args) : Expr
{
    public bool Equals(NewExpr? other)
    {
        return other is not null && Args.SequenceEqual(other.Args);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(TypeName, HashCode.Combine(Args));
    }
}

public abstract record Stmt;

public sealed record VarDecl(string Name, Expr Init) : Stmt;

public sealed record Return(Expr Value) : Stmt;

public sealed record Block(IReadOnlyList<Stmt> Statements) : Stmt
{
    public bool Equals(Block? other)
    {
        return other is not null && Statements.SequenceEqual(other.Statements);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Statements);
    }
}

public static class TupleLiteralRewriter
{
    /// <summary>
    ///     Replace tuple literals with 'new typeName(...)'.
    /// </summary>
    public static Block Rewrite(Block root, string typeName)
    {
        return new Block(root.Statements.Select(stmt => Rewrite(stmt, typeName)).ToList());
    }

    private static Stmt Rewrite(Stmt stmt, string typeName)
    {
        return stmt switch
        {
            VarDecl var =>
                new VarDecl(var.Name, Rewrite(var.Init, typeName)),
            Return ret =>
                new Return(Rewrite(ret.Value, typeName)),
            Block block => Rewrite(block, typeName),
            _ => throw new ArgumentOutOfRangeException(nameof(stmt))
        };
    }

    private static Expr Rewrite(Expr expr, string typeName)
    {
        return expr switch
        {
            NewExpr newExpr => Rewrite(newExpr, typeName),
            TupleLiteral tupleLiteral => Rewrite(tupleLiteral, typeName),
            Id id => id,
            Num num => num,
            _ => throw new ArgumentOutOfRangeException(nameof(expr))
        };
    }

    private static NewExpr Rewrite(NewExpr expr, string typeName)
    {
        return new NewExpr(
            expr.TypeName,
            expr.Args.Select(arg => Rewrite(arg, typeName)).ToList()
        );
    }

    private static NewExpr Rewrite(TupleLiteral tuple, string typeName)
    {
        return new NewExpr(typeName, tuple.Elements.Select(arg => Rewrite(arg, typeName)).ToList());
    }
}