using System.Reflection;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace test;

public class unitTest
{
    [Fact]
    public void TestName()
    {
        Assert.Equals(1, 1);
    }
    [Test]
    public async Task TestContacto( string cliente)
    {
        var bunitctx = new Bunit.TestContext();
        var comp = bunitctx.RenderComponent<contacto>();
        comp.find("input.nombre").change(name);
        comp.find("button").click();
        var resultado = comp.find("h1");
        await Tunit.Assert.that(resultado.TestContext).contains($"hola:{name}");
    }

}