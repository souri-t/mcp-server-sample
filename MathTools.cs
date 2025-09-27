using System.ComponentModel;
using ModelContextProtocol.Server;

namespace OwnMcpServer;

[McpServerToolType]
public static class MathTools
{
    [McpServerTool, Description("2つの数値を加算します。")]
    public static int Add(int a, int b)
    {
        return a + b;
    }

    [McpServerTool, Description("2つの数値を減算します。")]
    public static int Subtract(int a, int b)
    {
        return a - b;
    }

    [McpServerTool, Description("2つの数値を乗算します。")]
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    [McpServerTool, Description("2つの数値を除算します。")]
    public static double Divide(int a, int b)
    {
        if (b == 0) throw new DivideByZeroException();
        return (double)a / b;
    }

}
