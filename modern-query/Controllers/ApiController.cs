using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Mages.Core;
using Mages.Core.Runtime;
using Mages.Core.Runtime.Functions;
using Mages.Core.Ast;
using Mages.Core.Ast.Walkers;
using Mages.Core.Vm;
using adc26_mages.Models;

namespace adc26_mages.Controllers;

public class ApiController : Controller
{
    [HttpPost]
    public async Task<IActionResult> Query()
    {
        using var reader = new StreamReader(HttpContext.Request.Body);

        try
        {
            var body = await reader.ReadToEndAsync();
            var user = await GetCurrentUserAsync();
            var result = await Evaluate(user, body);
            return Json(new { result = result });
        }
        catch (ParseException ex)
        {
            return BadRequest(new { error = ex.Message, start = ex.Error.Start, end = ex.Error.End, code = ex.Error.Code });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    private async Task<object> Evaluate(UserDto user, string source)
    {
        var engine = new Engine();

        engine.SetFunction("il", new Function(args =>
        {
            var id = engine.Globals["il"] as Function;
            return Curry.MinOne(id, args) ??
                If.Is<String>(args, source => ShowIl(engine, source));
        }));
        engine.SetFunction("ast", new Function(args =>
        {
            var id = engine.Globals["ast"] as Function;
            return Curry.MinOne(id, args) ??
                If.Is<String>(args, source => ShowAst(engine, source));
        }));
        engine.SetFunction("tokens", new Function(args =>
        {
            var id = engine.Globals["tokens"] as Function;
            return Curry.MinOne(id, args) ??
                If.Is<String>(args, source => ShowTokens(engine, source));
        }));
        engine.SetConstant("currentUser", user);
        engine.SetConstant("orders", new Orders());
        var result = engine.Interpret(source);

        if (result is WrapperObject wrapper)
        {
            result = wrapper.Content;
        }

        if (result is IQueryData queryData)
        {
            result = await queryData.RunQueryAsync();
        }

        return result;
    }

    record OrderDto(int Id, string Product, string UserId, int Quantity, decimal Total);

    record UserDto(string Id);

    record OperationDto(string Type, Function Handler);

    interface IQueryData
    {
        Task<object> RunQueryAsync();
    }

    class Orders : IQueryData
    {
        private readonly IEnumerable<OperationDto> _operations;

        public Orders()
        {
            _operations = [];
        }

        public Orders(IEnumerable<OperationDto> operations)
        {
            _operations = operations;
        }

        public Orders Where(Function func)
        {
            return new Orders(_operations.Append(new OperationDto("Where", func)));
        }

        public Orders Select(Function func)
        {
            return new Orders(_operations.Append(new OperationDto("Select", func)));
        }

        async Task<object> IQueryData.RunQueryAsync()
        {
            var orders = await GetOrdersAsync();
            var items = orders.Select(item => (object)WrapperObject.CreateFor(item));

            foreach (var op in _operations)
            {
                switch (op.Type)
                {
                    case "Where":
                        items = items.Where(item => (bool)op.Handler.Invoke([item]));
                        break;
                    case "Select":
                        items = items.Select(item => {
                            Console.WriteLine($"Applying Select on item: {item}");
                            return op.Handler.Invoke([item]);
                        });
                        break;
                }
            }

            return items.ToList();
        }

        private async Task<IEnumerable<OrderDto>> GetOrdersAsync()
        {
            return new[]
            {
                new OrderDto(1, "Widget", "microsoft:some_id@domain.com", 20, 1000),
                new OrderDto(2, "Gadget", "microsoft:some_id@domain.com", 10, 50),
                new OrderDto(3, "Applet", "microsoft:other_id@domain.com", 5, 250),
                new OrderDto(4, "Fooboo", "microsoft:other_id@domain.com", 1, 17),
                new OrderDto(5, "Widget", "microsoft:other_id@domain.com", 1, 50)
            };
        }
    }

    private async Task<UserDto> GetCurrentUserAsync()
    {
        return new UserDto("microsoft:some_id@domain.com");
    }

    private static String ShowIl(Engine engine, String source)
    {
        var tokens = source.ToTokenStream();
        var statements = engine.Parser.ParseStatements(tokens);
        var operations = statements.MakeRunnable();
        return operations.Serialize();
    }

    private static String ShowAst(Engine engine, String source)
    {
        Console.WriteLine("Foo");
        var tokens = source.ToTokenStream();
        var statements = engine.Parser.ParseStatements(tokens);
        var sb = new StringBuilder();
        var writer = new StringWriter(sb);
        var walker = new SerializeTreeWalker(writer);
        statements.ToBlock().Accept(walker);
        return sb.ToString(0, sb.Length - Environment.NewLine.Length);
    }

    private static String ShowTokens(Engine engine, String source)
    {
        var tokens = source.ToTokenStream();
        var list = new List<String>();

        while (tokens.MoveNext())
        {
            list.Add($"{tokens.Current}");
        }

        return string.Join(Environment.NewLine, list);
    }
}
