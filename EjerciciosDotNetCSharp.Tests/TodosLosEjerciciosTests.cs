using EjerciciosDotNetCSharp.Ejercicios;

namespace EjerciciosDotNetCSharp.Tests;

/// <summary>
/// Prueba de humo: ejecuta todos los ejercicios del catálogo y comprueba que ninguno
/// lanza una excepción, así un ejercicio nuevo queda cubierto sin registrarlo.
/// </summary>
public class TodosLosEjerciciosTests
{
    public static TheoryData<string> Ejercicios() =>
        new(Catalogo.Tipos().Select(t => t.FullName!));

    [Theory]
    [MemberData(nameof(Ejercicios))]
    public void Ejercicio_SeEjecutaSinErrores(string nombreDeTipo)
    {
        var ejercicio = (IEjercicio)typeof(IEjercicio).Assembly.CreateInstance(nombreDeTipo)!;

        ejercicio.Ejecutar();
    }

    // Falla si una clase quedó en un espacio de nombres que no corresponde a ningún nivel.
    [Fact]
    public void Menu_IncluyeTodosLosEjercicios()
    {
        var enElMenu = Catalogo.Categorias().SelectMany(c => c.Ejercicios).Select(e => e.GetType());

        Assert.Equal(
            Catalogo.Tipos().OrderBy(t => t.FullName),
            enElMenu.OrderBy(t => t.FullName));
    }
}
