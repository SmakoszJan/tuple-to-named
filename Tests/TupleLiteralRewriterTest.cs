using TaskTupleToNamed;

namespace Tests;

[TestFixture]
[TestOf(typeof(TupleLiteralRewriter))]
public class TupleLiteralRewriterTest
{
    [Test]
    public void Rewrite_WithValidInput_ShouldReplaceTupleWithNewExpr()
    {
        /*
         * Roughly equivalent to
         *
         * var foo = 3.14;
         * {
         *   var zee = (foo, 2.71);
         *   return foo;
         * }
         * var bar = Expr((28,));
         * return (bar, (3.14,));
         */
        var input = new Block(new List<Stmt>
        {
            new VarDecl("foo", new Num("3.14")),
            new Block([
                new VarDecl("zee", new TupleLiteral([new Id("foo"), new Num("2.71")])),
                new Return(new Id("foo"))
            ]),
            new VarDecl("bar", new NewExpr("Expr", [new TupleLiteral([new Num("28")])])),
            new Return(new TupleLiteral([new Id("bar"), new TupleLiteral([new Num("3.14")])]))
        });
        /*
         * Roughly equivalent to
         *
         * var foo = 3.14;
         * {
         *   var zee = Tuple(foo, 2.71);
         *   return foo;
         * }
         * var bar = Expr(Tuple(28,));
         * return Tuple(bar, Tuple(3.14));
         */
        var expected = new Block([
            new VarDecl("foo", new Num("3.14")),
            new Block(
            [
                new VarDecl("zee",
                    new NewExpr("Tuple", [new Id("foo"), new Num("2.71")])),
                new Return(new Id("foo"))
            ]),

            new VarDecl("bar", new NewExpr("Expr",
                [new NewExpr("Tuple", [new Num("28")])])),

            new Return(new NewExpr("Tuple",
                [new Id("bar"), new NewExpr("Tuple", [new Num("3.14")])]
            ))
        ]);

        var output = TupleLiteralRewriter.Rewrite(input, "Tuple");

        Assert.That(output, Is.EqualTo(expected));
    }

    private sealed record True : Expr;

    private sealed record Break : Stmt;

    [Test]
    public void Rewrite_WithInvalidExpr_ShouldThrowNotImplemented()
    {
        /*
         * Roughly equivalent to
         *
         * var foo = 3.14;
         * var bar = true;
         */
        var input = new Block([
            new VarDecl("foo", new Num("3.14")),
            new VarDecl("bar", new True())
        ]);

        Assert.Throws<ArgumentOutOfRangeException>(() => TupleLiteralRewriter.Rewrite(input, "Tuple"));
    }

    [Test]
    public void Rewrite_WithInvalidStmt_ShouldThrowNotImplemented()
    {
        /*
         * Roughly equivalent to
         *
         * var foo = 3.14;
         * break;
         */
        var input = new Block([
            new VarDecl("foo", new Num("3.14")),
            new Break()
        ]);

        Assert.Throws<ArgumentOutOfRangeException>(() => TupleLiteralRewriter.Rewrite(input, "Tuple"));
    }
}